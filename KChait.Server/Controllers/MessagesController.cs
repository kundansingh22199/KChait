using KChait.Server.Data;
using KChait.Server.Hubs;
using KChait.Server.Infrastructure;
using KChait.Server.Models;
using KChait.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace KChait.Server.Controllers;

[ApiController]
[Authorize]
[Route("api/messages")]
public sealed class MessagesController(
    KChaitDbContext db,
    IHubContext<ChatHub> hub,
    PushNotificationService push) : ControllerBase
{
    public sealed record SendDto(int ConversationId, string Content, int? ReplyToMessageId = null);

    [HttpPost]
    public async Task<IActionResult> Send(SendDto dto)
    {
        var userId = User.Id();
        var content = dto.Content?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(content) || content.Length > 5000)
            return BadRequest(new { message = "Message must contain 1 to 5000 characters." });

        var participants = await db.ConversationParticipants
            .Where(p => p.ConversationId == dto.ConversationId)
            .ToListAsync();

        if (participants.All(p => p.UserId != userId))
            return Forbid();

        if (dto.ReplyToMessageId.HasValue &&
            !await db.Messages.AnyAsync(m => m.Id == dto.ReplyToMessageId.Value
                && m.ConversationId == dto.ConversationId
                && !m.IsDeletedForEveryone))
            return BadRequest(new { message = "The replied message does not exist in this chat." });

        foreach (var participant in participants)
            participant.IsHidden = false;

        var message = new ChatMessage
        {
            ConversationId = dto.ConversationId,
            SenderId = userId,
            Content = content,
            ReplyToMessageId = dto.ReplyToMessageId
        };

        db.Messages.Add(message);
        await db.SaveChangesAsync();

        var payload = new
        {
            id = message.Id,
            conversationId = message.ConversationId,
            senderId = userId,
            content = message.Content,
            sentAt = message.SentAt,
            deliveredAt = message.DeliveredAt,
            readAt = message.ReadAt,
            replyToMessageId = message.ReplyToMessageId,
            attachments = Array.Empty<object>(),
            reactions = Array.Empty<object>()
        };

        var recipientIds = participants.Select(p => p.UserId.ToString()).ToArray();
        await hub.Clients.Users(recipientIds).SendAsync("ReceiveMessage", payload);

        var senderName = await db.Users.Where(x => x.Id == userId)
            .Select(x => x.FullName).FirstOrDefaultAsync() ?? "New message";

        foreach (var participant in participants.Where(p => p.UserId != userId))
        {
            await push.SendToUserAsync(
                participant.UserId,
                "New message from " + senderName,
                message.Content.Length > 140 ? message.Content[..140] : message.Content,
                dto.ConversationId);
        }

        return Ok(payload);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Edit(int id, SendDto dto)
    {
        var content = dto.Content?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(content) || content.Length > 5000)
            return BadRequest(new { message = "Message must contain 1 to 5000 characters." });

        var message = await db.Messages.SingleOrDefaultAsync(x =>
            x.Id == id && x.SenderId == User.Id() && !x.IsDeletedForEveryone);

        if (message is null)
            return NotFound();

        if (!await db.ConversationParticipants.AnyAsync(x =>
            x.ConversationId == message.ConversationId && x.UserId == User.Id()))
            return Forbid();

        message.Content = content;
        message.EditedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        var recipients = await db.ConversationParticipants
            .Where(p => p.ConversationId == message.ConversationId)
            .Select(p => p.UserId.ToString()).ToListAsync();

        await hub.Clients.Users(recipients).SendAsync("MessageUpdated", new
        {
            id,
            conversationId = message.ConversationId,
            content = message.Content,
            editedAt = message.EditedAt
        });

        return Ok(new { id, content = message.Content, editedAt = message.EditedAt });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, [FromQuery] bool everyone = false)
    {
        var userId = User.Id();
        var message = await db.Messages.Include(x => x.Deletions)
            .SingleOrDefaultAsync(x => x.Id == id);

        if (message is null)
            return NotFound();

        if (!await db.ConversationParticipants.AnyAsync(x =>
            x.ConversationId == message.ConversationId && x.UserId == userId))
            return Forbid();

        if (everyone)
        {
            if (message.SenderId != userId)
                return Forbid();

            message.IsDeletedForEveryone = true;
            message.DeletedForEveryoneAt = DateTime.UtcNow;
        }
        else if (!message.Deletions.Any(x => x.UserId == userId))
        {
            message.Deletions.Add(new MessageDeletion { UserId = userId });
        }

        await db.SaveChangesAsync();

        if (everyone)
        {
            var recipients = await db.ConversationParticipants
                .Where(p => p.ConversationId == message.ConversationId)
                .Select(p => p.UserId.ToString()).ToListAsync();

            await hub.Clients.Users(recipients).SendAsync("MessageDeleted", new
            {
                id,
                conversationId = message.ConversationId,
                everyone = true,
                userId
            });
        }
        else
        {
            await hub.Clients.User(userId.ToString()).SendAsync("MessageDeleted", new
            {
                id,
                conversationId = message.ConversationId,
                everyone = false,
                userId
            });
        }

        return NoContent();
    }

    [HttpPost("{id:int}/forward")]
    public async Task<IActionResult> Forward(int id, [FromBody] int targetConversationId)
    {
        var userId = User.Id();
        var source = await db.Messages
            .Include(m => m.Attachments)
            .SingleOrDefaultAsync(m => m.Id == id && !m.IsDeletedForEveryone);

        if (source is null)
            return NotFound();

        if (!await db.ConversationParticipants.AnyAsync(x =>
            x.ConversationId == source.ConversationId && x.UserId == userId))
            return Forbid();

        var targetParticipants = await db.ConversationParticipants
            .Where(x => x.ConversationId == targetConversationId).ToListAsync();

        if (targetParticipants.All(x => x.UserId != userId))
            return Forbid();

        foreach (var participant in targetParticipants)
            participant.IsHidden = false;

        var forwarded = new ChatMessage
        {
            ConversationId = targetConversationId,
            SenderId = userId,
            Content = source.Content,
            ForwardedFromMessageId = source.Id
        };

        foreach (var attachment in source.Attachments)
        {
            forwarded.Attachments.Add(new MessageAttachment
            {
                OriginalFileName = attachment.OriginalFileName,
                StoredFileName = attachment.StoredFileName,
                ContentType = attachment.ContentType,
                FileSizeBytes = attachment.FileSizeBytes,
                StoragePath = attachment.StoragePath,
                AttachmentType = attachment.AttachmentType
            });
        }

        db.Messages.Add(forwarded);
        await db.SaveChangesAsync();

        var payload = new
        {
            id = forwarded.Id,
            conversationId = targetConversationId,
            senderId = userId,
            content = forwarded.Content,
            sentAt = forwarded.SentAt,
            forwarded = true,
            attachments = forwarded.Attachments.Select(a => new
            {
                id = a.Id,
                fileName = a.OriginalFileName,
                contentType = a.ContentType,
                size = a.FileSizeBytes,
                url = $"/api/files/{a.Id}"
            }).ToArray(),
            reactions = Array.Empty<object>()
        };

        await hub.Clients.Users(targetParticipants.Select(x => x.UserId.ToString()).ToArray())
            .SendAsync("ReceiveMessage", payload);

        return Ok(payload);
    }
}
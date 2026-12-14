using KChait.Server.Data;
using KChait.Server.Infrastructure;
using KChait.Server.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KChait.Server.Controllers;

[ApiController]
[Authorize]
[Route("api/conversations")]
public sealed class ConversationsController(KChaitDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List()
    {
        var userId = User.Id();
        var rows = await db.ConversationParticipants
            .Where(p => p.UserId == userId && !p.IsHidden)
            .Select(p => new
            {
                id = p.ConversationId,
                isGroup = p.Conversation.IsGroup,
                name = p.Conversation.IsGroup
                    ? p.Conversation.Name
                    : p.Conversation.Participants.Where(x => x.UserId != userId)
                        .Select(x => x.User.FullName).FirstOrDefault(),
                otherUserId = p.Conversation.IsGroup
                    ? (int?)null
                    : p.Conversation.Participants.Where(x => x.UserId != userId)
                        .Select(x => (int?)x.UserId).FirstOrDefault(),
                lastMessage = p.Conversation.Messages
                    .Where(m => m.SentAt > (p.ClearedAt ?? DateTime.MinValue)
                        && !m.IsDeletedForEveryone
                        && !m.Deletions.Any(d => d.UserId == userId))
                    .OrderByDescending(m => m.SentAt)
                    .Select(m => m.Attachments.Any() && m.Content == "" ? "Attachment" : m.Content)
                    .FirstOrDefault(),
                lastMessageAt = p.Conversation.Messages
                    .Where(m => m.SentAt > (p.ClearedAt ?? DateTime.MinValue))
                    .OrderByDescending(m => m.SentAt)
                    .Select(m => (DateTime?)m.SentAt).FirstOrDefault(),
                unreadCount = p.Conversation.Messages.Count(m =>
                    m.SentAt > (p.ClearedAt ?? DateTime.MinValue)
                    && m.SenderId != userId
                    && m.ReadAt == null
                    && !m.IsDeletedForEveryone
                    && !m.Deletions.Any(d => d.UserId == userId))
            })
            .OrderByDescending(x => x.lastMessageAt)
            .ToListAsync();

        return Ok(rows);
    }

    [HttpGet("{id:int}/messages")]
    public async Task<IActionResult> Messages(int id, [FromQuery] int take = 50, [FromQuery] int? before = null)
    {
        var userId = User.Id();
        var participant = await db.ConversationParticipants
            .SingleOrDefaultAsync(p => p.ConversationId == id && p.UserId == userId);

        if (participant is null)
            return NotFound();

        var query = db.Messages.Where(m =>
            m.ConversationId == id
            && m.SentAt > (participant.ClearedAt ?? DateTime.MinValue)
            && !m.Deletions.Any(d => d.UserId == userId));

        if (before.HasValue)
            query = query.Where(m => m.Id < before.Value);

        var rows = await query
            .OrderByDescending(m => m.SentAt)
            .Take(Math.Clamp(take, 1, 100))
            .Select(m => new
            {
                id = m.Id,
                conversationId = m.ConversationId,
                senderId = m.SenderId,
                senderName = m.Sender.FullName,
                content = m.IsDeletedForEveryone ? "This message was deleted" : m.Content,
                sentAt = m.SentAt,
                deliveredAt = m.DeliveredAt,
                readAt = m.ReadAt,
                isDeletedForEveryone = m.IsDeletedForEveryone,
                editedAt = m.EditedAt,
                attachments = m.Attachments.Select(a => new
                {
                    id = a.Id,
                    fileName = a.OriginalFileName,
                    contentType = a.ContentType,
                    size = a.FileSizeBytes,
                    url = $"/api/files/{a.Id}"
                }),
                reactions = m.Reactions.Select(r => new { r.Emoji, r.UserId })
            })
            .ToListAsync();

        return Ok(rows.OrderBy(x => x.sentAt));
    }

    public sealed record StartDto(int OtherUserId);

    [HttpPost]
    public async Task<IActionResult> Start(StartDto dto)
    {
        var userId = User.Id();
        if (userId == dto.OtherUserId || !await db.Users.AnyAsync(x => x.Id == dto.OtherUserId))
            return BadRequest(new { message = "Select a valid user." });

        var existing = await db.ConversationParticipants
            .Where(p => p.UserId == userId && !p.Conversation.IsGroup
                && p.Conversation.Participants.Any(x => x.UserId == dto.OtherUserId))
            .Select(p => p.ConversationId)
            .FirstOrDefaultAsync();

        if (existing != 0)
        {
            var participant = await db.ConversationParticipants
                .SingleAsync(p => p.ConversationId == existing && p.UserId == userId);
            participant.IsHidden = false;
            await db.SaveChangesAsync();
            return Ok(new { id = existing });
        }

        var conversation = new Conversation();
        conversation.Participants.Add(new ConversationParticipant { UserId = userId });
        conversation.Participants.Add(new ConversationParticipant { UserId = dto.OtherUserId });
        db.Conversations.Add(conversation);
        await db.SaveChangesAsync();
        return Ok(new { id = conversation.Id });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Clear(int id)
    {
        var participant = await db.ConversationParticipants
            .SingleOrDefaultAsync(x => x.ConversationId == id && x.UserId == User.Id());

        if (participant is null)
            return NotFound();

        participant.IsHidden = true;
        participant.ClearedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return NoContent();
    }
}
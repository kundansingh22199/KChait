using System.Security.Claims;
using KChait.Server.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace KChait.Server.Hubs;

[Authorize]
public sealed class ChatHub(KChaitDbContext db) : Hub
{
    private int UserId => int.TryParse(Context.User?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    private Task<bool> IsParticipant(int conversationId) =>
        db.ConversationParticipants.AnyAsync(x => x.ConversationId == conversationId && x.UserId == UserId);

    private async Task EnsureParticipant(int conversationId)
    {
        if (!await IsParticipant(conversationId))
            throw new HubException("You are not a participant in this conversation.");
    }

    public async Task JoinConversation(int id)
    {
        await EnsureParticipant(id);
        await Groups.AddToGroupAsync(Context.ConnectionId, $"conversation_{id}");
    }

    public async Task LeaveConversation(int id)
    {
        await EnsureParticipant(id);
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"conversation_{id}");
    }

    public async Task Typing(int id)
    {
        await EnsureParticipant(id);
        await Clients.GroupExcept($"conversation_{id}", Context.ConnectionId)
            .SendAsync("UserTyping", new { conversationId = id, userId = UserId });
    }

    public async Task MarkDelivered(int id)
    {
        await EnsureParticipant(id);
        var now = DateTime.UtcNow;
        var rows = await db.Messages
            .Where(x => x.ConversationId == id && x.SenderId != UserId && x.DeliveredAt == null)
            .ToListAsync();

        foreach (var message in rows)
            message.DeliveredAt = now;

        if (rows.Count == 0)
            return;

        await db.SaveChangesAsync();
        var recipients = await db.ConversationParticipants
            .Where(x => x.ConversationId == id)
            .Select(x => x.UserId.ToString())
            .ToListAsync();

        await Clients.Users(recipients).SendAsync("MessagesDelivered", new
        {
            conversationId = id,
            userId = UserId,
            messageIds = rows.Select(x => x.Id).ToArray(),
            at = now
        });
    }

    public async Task MarkRead(int id)
    {
        await EnsureParticipant(id);
        var now = DateTime.UtcNow;
        var rows = await db.Messages
            .Where(x => x.ConversationId == id && x.SenderId != UserId && x.ReadAt == null)
            .ToListAsync();

        foreach (var message in rows)
        {
            message.DeliveredAt ??= now;
            message.ReadAt = now;
        }

        if (rows.Count == 0)
            return;

        await db.SaveChangesAsync();
        var recipients = await db.ConversationParticipants
            .Where(x => x.ConversationId == id)
            .Select(x => x.UserId.ToString())
            .ToListAsync();

        await Clients.Users(recipients).SendAsync("MessagesRead", new
        {
            conversationId = id,
            userId = UserId,
            messageIds = rows.Select(x => x.Id).ToArray(),
            at = now
        });
    }
}
using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;

namespace API.Hubs;

/// <summary>
/// Resolves the SignalR user identifier from the "uid" claim the JWT carries.
/// Without this, SignalR falls back to <see cref="ClaimTypes.NameIdentifier"/>,
/// which the issued tokens do not contain, so <c>Clients.User(id)</c> never
/// matches a connection and no real-time notification is delivered.
/// </summary>
public class UidUserIdProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection)
        => connection.User?.FindFirst("uid")?.Value;
}

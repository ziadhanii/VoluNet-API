using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;

namespace API.Hubs;

public class UidUserIdProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection)
        => connection.User?.FindFirst("uid")?.Value;
}

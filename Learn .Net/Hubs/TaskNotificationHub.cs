using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Learn_.Net.Hubs
{
    [Authorize]
    public class TaskNotificationHub:Hub
    {
    }
}

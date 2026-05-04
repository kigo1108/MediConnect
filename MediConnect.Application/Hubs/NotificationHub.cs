using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
        
    }
}

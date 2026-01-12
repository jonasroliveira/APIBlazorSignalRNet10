using Microsoft.AspNetCore.SignalR;
using Shared.Interfaces;

namespace Server.Hubs;

public class PageHub : Hub<IPageHub> { }
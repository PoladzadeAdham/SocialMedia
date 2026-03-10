using Microsoft.AspNetCore.SignalR;
using SocialMedia.Api.Helper;
using SocialMedia.Buisness.Dtos.ChatViewModels;
using System.Security.Claims;

namespace SocialMedia.Api.Hubs
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(MessageGetVM vm)
        {
            await Clients.All.SendAsync("ReceiveMessage", vm);
        }


        public override Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? "undefined";

            var existConnection = HubHelper.ChatConnections.FirstOrDefault(x => x.AppUserId == userId);

            if (existConnection != null)
            {
                var isExistConnection = existConnection.ConnectionIds.Any(x => x == Context.ConnectionId);

                if (!isExistConnection)
                {
                    existConnection.ConnectionIds.Add(Context.ConnectionId);
                }

            }
            else
            {
                ConnectionVM connectionVM = new ConnectionVM()
                {
                    AppUserId = userId,
                    ConnectionIds = new List<string> { Context.ConnectionId }
                };

                HubHelper.ChatConnections.Add(connectionVM);

            }

            return base.OnConnectedAsync();
        }


        public override Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? "undefined";

            var existConnection = HubHelper.ChatConnections.FirstOrDefault(x => x.AppUserId == userId);

            if (existConnection != null)
            {
                existConnection.ConnectionIds.Remove(Context.ConnectionId);

                if (existConnection.ConnectionIds.Count == 0)
                {
                    HubHelper.ChatConnections.Remove(existConnection);
                }

            }


            return base.OnDisconnectedAsync(exception);
        }


    }
}

using icons.Core.Contracts;
using icons.Core.DTO.Messages.Request;
using icons.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;

namespace icons.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly IMessageService _messageService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ChatHub(
            IMessageService messageService,
            UserManager<ApplicationUser> userManager)
        {
            _messageService = messageService;
            _userManager = userManager;
        }

        public async Task SendMessage(string receiverId, string content)
        {
            var senderId = Context.UserIdentifier;

            if (string.IsNullOrWhiteSpace(senderId) ||
                string.IsNullOrWhiteSpace(receiverId) ||
                string.IsNullOrWhiteSpace(content))
            {
                return;
            }

            var sender = await _userManager.FindByIdAsync(senderId);
            if (sender == null)
            {
                return;
            }

            var request = new AddMessageRequestData
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Content = content.Trim()
            };

            await _messageService.AddMessageAsync(request);

            var payload = new
            {
                senderId,
                receiverId,
                content = request.Content,
                profilePic = sender.ProfilePictureUrl
            };

            await Clients.Users(senderId, receiverId)
                .SendAsync("ReceiveMessage", payload);
        }
    }
}
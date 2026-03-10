using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SocialMedia.Api.Helper;
using SocialMedia.Api.Hubs;
using SocialMedia.Buisness.Dtos.ChatViewModels;
using SocialMedia.Core.Entities;
using SocialMedia.DataAccess.Context;

namespace SocialMedia.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController(AppDbContext _context, UserManager<AppUser> _userManager, IMapper _mapper, IHubContext<ChatHub> _chatHubContext) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetChats()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
                return Unauthorized();

            var chatIds = await _context.AppUserChats.Where(x => x.AppUserId == user.Id).Select(x => x.ChatId).ToListAsync();

            var chats = await _context.Chats.Include(x => x.AppUserChats)
                                      .ThenInclude(x => x.AppUser)
                                      .Include(x => x.Messages)
                                      .Where(x => chatIds.Contains(x.Id)).ToListAsync();

            var vms = _mapper.Map<List<ChatGetVM>>(chats);

            return StatusCode(200, vms);
        }


        [HttpPost]
        public async Task<IActionResult> SendMessage(MessageCreateVm vm)
        {

            var user = await _userManager.GetUserAsync(User);

            if (user is null)
                return Unauthorized();

            var isExistAppUserChat = await _context.AppUserChats.AnyAsync(x => x.AppUserId == user.Id && x.ChatId == vm.ChatId);

            if (!isExistAppUserChat)
                return NotFound();

            var message = _mapper.Map<Message>(vm);

            message.AppUserId = user.Id;

            await _context.Messages.AddAsync(message);
            await _context.SaveChangesAsync();

            var resultVm = _mapper.Map<MessageGetVM>(message);

            var otherUserIds = await _context.AppUserChats.Where(x => x.ChatId == message.ChatId && x.AppUserId != user.Id)
                .Select(x => x.AppUserId).ToListAsync();

            foreach (var chatUserId in otherUserIds)
            {
                var userConnectionVm = HubHelper.ChatConnections.FirstOrDefault(x => x.AppUserId == chatUserId);

                if (userConnectionVm is not null)
                {
                    foreach (var connectionId in userConnectionVm.ConnectionIds)
                    {
                        await _chatHubContext.Clients.Client(connectionId).SendAsync("ReceiveMessage", resultVm);
                    }
                }
            }


            return StatusCode(200, resultVm);

        }

    }
}

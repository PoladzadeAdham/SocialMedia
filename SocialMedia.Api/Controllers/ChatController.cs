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
using System.Security.Claims;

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


        [HttpGet("search-users")]
        public async Task<IActionResult> SearchUsers(string username)
        {
            var users = await _userManager.Users
                .Where(x => x.UserName.Contains(username))
                .Select(x => new
                {
                    x.Id,
                    x.UserName,
                })
                .Take(10)
                .ToListAsync();

            return Ok(users);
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


        [HttpPost("create")]
        public async Task<IActionResult> CreateChat(string userId)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Tap: yalnız iki nəfərdən ibarət chat
            var chat = await _context.Chats
                .Include(c => c.AppUserChats)
                .FirstOrDefaultAsync(c =>
                    c.AppUserChats.Count == 2 &&
                    c.AppUserChats.Any(a => a.AppUserId == currentUserId) &&
                    c.AppUserChats.Any(a => a.AppUserId == userId)
                );

            if (chat == null)
            {
                chat = new Chat
                {
                    AppUserChats = new List<AppUserChat>
            {
                new AppUserChat { AppUserId = currentUserId },
                new AppUserChat { AppUserId = userId }
            }
                };

                _context.Chats.Add(chat);
                await _context.SaveChangesAsync();
            }

            return Ok(chat.Id);
        }

    }
}

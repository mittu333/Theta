using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Theta.Application.Common.Interfaces;
using Theta.Application.DTOs.Trips;

namespace Theta.API.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class ChatsController : ControllerBase
{
    private readonly IChatService _chatService;
    private readonly ICurrentUserService _currentUser;

    public ChatsController(IChatService chatService, ICurrentUserService currentUser)
    {
        _chatService = chatService;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<ActionResult<List<ChatDto>>> GetChats()
    {
        return Ok(await _chatService.GetChatsAsync(_currentUser.UserId!));
    }

    [HttpGet("{id}/messages")]
    public async Task<ActionResult<List<MessageDto>>> GetMessages(int id)
    {
        return Ok(await _chatService.GetMessagesAsync(id, _currentUser.UserId!));
    }

    [HttpPost("{id}/messages")]
    public async Task<ActionResult<MessageDto>> SendMessage(int id, SendMessageDto request)
    {
        try
        {
            return Ok(await _chatService.SendMessageAsync(id, _currentUser.UserId!, request));
        }
        catch (Theta.Application.Common.Exceptions.MessageBlockedException ex)
        {
            return BadRequest(new { error = "MESSAGE_BLOCKED", reason = ex.Reason });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using MyChatApp.Application.Interfaces;
using MyChatApp.Domain.Entities;

namespace MyChatApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatsController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatsController(IChatService chatService)
        {
            _chatService = chatService;
        }

        // Получить сообщения чата по ID
        [HttpGet("{chatId}/messages")]
        public async Task<ActionResult<List<ChatMessage>>> GetMessages(Guid chatId)
        {
            var messages = await _chatService.GetMessagesAsync(chatId);
            return Ok(messages);
        }

        // POST api/chats/{chatId}/messages
        [HttpPost("{chatId}/send-message")]
        public async Task<ActionResult<ChatMessage>> SendMessage(Guid chatId, [FromBody] SendMessageRequest request)
        {
            try
            {
                var message = await _chatService.SendMessageAsync(chatId, request.SenderId, request.Content);
                return Ok(message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }
        // Создать новый чат или получить существующий между двумя пользователями
        [HttpPost("create-or-get")]
        public async Task<ActionResult<Chat>> CreateOrGetChat([FromBody] CreateOrGetChatRequest request)
        {
            if (request.UserId1 == Guid.Empty || request.UserId2 == Guid.Empty)
                return BadRequest("User IDs cannot be empty.");

            try
            {
                //Если чат существует — возвращает его
                var chat = await _chatService.CreateOrGetChatAsync(request.UserId1, request.UserId2);
                return Ok(chat);
            }
            catch (Exception ex)
            {
             
                return BadRequest(new { Error = ex.Message });
            }
        }
    }
}


public class CreateOrGetChatRequest
{
    public Guid UserId1 { get; set; }
    public Guid UserId2 { get; set; }
}

public class SendMessageRequest
{
        public Guid SenderId { get; set; }
        public string Content { get; set; } = string.Empty;
}


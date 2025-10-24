using Microsoft.AspNetCore.SignalR;
using MyChatApp.Application.Interfaces;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using MyChatApp.Application.Services;
using MyChatApp.Domain.Entities;
using MyChatApp.API.DTO;
namespace MyChatApp.API.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IChatService _chatService;
        private readonly IUserService _userService;
        private readonly IContactService _contactService;
        private readonly ILogger<ChatHub> _logger;

        public ChatHub(IChatService chatService, IUserService userService, ILogger<ChatHub> logger, IContactService contactService)
        {
            _chatService = chatService;
            _userService = userService;
            _logger = logger;
            _contactService = contactService;
        }


        public async Task DeleteContactAndChat(string contactUserId)
        {
            var currentUserId = GetUserId();

            if (!Guid.TryParse(contactUserId, out var contactGuid))
                throw new HubException("Invalid contact ID");

            _logger.LogInformation($"Starting delete contact and chat: {currentUserId} -> {contactGuid}");

            try
            {
                // Удаляем контакт только у текущего пользователя
                var result1 = await _contactService.RemoveContactAsync(currentUserId, contactGuid);

                if (!result1.IsSuccess)
                {
                    _logger.LogWarning($"Contact not found for current user: {currentUserId} -> {contactGuid}");
                   
                }

                //удалить контакт у второго пользователя, но не падаем если его нет
                var result2 = await _contactService.RemoveContactAsync(contactGuid, currentUserId);

                if (!result2.IsSuccess)
                {
                    _logger.LogInformation($"Contact not found for target user (expected): {contactGuid} -> {currentUserId}");
                 
                }

                // 3️ Работаем с чатом
                var chat = await _chatService.GetChatBetweenUsersAsync(currentUserId, contactGuid);
                if (chat != null)
                {
                    await _chatService.DeleteMessagesByChatIdAsync(chat.Id);
                    await _chatService.DeleteChatAsync(chat.Id);

                    await Clients.Users(new[] { currentUserId.ToString(), contactGuid.ToString() })
                        .SendAsync("ChatDeleted", new
                        {
                            chatInfo = chat.Id.ToString()
                        });
                }

                // Уведомляем обоих пользователей
                await Clients.Users(new[] { currentUserId.ToString(), contactGuid.ToString() })
                    .SendAsync("ContactDeleted", new
                    {
                        user1Id = currentUserId.ToString(),
                        user2Id = contactGuid.ToString()
                    });

                _logger.LogInformation($"User {currentUserId} deleted contact {contactGuid} and chat {chat?.Id}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DeleteContactAndChat");
                throw new HubException("Ошибка при удалении контакта и чата");
            }
        }







        public async Task UpdateUserProfile(UpdateProfileDto updatedUser)
        {
            var currentUserId = GetUserId();

            // Проверяем авторизацию
            var jwtUserId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (jwtUserId == null || jwtUserId != currentUserId.ToString())
                throw new HubException("Access denied");

        
            if (!string.IsNullOrEmpty(updatedUser.Username))
            {
                await _userService.UpdateUsernameAsync(currentUserId, updatedUser.Username);
            }

            if (!string.IsNullOrEmpty(updatedUser.Email))
            {
                await _userService.UpdateEmailAsync(currentUserId, updatedUser.Email);
            }

            if (!string.IsNullOrEmpty(updatedUser.DisplayName))
            {
                await _userService.UpdateDisplayNameAsync(currentUserId, updatedUser.DisplayName);
            }

            if (updatedUser.BirthDate.HasValue)
            {
                await _userService.UpdateBirthDateAsync(currentUserId, updatedUser.BirthDate.Value);
            }

            
            if (!string.IsNullOrEmpty(updatedUser.PhotoUrl))
            {
                await _userService.UpdateAvatarUrlAsync(currentUserId, updatedUser.PhotoUrl);
            }

            var updatedProfile = await _userService.GetUserProfileAsync(currentUserId);

            // Рассылаем обновленные данные всем подключенным пользователям
            await Clients.All.SendAsync("UserProfileUpdated", new
            {
                userId = currentUserId.ToString(),
                username = updatedProfile.Username,
                displayName = updatedProfile.DisplayName,
                email = updatedProfile.Email,
                photoUrl = updatedProfile.PhotoUrl,
                birthDate = updatedProfile.BirthDate,
                updatedAt = DateTime.UtcNow
            });

            _logger.LogInformation($"User profile updated via SignalR: {currentUserId}");
        }

        public async Task MarkMessageAsRead(Guid messageId)
        {
            var userId = GetUserId();

            // Обновляем статус в базе
            await _chatService.MarkMessageAsReadAsync(messageId);

            // Получаем сообщение, чтобы знать чат и отправителя 
            var message = await _chatService.GetMessageByIdAsync(messageId);
            if (message == null) return;

            // Уведомляем всех в чате, что сообщение прочитано этим пользователем
            await Clients.Group(message.ChatId.ToString()).SendAsync("MessageRead", new
            {
                MessageId = messageId,
                ReaderId = userId
            });
        }

        public async Task MarkAllMessagesAsRead(Guid chatId)
        {
            var userId = GetUserId();

            await _chatService.MarkAllMessagesAsReadAsync(chatId, userId);

            // Получаем чат чтобы найти второго пользователя
            var chat = await _chatService.GetChatByIdAsync(chatId);
            if (chat == null) return;

            var otherUserId = chat.UserId1 == userId ? chat.UserId2 : chat.UserId1;

            // Уведомляем конкретного пользователя, что ВСЕ его сообщения прочитаны
            await Clients.User(otherUserId.ToString()).SendAsync("AllMessagesRead", new
            {
                ChatId = chatId,
                ReaderId = userId,
                ReadAt = DateTime.UtcNow
            });

            _logger.LogInformation($"User {userId} marked all messages as read in chat {chatId}");
        }


        // Подписка на статус пользователя
        public async Task SubscribeToUserStatus(string userId)
        {
            if (!Guid.TryParse(userId, out var parsedUserId))
                throw new HubException("Invalid user ID");

            await Groups.AddToGroupAsync(Context.ConnectionId, $"status-{userId}");

            // Получаем текущий флаг IsOnline
            var isOnline = await _userService.GetIsOnlineAsync(parsedUserId);

            // Если оффлайн, получаем LastSeen
            DateTime? lastSeen = null;
            if (!isOnline)
                lastSeen = await _userService.GetLastSeenAsync(parsedUserId);

            await Clients.Caller.SendAsync("UserStatusChanged", new
            {
                UserId = parsedUserId,
                IsOnline = isOnline,
                LastSeen = lastSeen
            });
        }

        // Запросить текущий статус пользователя
        public async Task<UserStatusDto> RequestUserStatus(string userId)
        {
            if (!Guid.TryParse(userId, out var parsedUserId))
                throw new HubException("Invalid user ID");

            var isOnline = await _userService.GetIsOnlineAsync(parsedUserId);

            DateTime? lastSeen = null;
            if (!isOnline)
                lastSeen = await _userService.GetLastSeenAsync(parsedUserId);

            return new UserStatusDto
            {
                UserId = parsedUserId,
                IsOnline = isOnline,
                LastSeen = lastSeen
            };
        }

        public class UserStatusDto
        {
            public Guid UserId { get; set; }
            public bool IsOnline { get; set; }
            public DateTime? LastSeen { get; set; }
        }


        public override async Task OnConnectedAsync()
        {
            var userId = GetUserId();
            _logger.LogInformation($"User {userId} connected");

            await Groups.AddToGroupAsync(Context.ConnectionId, userId.ToString());

            // При коннекте: ставим онлайн и обновляем LastSeen
            await _userService.UpdateIsOnlineAsync(userId, true);
            //await _userService.UpdateLastSeenAsync(userId, DateTime.UtcNow);

            // Уведомляем подписанных, что пользователь онлайн
            await Clients.Group($"status-{userId}").SendAsync("UserStatusChanged", new
            {
                UserId = userId,
                IsOnline = true,
                LastSeen = DateTime.UtcNow
            });

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = GetUserId();

            // При дисконнекте ставим оффлайн и обновляем LastSeen
            await _userService.UpdateIsOnlineAsync(userId, false);
            await _userService.UpdateLastSeenAsync(userId, DateTime.UtcNow);

            // Уведомляем подписанных, что пользователь вышел
            await Clients.Group($"status-{userId}").SendAsync("UserStatusChanged", new
            {
                UserId = userId,
                IsOnline = false,
                LastSeen = DateTime.UtcNow
            });

            _logger.LogInformation($"User {userId} disconnected");
            await base.OnDisconnectedAsync(exception);
        }

        public async Task JoinChat(string chatId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, chatId);
            _logger.LogInformation($"Connection {Context.ConnectionId} joined chat group {chatId}");
        }

        public async Task SendPrivateMessage(string receiverId, string content)
        {
            var senderId = GetUserId();

            if (!Guid.TryParse(receiverId, out var receiverGuid))
                throw new HubException("Invalid receiver ID");

            var chat = await _chatService.CreateOrGetChatAsync(senderId, receiverGuid);
            var message = await _chatService.SendMessageAsync(chat.Id, senderId, content);

            var messageDto = new MessageDto
            {
                Id = message.Id,
                ChatId = message.ChatId,
                SenderId = message.SenderId,
                Content = message.Content,
                SentAt = message.SentAt,
                SenderDisplayName = message.Sender?.DisplayName?.Value
            };

            await Clients.Group(chat.Id.ToString()).SendAsync("ReceivePrivateMessage", messageDto);

            // Добавляем уведомление для контактов о последнем сообщении
            await Clients.Users(new[] { senderId.ToString(), receiverGuid.ToString() })
                .SendAsync("ContactLastMessageUpdated", new
                {
                    ChatId = chat.Id.ToString(),
                    SenderId = message.SenderId.ToString(),
                    Content = message.Content.ToString(),
                    SentAt = message.SentAt.ToString()
                });


            _logger.LogInformation($"Message {message.Id} sent from {senderId} to chat {chat.Id}");
        }

        private Guid GetUserId()
        {
            var userIdClaim = Context.User?.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                throw new HubException("Unauthorized");
            return userId;
        }
    }

    public class MessageDto
    {
        public Guid Id { get; set; }
        public Guid ChatId { get; set; }
        public Guid SenderId { get; set; }
        public string Content { get; set; }
        public DateTime SentAt { get; set; }
        public string? SenderDisplayName { get; set; }
    }
}

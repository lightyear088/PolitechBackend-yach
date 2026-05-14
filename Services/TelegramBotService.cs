using Microsoft.EntityFrameworkCore;
using PolitechBackend.Data;
using PolitechBackend.Models;
using PolitechBackend.Services.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace PolitechBackend.Services
{
    public class TelegramBotService : ITelegramBotService
    {
        private readonly ITelegramBotClient _botClient;
        private readonly AppDBContext _DBContext;

        public TelegramBotService(ITelegramBotClient botClient, AppDBContext appDBContext)
        {
            _botClient = botClient;
            _DBContext = appDBContext;
        }


        public async Task<AuthResult> SendVerificationCode(long telegramId, string code)
        {
            if (await IsUserRegistered(telegramId))
            {
                await _botClient.SendTextMessageAsync(telegramId, code);
                return AuthResult.Success;
            }
            return AuthResult.TelegramUserNotFound;
        }

        public async Task<bool> IsUserRegistered(long telegramId)
        {
           return await _DBContext.TelegramUsers.FirstOrDefaultAsync(v => v.TelegramId == telegramId) is not null;
        }
    }
    
}

using Telegram.Bot.Types;

namespace PolitechBackend.Services.Interfaces
{
    public interface ITelegramBotService
    {
        public Task<AuthResult> SendVerificationCode(long telegramId, string code);
    }
}

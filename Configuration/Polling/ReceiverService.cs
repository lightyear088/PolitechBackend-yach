using botAssistantForGroups.Domain.Services.Polling.Abstract;
using botAssistantForGroups.Domain.Services.WebHook.Abstract;
using Telegram.Bot;
using Telegram.Bot.Services;

namespace botAssistantForGroups.Domain.Services.Polling
{
    public class ReceiverService : ReceiverServiceBase<UpdateHandler>
    {
        public ReceiverService(
            ITelegramBotClient botClient,
            UpdateHandler updateHandler,
            ILogger<IReceiverService> logger,
            ISwapTechnology swapTechnology)
            : base(botClient, updateHandler, logger, swapTechnology)
        {
        }
    }
}
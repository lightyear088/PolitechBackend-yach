using botAssistantForGroups.Domain.Services.WebHook.Abstract;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Tracker.TelegramBot.Configuration;

namespace botAssistantForGroups.Domain.Services.WebHook
{
    public class SwapTechnology : ISwapTechnology
    {
        private readonly ILogger<SwapTechnology> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly BotConfiguration _botConfig;

        public SwapTechnology(
            ILogger<SwapTechnology> logger,
            IServiceProvider serviceProvider,
            IOptions<BotConfiguration> botOptions)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _botConfig = botOptions.Value;
        }

        /// <inheritdoc/>
        public async Task StopWebHook(CancellationToken cancellationToken)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var botClient = scope.ServiceProvider.GetRequiredService<ITelegramBotClient>();

                _logger.LogInformation("Removing webhook");
                await botClient.DeleteWebhookAsync(cancellationToken: cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error removing webhook", nameof(ex));
            }
        }
    }
}
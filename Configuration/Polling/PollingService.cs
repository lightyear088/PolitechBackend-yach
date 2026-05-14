using botAssistantForGroups.Domain.Services.Polling.Abstract;

namespace botAssistantForGroups.Domain.Services.Polling
{
    public class PollingService : PollingServiceBase<ReceiverService>
    {
        public PollingService(IServiceProvider serviceProvider, ILogger<PollingService> logger)
            : base(serviceProvider, logger)
        {
        }
    }
}
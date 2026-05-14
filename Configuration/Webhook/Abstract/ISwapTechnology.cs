namespace botAssistantForGroups.Domain.Services.WebHook.Abstract
{
    public interface ISwapTechnology
    {
        Task StopWebHook(CancellationToken cancellationToken);
    }
}
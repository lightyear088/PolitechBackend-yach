namespace Tracker.TelegramBot.Configuration
{
    public class BotConfiguration
    {
        public static readonly string Configuration = "BotConfiguration";

        public string BotToken { get; init; } = default!;
        public string HostAddress { get; init; } = default!;
        public string Route { get; init; } = default!;
        public string SecretToken { get; init; } = default!;
        public string DBConnection { get; init; } = default!;
        public string JwtKey { get; init; }
        public string JwtIssuer { get; init; }
        public string JwtAudience { get; init; } 
        public int JwtExpiryInMinutes { get; init; } = 1440;
    }
}
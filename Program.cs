using botAssistantForGroups.Domain.Services.Polling;
using botAssistantForGroups.Domain.Services.WebHook;
using botAssistantForGroups.Domain.Services.WebHook.Abstract;
using Microsoft.EntityFrameworkCore;
using PolitechBackend.Configuration.Webhook;
using PolitechBackend.Data;
using PolitechBackend.Services;
using PolitechBackend.Services.Interfaces;
using PolitechBackend.Services.SecurityService;
using System;
using Telegram.Bot;
using Telegram.Bot.Services;
using Tracker.TelegramBot.Configuration;
using Tracker.TelegramBot.Controllers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

bool isUsedWebHook = false;

var builder = WebApplication.CreateBuilder(args);

// Конфигурация бота
var botConfigurationSection = builder.Configuration.GetSection(BotConfiguration.Configuration);
builder.Services.Configure<BotConfiguration>(botConfigurationSection);
var botConfiguration = botConfigurationSection.Get<BotConfiguration>();

builder.Services.AddHttpClient("telegram_bot_client")
    .AddTypedClient<ITelegramBotClient>((httpClient, sp) =>
    {
        BotConfiguration? botConfig = sp.GetConfiguration<BotConfiguration>();
        TelegramBotClientOptions options = new(botConfig.BotToken);
        return new TelegramBotClient(options, httpClient);
    });

builder.Services.AddDbContext<AppDBContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DBConnection"));
});

builder.Services.AddScoped<UpdateHandler>();

builder.Services.AddScoped<IAuthUserService, AuthUserService>();
builder.Services.AddScoped<IVerificationCodeService, VerificationCodeService>();
builder.Services.AddScoped<ISwapTechnology, SwapTechnology>();
builder.Services.AddScoped<ITelegramBotService, TelegramBotService>();
builder.Services.AddScoped<IScheduleService, ScheduleService>();

var key = Encoding.ASCII.GetBytes(botConfiguration.JwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = botConfiguration.JwtIssuer, // Изменено
        ValidateAudience = true,
        ValidAudience = botConfiguration.JwtAudience, // Изменено
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddControllersWithViews();

if (isUsedWebHook)
{
    builder.Services.AddHostedService<WebhookConfiguration>();
}
else
{
    builder.Services.AddScoped<ReceiverService>();
    builder.Services.AddHostedService<PollingService>();
}

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
        policy =>
        {
            policy
                .SetIsOriginAllowed(_ => true)
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials();
        });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDBContext>();
    db.Database.Migrate();
}

app.UseRouting();

// CORS должен подключаться строго до middleware аутентификации/авторизации
app.UseCors(MyAllowSpecificOrigins);

// ==========================================
// СЕКЦИЯ 3: MIDDLEWARE ДЛЯ JWT (ПОРЯДОК ВАЖЕН!)
// ==========================================
app.UseAuthentication(); // Проверяет наличие и валидность JWT-токена в заголовках
app.UseAuthorization();  // Проверяет права доступа
// ==========================================

// Webhook для Telegram бота
app.MapBotWebhookRoute<BotController>(route: botConfiguration.Route);

// Маршруты API
app.MapControllerRoute(
    name: "default",
    pattern: "api/{controller}/{action=index}/{id?}");

app.Run();
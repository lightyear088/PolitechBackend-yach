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
//builder.Services.AddHostedService<WebhookConfiguration>();

builder.Services.AddScoped<IAuthUserService, AuthUserService>();
builder.Services.AddScoped<IVerificationCodeService, VerificationCodeService>();
builder.Services.AddScoped<ISwapTechnology, SwapTechnology>();
builder.Services.AddScoped<ITelegramBotService, TelegramBotService>();
builder.Services.AddScoped<IScheduleService, ScheduleService>();

builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddControllersWithViews();

// ��������� CORS
if (isUsedWebHook)
{
    builder.Services.AddHostedService<WebhookConfiguration>();
}
else
{
    builder.Services.AddScoped<ReceiverService>();
    builder.Services.AddHostedService<PollingService>();
}
// Настройка CORS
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
//using (var scope = app.Services.CreateScope())
//{
//    var db = scope.ServiceProvider.GetRequiredService<AppDBContext>();
//    db.Database.EnsureCreated();
//}

// Использование CORS должно быть ДО маршрутизации контроллеров
app.UseRouting();

// CORS должен быть до MapControllers / MapControllerRoute
app.UseCors(MyAllowSpecificOrigins);

// Обработка OPTIONS-запросов (важно для CORS)

// Webhook для Telegram бота
app.MapBotWebhookRoute<BotController>(route: botConfiguration.Route);

// Маршруты API
app.MapControllerRoute(
    name: "default",
    pattern: "api/{controller}/{action=index}/{id?}");


app.Run();


using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PolitechBackend.Data;
using PolitechBackend.Models.Enitities;
using PolitechBackend.Services;
using PolitechBackend.Services.Interfaces;
using System;
using System.Globalization;
using System.Threading;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.InlineQueryResults;
using Telegram.Bot.Types.ReplyMarkups;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;
using static System.Net.Mime.MediaTypeNames;

namespace Telegram.Bot.Services;

public class UpdateHandler : IUpdateHandler
{
    private readonly ILogger<UpdateHandler> _logger;
    private readonly ITelegramBotClient _botClient;
    private readonly AppDBContext _DBContext;
    private readonly ScheduleParserService _scheduleParser;
    private readonly IScheduleService _scheduleService;

    public UpdateHandler(
        ILogger<UpdateHandler> logger,
        ITelegramBotClient botClient,
        AppDBContext appDBContext,
        IScheduleService scheduleService)
    {
        _logger = logger;
        _botClient = botClient;
        _DBContext = appDBContext;
        _scheduleParser = new ScheduleParserService();
        _scheduleService = scheduleService;
    }

    public async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
    {
        HandleUpdateAsync(update, cancellationToken);
        
    }

    public async Task HandleUpdateAsync(Update update, CancellationToken cancellationToken)
    {
        var handler = update switch
        {
            { Message: { } message } => BotOnMessageReceived(message, cancellationToken),
            { EditedMessage: { } message } => BotOnMessageReceived(message, cancellationToken),
            { CallbackQuery: { } callbackQuery } => BotOnCallbackQueryReceived(callbackQuery, cancellationToken),
            { InlineQuery: { } inlineQuery } => BotOnInlineQueryReceived(inlineQuery, cancellationToken),
            { ChosenInlineResult: { } chosenInlineResult } => BotOnChosenInlineResultReceived(chosenInlineResult, cancellationToken),
            _ => UnknownUpdateHandlerAsync(update, cancellationToken)
        };
        await handler;
    }



    private async Task<Message?> BotOnCallbackQueryReceived(CallbackQuery callbackQuery, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Received inline keyboard callback from: {CallbackQueryId}", callbackQuery.Id);
        return null;
    }
 

    private async Task BotOnMessageReceived(Message message, CancellationToken cancellationToken)
    {
        if (message.From is null)
        {
            _logger.LogWarning("Received message without sender (From is null)");
            return;
        }

        await CheckUserRegistered(message.From.Id);

        // –û–±—Ä–∞–±–æ—Ç–∫–∞ Excel —Ñ–∞–π–ª–æ–≤
        if (message.Document != null)
        {
            var fileName = message.Document.FileName?.ToLower() ?? "";
            if (fileName.EndsWith(".xlsx") || fileName.EndsWith(".xls"))
            {
                await HandleExcelFile(message, cancellationToken);
                return;
            }
        }

        if (message.Text == "/addTestGroup")
        {
            await AddTestGroups();
        }

       

    }

    private async Task AddTestGroups()
    {
        var groupStrings = new List<string>
        {
            "¡Ã -24-1Ï", "¬Ã -22-1·", "¬Ã -24-1Ï", "ƒœÃ -22-1·", "ƒœÃ -23-1·",
            "ƒœÃ -24-1Ï", "ƒœÃ -25-1·", "ƒœÃ -25-1Ï", "»¬  -22-1·", "»¬  -23-1·",
            "»¬  -24-1·", "»¬  -24-1Ï", "»¬  -25-1Ï", "»—“ -22-1·", "»—“ -22-2·",
            "»—“ -22-3·", "»—“ -23-1·", "»—“ -23-2·", "»—“ -23-3·", "»—“ -24-1·",
            "»—“ -24-2·", "»—“ -24-3·", "»—“ -25-1·", "»—“ -25-2·", "»—“ -25-3·",
            "»“—»-24-1Ï", "»“—»-25-1Ï", "Ã¿  -24-1Ï", "Ã¿  -25-1Ï", "Ã»› -22-1·",
            "Ã»› -23-1·", "Ã»› -24-1·", "Ã»› -24-1Ï", "Ã»› -25-1·", "Ã»› -25-1Ï",
            "ÃÃ -22-1·", "ÃÃ -23-1·", "ÃÃ -24-1·", "ÃÃ -24-1Ï", "ÃÃ -25-1·",
            "ÃÃ -25-1Ï", "Ã“¬Œ-24-1Ï", "Ã“¬Œ-25-1Ï", "œÃ -24-2·", "‘Œœ -22-1·",
            "‘Œœ -23-1·", "‘Œœ -24-1·", "‘Œœ -25-1·"
        };

        var universityGroups = new List<UniversityGroupsModel>();

        foreach (var group in groupStrings)
        {
            var parts = group.Split(new[] { '-', ' ' }, StringSplitOptions.RemoveEmptyEntries);

            string specialty = parts[0];
            int yearOfAdmission = int.Parse(parts[1], CultureInfo.InvariantCulture);
            int groupNumber = int.Parse(parts[2].Substring(0, parts[2].Length - 1), CultureInfo.InvariantCulture);
            char educationLevel = parts[2][^1]; // ÔÓÒÎÂ‰ÌËÈ ÒËÏ‚ÓÎ

            universityGroups.Add(new UniversityGroupsModel
            {
                Faculty = "‘œÃÃ",
                Specialty = specialty,
                YearOfAdmission = yearOfAdmission,
                GroupNumber = groupNumber,
                EducationLevel = educationLevel
            });
        }


        _DBContext.UniversityGroupsModels.AddRange(universityGroups);
        _DBContext.SaveChanges();


        Console.WriteLine("√ÛÔÔ˚ ÛÒÔÂ¯ÌÓ ‰Ó·‡‚ÎÂÌ˚ ‚ ·‡ÁÛ ‰‡ÌÌ˚ı!");
    }

    private async Task<Message?> CheckUserRegistered(long telegramId)
    {
        if (await _DBContext.TelegramUsers.FirstOrDefaultAsync(v => v.TelegramId == telegramId) is null)
        {
            TelegramUsersModel telegramUserData = new TelegramUsersModel(telegramId);
            await _DBContext.TelegramUsers.AddAsync(telegramUserData);
            await _DBContext.SaveChangesAsync();
            return await _botClient.SendTextMessageAsync(telegramId, "–ø–æ–ª—å–∑–æ–≤–∞—Ç–µ–ª—å –¥–æ–±–∞–≤–ª–µ–Ω");
        }
        return await _botClient.SendTextMessageAsync(telegramId, "–ø–æ–ª—å–∑–æ–≤–∞—Ç–µ–ª—å —É–∂–µ –¥–æ–±–∞–≤–ª–µ–Ω");
    }


    private async Task<Message?> UnknownUpdateHandlerAsync(Update update, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private async Task<Message?> BotOnChosenInlineResultReceived(ChosenInlineResult chosenInlineResult, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private async Task<Message?> BotOnInlineQueryReceived(InlineQuery inlineQuery, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private async Task HandleExcelFile(Message message, CancellationToken cancellationToken)
    {
        try
        {
            await _botClient.SendTextMessageAsync(
                message.Chat.Id,
                "–û–±—Ä–∞–±–∞—Ç—ã–≤–∞–Ω–∏–µ Excel",
                cancellationToken: cancellationToken);

            // –ü–æ–ª—É—á–∞–µ–º —Ñ–∞–π–ª
            var file = await _botClient.GetFileAsync(message.Document!.FileId, cancellationToken);
            
            // –°–æ–∑–¥–∞–µ–º –≤—Ä–µ–º–µ–Ω–Ω—ã–π —Ñ–∞–π–ª
            string tempFilePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}_{message.Document.FileName}");
            
            using (var fileStream = new FileStream(tempFilePath, FileMode.Create))
            {
                await _botClient.DownloadFileAsync(file.FilePath!, fileStream, cancellationToken);
            }

            // –ü–∞—Ä—Å–∏–º —Ñ–∞–π–ª
            var schedule = _scheduleParser.Parse(tempFilePath);

            // –°–æ—Ö—Ä–∞–Ω—è–µ–º –≤ –±–∞–∑—É –¥–∞–Ω–Ω—ã—Ö
            int totalLessons = await _scheduleService.SaveScheduleAsync(schedule);

            // –û—Ç–ø—Ä–∞–≤–ª—è–µ–º —Ä–µ–∑—É–ª—å—Ç–∞—Ç
            int groupsCount = schedule.Groups.Count;

            await _botClient.SendTextMessageAsync(
                message.Chat.Id,
                $" –§–∞–π–ª —É—Å–ø–µ—à–Ω–æ –æ–±—Ä–∞–±–æ—Ç–∞–Ω –∏ —Å–æ—Ö—Ä–∞–Ω—ë–Ω –≤ –±–∞–∑—É –¥–∞–Ω–Ω—ã—Ö!\n\n" +
                $" –ù–∞–π–¥–µ–Ω–æ –≥—Ä—É–ø–ø: {groupsCount}\n" +
                $" –í—Å–µ–≥–æ –∑–∞–Ω—è—Ç–∏–π: {totalLessons}",
                cancellationToken: cancellationToken);

            // –£–¥–∞–ª—è–µ–º –≤—Ä–µ–º–µ–Ω–Ω—ã–π —Ñ–∞–π–ª
            if (System.IO.File.Exists(tempFilePath))
            {
                System.IO.File.Delete(tempFilePath);
            }
        }
        catch (Exception ex)
        {
            await _botClient.SendTextMessageAsync(
                message.Chat.Id,
                $" –û—à–∏–±–∫–∞ –ø—Ä–∏ –æ–±—Ä–∞–±–æ—Ç–∫–µ —Ñ–∞–π–ª–∞: {ex.Message}",
                cancellationToken: cancellationToken);
        }
    }



    public Task HandlePollingErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Pqc.Crypto.Lms;
using PolitechBackend.Data;
using PolitechBackend.Models.Enitities;
using PolitechBackend.Services.Interfaces;
using PolitechBackend.Services.SecurityService;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;

namespace PolitechBackend.Services
{
    public class AuthUserService : IAuthUserService
    {

        private readonly AppDBContext _DBContext;
        private readonly IVerificationCodeService _VerificationCodeService;
        private readonly ITelegramBotService _TelegramBotService;

        public AuthUserService(AppDBContext appDBContext, IVerificationCodeService generateVerificationCodeService, ITelegramBotService telegramBotService) 
        {
            _DBContext = appDBContext;
            _VerificationCodeService = generateVerificationCodeService;
            _TelegramBotService = telegramBotService;
        }

        public async Task<UserData?> RegisterUserAndReturn(UserData userData)
        {
            try
            {
                await _DBContext.UserDatas.AddAsync(userData);
                await _DBContext.SaveChangesAsync();

                var createdUser = await _DBContext.UserDatas
                    .Include(u => u.UniversityGroup)
                    .FirstOrDefaultAsync(u => u.Id == userData.Id);

                return createdUser;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return null;
            }
        }



        public async Task<AuthResult> SendVerificationCode(AuthorizationMethods authorizationMethod, string address)
        {

            string code = await _VerificationCodeService.GenerateVerificationCode(address);
            switch (authorizationMethod) 
            { 
                case AuthorizationMethods.Email:
                    EmailService emailService = new EmailService();
                    bool isSentEmail = await emailService.SendCodeEmailAsync(address,code);
                    if (isSentEmail)
                    {
                        return AuthResult.Success;
                    }
                    return AuthResult.InvalidEmail;
                case AuthorizationMethods.Telegram:
                    return await _TelegramBotService.SendVerificationCode(long.Parse(address), code);

                default:
                    break;
            }
            return AuthResult.Error;

        }

        public async Task<AuthResult> CheckVerificationCode(string address, string code)
        {
            return await _VerificationCodeService.CheckValidCode(address, code);
        }

        public async Task<UserData?> GetUserData(AuthorizationMethods authorizationMethod, string address)
        {
            switch (authorizationMethod)
            {
                case AuthorizationMethods.Email:

                    return await _DBContext.UserDatas.FirstOrDefaultAsync(v => v.EmailAddress == address);
                case AuthorizationMethods.Telegram:
                    long telegramId = long.Parse(address);
                    return await _DBContext.UserDatas.FirstOrDefaultAsync(v => v.TelegramId == telegramId);

                default:
                    return null;
            }
        }



        public async Task<bool> IsUserRegistration(AuthorizationMethods authorizationMethod, string address)
        {
            switch (authorizationMethod) {
                case AuthorizationMethods.Email:
                    return await _DBContext.UserDatas.FirstOrDefaultAsync(v => v.EmailAddress == address) is not null;
                case AuthorizationMethods.Telegram:
                    long telegramId = long.Parse(address);
                    return await _DBContext.UserDatas.FirstOrDefaultAsync(v => v.EmailAddress == address || v.TelegramId == telegramId) is not null;
                default: return false;
            }
        }
        // Реализация проверки авторизации пользователя по Telegram ID
        public async Task<bool> CheckAuthorizationByTelegramId(long telegramId)
        { 
            var user = await _DBContext.TelegramUsers.FirstOrDefaultAsync(u => u.TelegramId == telegramId);
            return user != null;
        }



        public async Task<List<UniversityGroupsModel>> GetDataUniversity()
        {
            return await _DBContext.UniversityGroupsModels.ToListAsync();
        }
    }

    public enum AuthResult
    {
        Success,
        InvalidEmail,
        TelegramUserNotFound,
        InvalidCode,
        CodeExpired,
        Error
    }
}

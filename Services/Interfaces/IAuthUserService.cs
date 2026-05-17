using PolitechBackend.Models.Enitities;

namespace PolitechBackend.Services.Interfaces
{
    public interface IAuthUserService
    {
        Task<UserData?> RegisterUserAndReturn(UserData userData);
        Task<AuthResult> SendVerificationCode(AuthorizationMethods authorizationMethod, string address);
        Task<AuthResult> CheckVerificationCode(string address, string code);
        Task<bool> IsUserRegistration(AuthorizationMethods authorizationMethod, string address);
        Task<bool> CheckAuthorizationByTelegramId(long telegramId);
        Task<List<UniversityGroupsModel>> GetDataUniversity();
        Task<UserData?> GetUserData(AuthorizationMethods authorizationMethod, string address);
        string GenerateJwtToken(UserData user);
    }
}

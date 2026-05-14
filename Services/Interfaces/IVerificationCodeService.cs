namespace PolitechBackend.Services.Interfaces
{
    public interface IVerificationCodeService
    {
        public Task<string> GenerateVerificationCode(string address);
        public Task<AuthResult> CheckValidCode(string address, string code);
    }
}

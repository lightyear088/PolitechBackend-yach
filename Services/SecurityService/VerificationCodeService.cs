using Microsoft.EntityFrameworkCore;
using PolitechBackend.Data;
using PolitechBackend.Models.Enitities;
using PolitechBackend.Services.Interfaces;
using System;
using System.Security.Cryptography;

namespace PolitechBackend.Services.SecurityService
{
    class VerificationCodeService : IVerificationCodeService
    {
        private readonly AppDBContext _DBContext;

        private readonly long codeLifetime = 15 * 60 * 1000; //15 минут в миллисекундах

        public VerificationCodeService(AppDBContext appDBContext)
        {
            _DBContext = appDBContext;
        }

        public async Task<string> GenerateVerificationCode(string address)
        {
            await CheckExistenceVerificationCode(address);
            string code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            var timeNow = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            await AddCodeData(new VerificationCodeModel(address, code, timeNow));
            return code;
        }

        private async Task CheckExistenceVerificationCode(string address)
        {
            await DeleteCodeDataByAddress(address);
        }


        private async Task AddCodeData(VerificationCodeModel entity)
        {
            await _DBContext.VerificationCodes.AddAsync(entity);
            await _DBContext.SaveChangesAsync();
        }

        private async Task<VerificationCodeModel?> GetCodeDataByAddress(string address)
        {
            return await _DBContext.VerificationCodes.FirstOrDefaultAsync(v => v.Address == address);
        }

        private async Task DeleteCodeDataByAddress(string address)
        {
            VerificationCodeModel? codeData = await GetCodeDataByAddress(address);
            if (codeData is not null)
            {
                _DBContext.VerificationCodes.Remove(codeData);
                await _DBContext.SaveChangesAsync();
            }
        }


        public async Task<AuthResult> CheckValidCode(string address, string code)
        {
            VerificationCodeModel? codeData = await GetCodeDataByAddress(address);
            if (codeData is null) 
            {
                return AuthResult.CodeExpired;
            }

            var timeNow = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            if (codeData.TimeCodeGenerate + codeLifetime < timeNow )
            {
                await DeleteCodeDataByAddress(address);
                return AuthResult.CodeExpired;
            }

            if (codeData.VerificationCode != code)
            {
                return AuthResult.InvalidCode;
            }
            await DeleteCodeDataByAddress(address);
            return AuthResult.Success;
        }
    }
}

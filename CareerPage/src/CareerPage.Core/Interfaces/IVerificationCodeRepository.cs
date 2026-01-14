using CareerPage.Core.Entities;

namespace CareerPage.Core.Interfaces
{
    public interface IVerificationCodeRepository
    {
        Task AddAsync(VerificationCode verificationCode);
        Task<VerificationCode?> GetLatestByEmailAsync(string email);
        Task UpdateAsync(VerificationCode verificationCode);
    }
}
using Microsoft.EntityFrameworkCore;
using CareerPage.Core.Entities;
using CareerPage.Core.Interfaces;
using CareerPage.Infrastructure.Data;

namespace CareerPage.Infrastructure.Repositories
{
    public class VerificationCodeRepository : IVerificationCodeRepository
    {
        private readonly ApplicationDbContext _context;

        public VerificationCodeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(VerificationCode verificationCode)
        {
            await _context.VerificationCodes.AddAsync(verificationCode);
            await _context.SaveChangesAsync();
        }

        public async Task<VerificationCode?> GetLatestByEmailAsync(string email)
        {
            return await _context.VerificationCodes
                .Where(v => v.Email == email)
                .OrderByDescending(v => v.ExpiryDate)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(VerificationCode verificationCode)
        {
            _context.VerificationCodes.Update(verificationCode);
            await _context.SaveChangesAsync();
        }
    }
}
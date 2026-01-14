using CareerPage.Core.Entities;

namespace CareerPage.Core.Interfaces
{
    public interface ICandidateRepository
    {
        Task<Candidate?> GetByIdAsync(int id);
        Task<Candidate?> GetByEmailAsync(string email);
        Task<IEnumerable<Candidate>> GetAllAsync();
        Task AddAsync(Candidate candidate);
        Task UpdateAsync(Candidate candidate);
        Task DeleteAsync(int id);
    }
}
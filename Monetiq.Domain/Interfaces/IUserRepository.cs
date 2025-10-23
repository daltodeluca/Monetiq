using Monetiq.Domain.Entities;

namespace Monetiq.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task AddAsync(UserEntity user);
        Task<UserEntity?> GetByEmailAsync(string email);
        Task<List<UserEntity>> GetAllAsync();
    }
}
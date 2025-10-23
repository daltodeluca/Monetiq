using Microsoft.EntityFrameworkCore;
using Monetiq.Domain.Entities;

namespace Monetiq.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<UserEntity> Users { get; set; } = null!;
        public DbSet<TransactionEntity> Transactions { get; set; } = null!;
    }
}
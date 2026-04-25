
using Microsoft.EntityFrameworkCore;

namespace Application.Abstractions.Data;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<ApiClient> ApiClients { get; }
    DbSet<PaymentTransaction> PaymentTransactions { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

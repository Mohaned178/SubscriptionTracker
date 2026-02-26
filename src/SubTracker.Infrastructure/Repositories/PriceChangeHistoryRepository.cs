using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Models;
using SubTracker.Infrastructure.Data;

namespace SubTracker.Infrastructure.Repositories;

public class PriceChangeHistoryRepository : GenericRepository<PriceChangeHistory>, IPriceChangeHistoryRepository
{
    public PriceChangeHistoryRepository(ApplicationDbContext context) : base(context) { }
}

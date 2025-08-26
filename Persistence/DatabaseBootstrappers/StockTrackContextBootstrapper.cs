using Application.DatabaseBootstrappers;
using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;

namespace Persistence.DatabaseBootstrappers;

public class StockTrackContextBootstrapper(StockTrackContext dbContext) : IStockTrackContextBootstrapper
{
    public async Task BootstrapAsync(CancellationToken cancellationToken)
        => await dbContext.Database.MigrateAsync(cancellationToken);

    public void Bootstrap()
        => dbContext.Database.Migrate();
}
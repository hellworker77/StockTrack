using Application.Contracts.Data.Filters;
using Application.Contracts.Filters;
using Domain.Entities;

namespace Persistence.Filters;

public class BalanceFilter(BalanceFilterDto filter): IFilter<Balance>
{
    public IQueryable<Balance> ApplyFilter(IQueryable<Balance> query)
    {
        if (filter.ResourceIds?.Any() == true)
        {
            query = query.Where(x => filter.ResourceIds.Contains(x.ResourceId));
        }

        if (filter.UnitIds?.Any() == true)
        {
            query = query.Where(x => filter.UnitIds.Contains(x.UnitId));
        }

        return query;
    }
}
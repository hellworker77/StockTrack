using Application.Contracts.Data.Filters;
using Application.Contracts.Filters;
using Domain.Entities;

namespace Persistence.Filters;

public class ReceiptFilter(ReceiptFilterDto filter): IFilter<ReceiptDocument>
{
    public IQueryable<ReceiptDocument> ApplyFilter(IQueryable<ReceiptDocument> query)
    {
        if (filter.ReceiptIds?.Any() == true)
        {
            query = query.Where(r => filter.ReceiptIds.Contains(r.Id));
        }
    
        if (filter.StartDate.HasValue)
        {
            query = query.Where(r => r.Date >= filter.StartDate.Value);
        }
    
        if (filter.EndDate.HasValue)
        {
            query = query.Where(r => r.Date <= filter.EndDate.Value);
        }

        if (filter.ResourceIds?.Any() == true)
        {
            query = query.Where(r => r.ReceiptItems.Any(item => filter.ResourceIds.Contains(item.ResourceId)));
        }
    
        if (filter.UnitIds?.Any() == true)
        {
            query = query.Where(r => r.ReceiptItems.Any(item => filter.UnitIds.Contains(item.UnitId)));
        }

        return query;
    }
}
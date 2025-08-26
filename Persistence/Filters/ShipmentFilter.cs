using Application.Contracts.Data.Filters;
using Application.Contracts.Filters;
using Domain.Entities;

namespace Persistence.Filters;

public class ShipmentFilter(ShipmentFilterDto filter): IFilter<ShipmentDocument>
{
    public IQueryable<ShipmentDocument> ApplyFilter(IQueryable<ShipmentDocument> query)
    {
        if (filter.ShipmentIds?.Any() == true)
        {
            query = query.Where(s => filter.ShipmentIds.Contains(s.Id));
        }
    
        if (filter.StartDate.HasValue)
        {
            query = query.Where(s => s.Date >= filter.StartDate.Value);
        }
    
        if (filter.EndDate.HasValue)
        {
            query = query.Where(s => s.Date <= filter.EndDate.Value);
        }

        if (filter.ClientIds?.Any() == true)
        {
            query = query.Where(s => filter.ClientIds.Contains(s.ClientId));
        }

        if (filter.ResourceIds?.Any() == true)
        {
            query = query.Where(s => s.ShipmentItems.Any(item => filter.ResourceIds.Contains(item.ResourceId)));
        }

        if (filter.UnitIds?.Any() == true)
        {
            query = query.Where(s => s.ShipmentItems.Any(item => filter.UnitIds.Contains(item.UnitId)));
        }

        return query;
    }
}
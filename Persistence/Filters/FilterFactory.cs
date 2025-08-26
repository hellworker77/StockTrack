using Application.Contracts.Data.Filters;
using Application.Contracts.Filters;
using Domain.Entities;

namespace Persistence.Filters;

public class FilterFactory<TEntity>: IFilterFactory<TEntity>
{
    public IFilter<TEntity> Create(object dto)
    {
        return dto switch
        {
            BalanceFilterDto balanceFilterDto when typeof(TEntity) == typeof(Balance)
                => (IFilter<TEntity>)new BalanceFilter(balanceFilterDto),
            
            ReceiptFilterDto receiptFilterDto when typeof(TEntity) == typeof(ReceiptDocument)
                => (IFilter<TEntity>)new ReceiptFilter(receiptFilterDto),
            
            ShipmentFilterDto shipmentFilterDto when typeof(TEntity) == typeof(ShipmentDocument)
                => (IFilter<TEntity>)new ShipmentFilter(shipmentFilterDto),
            
            _=> throw new NotImplementedException(),
        };
    }
}
using System.Linq.Expressions;
using Domain.Contracts;
using Domain.Entities;
using Domain.Entities.Abstract;

namespace Constants;

public static class FiltersForSelectOptions
{
    public static Func<IQueryable<T>, IQueryable<T>>? GenerateFilter<T>(this Type entityType,
        FilterScope scope,
        Guid? id)
        where T : INamedEntity
    {
        return (entityType, scope) switch
        {
            (Type t, FilterScope.Client) when t == typeof(Client) =>
                id is not null
                    ? MakeFilter<T, Client>(c => c.ShipmentDocuments.Any(d => d.Id == id) || !c.IsArchived)
                    : MakeFilter<T, Client>(c => c.ShipmentDocuments.Any() || !c.IsArchived),

            (Type t, FilterScope.UnitBalance) when t == typeof(Unit) =>
                MakeFilter<T, Unit>(c => c.Balances.Any() || !c.IsArchived),

            (Type t, FilterScope.UnitReceipt) when t == typeof(Unit) =>
                id is not null
                    ? MakeFilter<T, Unit>(c => c.ReceiptItems.Any(x => x.ReceiptDocumentId == id) || !c.IsArchived)
                    : MakeFilter<T, Unit>(c => c.ReceiptItems.Any() || !c.IsArchived),
            
            (Type t, FilterScope.UnitShipment) when t == typeof(Unit) =>
                id is not null
                    ? MakeFilter<T, Unit>(c => c.ShipmentItems.Any(x => x.ShipmentDocumentId == id) || !c.IsArchived)
                    : MakeFilter<T, Unit>(c => c.ShipmentItems.Any() || !c.IsArchived),

            (Type t, FilterScope.ResourceBalance) when t == typeof(Resource) =>
                MakeFilter<T, Resource>(c => c.Balances.Any() || !c.IsArchived),

            (Type t, FilterScope.ResourceReceipt) when t == typeof(Resource) =>
                id is not null
                    ? MakeFilter<T, Resource>(c => c.ReceiptItems.Any(x => x.ReceiptDocumentId == id) || !c.IsArchived)
                    : MakeFilter<T, Resource>(c => c.ReceiptItems.Any() || !c.IsArchived),

            (Type t, FilterScope.ResourceShipment) when t == typeof(Resource) =>
                id is not null
                    ? MakeFilter<T, Resource>(c => c.ShipmentItems.Any(x => x.ShipmentDocumentId == id) || !c.IsArchived)
                    : MakeFilter<T, Resource>(c => c.ShipmentItems.Any() || !c.IsArchived),

            (Type, FilterScope.Receipt) => null,

            (Type, FilterScope.Shipment) => null,

            _ => throw new NotImplementedException(
                $"Фильтр для типа {typeof(T).Name} не реализован.")
        };
    }

    private static Func<IQueryable<T>, IQueryable<T>> MakeFilter<T, TSpecific>(
        Expression<Func<TSpecific, bool>> predicate)
        where TSpecific : class, INamedEntity
        where T : INamedEntity
    {
        return q => ((IQueryable<TSpecific>)q).Where(predicate).Cast<T>();
    }
}
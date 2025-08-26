using Application.Contracts.Data.Client;
using Application.Contracts.Data.Receipt;
using Application.Contracts.Data.Resource;
using Application.Contracts.Data.Shipment;
using Application.Contracts.Data.Unit;
using Application.Contracts.Feature;

namespace Constants;

public static class WithNameConstants
{
    public static string GenerateCanNotSaveErrorMessage(this IWithName dto)
    {
        return dto.GetType() switch
        {
            Type t when t == typeof(ClientDto) => "В системе уже зарегистрирован клиент с таким наименованием.",

            Type t when t == typeof(UnitDto) => "В системе уже зарегистрирована единица измерения с таким наименованием.",

            Type t when t == typeof(ResourceDto) => "В системе уже зарегистрирован ресурс с таким наименованием.",

            Type t when t == typeof(ReceiptCreateUpdateDto) => "В системе уже зарегистрирована накладная с таким номером.",

            Type t when t == typeof(ShipmentCreateUpdateDto) => "В системе уже зарегистрирован документ отгрузки с таким номером.",
            
            _ => throw new NotImplementedException($"Генерация сообщения для типа {dto.GetType().Name} не реализована.")
        };
    }
}
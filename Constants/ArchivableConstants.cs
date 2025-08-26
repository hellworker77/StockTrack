using Domain.Entities;
using Domain.Entities.Abstract;

namespace Constants;

public static class ArchivableConstants
{
    public static string GenerateDeleteArchivableErrorMessage(this ArchivableEntity entity)
    {
        return entity.GetType() switch
        {
            Type t when t == typeof(Client) => "Невозможно удалить клиента, т.к. в системе существует отгрузка, использующая его.",

            Type t when t == typeof(Unit) => "Невозможно удалить единицу измерения, так как она используется.",

            Type t when t == typeof(Resource) => "Невозможно удалить ресурс, так как он используется.",

            _ => throw new NotImplementedException($"Генерация сообщения для типа {entity.GetType().Name} не реализована.")
        };
    }
    
    public static string GenerateCreateArchivableErrorMessage(this ArchivableEntity entity)
    {
        return entity.GetType() switch
        {
            Type t when t == typeof(Client) => "В системе уже зарегистрирован клиент с таким наименованием.",

            Type t when t == typeof(Unit) => "В системе уже зарегистрирована единица измерения с таким наименованием.",

            Type t when t == typeof(Resource) => "В системе уже зарегистрирован ресурс с таким наименованием.",

            _ => throw new NotImplementedException($"Генерация сообщения для типа {entity.GetType().Name} не реализована.")
        };
    }
}
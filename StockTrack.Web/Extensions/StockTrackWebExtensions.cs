using Application.Contracts.Data.Client;
using Application.Contracts.Data.Receipt;
using Application.Contracts.Data.Resource;
using Application.Contracts.Data.Shipment;
using Application.Contracts.Data.Unit;
using Application.Contracts.Filters;
using Application.DatabaseBootstrappers;
using Application.Mappers;
using Application.Repositories;
using Application.Repositories.Contracts;
using Application.Services;
using Application.Services.Contracts;
using Domain.Entities;
using FluentValidation;
using FluentValidation.AspNetCore;
using Infrastructure.Middlewares;
using Infrastructure.Services;
using Infrastructure.Services.Contracts;
using Infrastructure.Validators;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;
using Persistence.DatabaseBootstrappers;
using Persistence.Filters;
using Persistence.Repositories;
using Persistence.Repositories.Contracts;

namespace StockTrack.Web.Extensions;

internal static class StockTrackWebExtensions
{
    internal static IServiceCollection AddValidators(this IServiceCollection services)
        => services
            .AddSingleton<IValidatorInterceptor, ThrowOnValidationInterceptor>()
            .AddFluentValidationAutoValidation()
            .AddValidatorsFromAssemblyContaining(typeof(ClientDtoValidator));

    internal static IServiceCollection AddMappers(this IServiceCollection services)
    {
        var typeAdapterConfig = TypeAdapterConfig.GlobalSettings;
        typeAdapterConfig.Scan(typeof(ReceiptMapper).Assembly);
        var mapperConfig = new Mapper(typeAdapterConfig);

        return services
            .AddSingleton<IMapper>(mapperConfig);
    }

    internal static IServiceCollection AddServices(this IServiceCollection services)
        => services
            .AddScoped<ICanSaveService<UnitDto>, CanSaveService<UnitDto, Unit>>()
            .AddScoped<ICanSaveService<ClientDto>, CanSaveService<ClientDto, Client>>()
            .AddScoped<ICanSaveService<ResourceDto>, CanSaveService<ResourceDto, Resource>>()
            .AddScoped<ICanSaveService<ReceiptCreateUpdateDto>,
                CanSaveService<ReceiptCreateUpdateDto, ReceiptDocument>>()
            .AddScoped<ICanSaveService<ShipmentCreateUpdateDto>,
                CanSaveService<ShipmentCreateUpdateDto, ShipmentDocument>>()
            .AddScoped<IArchivableCrudService<ClientDto, Client>,
                ArchivableCrudService<Client, ClientDto, IArchivablePagedRepository<Client>>>()
            .AddScoped<IArchivableCrudService<ResourceDto, Resource>,
                ArchivableCrudService<Resource, ResourceDto, IArchivablePagedRepository<Resource>>>()
            .AddScoped<IArchivableCrudService<UnitDto, Unit>,
                ArchivableCrudService<Unit, UnitDto, IArchivablePagedRepository<Unit>>>()
            .AddScoped<IBalanceService, BalanceService>()
            .AddScoped<IReceiptService, ReceiptService>()
            .AddScoped<IShipmentService, ShipmentService>()
            .AddScoped(typeof(ISelectOptionService<>), typeof(SelectOptionService<>));

    internal static IServiceCollection AddRepositories(this IServiceCollection services)
        => services
            .AddScoped<IBalanceRepository, BalanceRepository>()
            .AddScoped(typeof(IArchivablePagedRepository<>), typeof(ArchivablePagedRepository<>))
            .AddScoped(typeof(IFilteredPageRepository<,>), typeof(FilteredPageRepository<,>))
            .AddScoped(typeof(INameExceptRepository<>), typeof(NameExceptRepository<>))
            .AddScoped(typeof(IRepository<>), typeof(Repository<>))
            .AddScoped(typeof(IFilterFactory<>), typeof(FilterFactory<>));

    internal static IServiceCollection AddDbContexts(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IStockTrackContextBootstrapper, StockTrackContextBootstrapper>();

        var connectionString = configuration.GetConnectionString("masterDb");

        return services.AddDbContext<StockTrackContext>(options =>
        {
            options.UseNpgsql(connectionString,
                builder => builder.MigrationsAssembly("StockTrack.Web"));
            options.UseLazyLoadingProxies();
        });
    }
}
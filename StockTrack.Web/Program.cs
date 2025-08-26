#region builder

using Application.DatabaseBootstrappers;
using Infrastructure.Middlewares;
using StockTrack.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services
    .AddValidators()
    .AddMappers()
    .AddServices()
    .AddRepositories()
    .AddDbContexts(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()   
            .AllowAnyMethod()   
            .AllowAnyHeader();
    });
});

#endregion

#region app

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

using var scope = app.Services.CreateScope();
var bootstrapper = scope.ServiceProvider.GetService<IStockTrackContextBootstrapper>();
await bootstrapper.BootstrapAsync(CancellationToken.None);

app.UseCors("AllowAll");

app.MapControllers();
app.Run();

#endregion
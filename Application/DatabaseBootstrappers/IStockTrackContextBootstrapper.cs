namespace Application.DatabaseBootstrappers;

public interface IStockTrackContextBootstrapper
{
    Task BootstrapAsync(CancellationToken cancellationToken);
    
    void Bootstrap();
}
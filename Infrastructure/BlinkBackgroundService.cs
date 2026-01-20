using CleanDesignBrain.Application.UseCases;

namespace CleanDesignBrain.Infrastructure;

public class BlinkBackgroundService : BackgroundService
{
    private readonly BlinkIfAllowedUseCase _useCase;

    public BlinkBackgroundService(BlinkIfAllowedUseCase useCase)
    {
        _useCase = useCase;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            await _useCase.ExecuteAsync();
        }
    }
}
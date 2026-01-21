using CleanDesignBrain.Application.UseCases;

namespace CleanDesignBrain.Infrastructure;
public class TiredBackgroundService :BackgroundService
{
    private readonly MakeSleepyUseCase _useCase;
    private readonly AlertIfSleepyUseCase _alertIfSleepy;

    public TiredBackgroundService(MakeSleepyUseCase useCase, AlertIfSleepyUseCase alertIfSleepy)
    {
        _useCase = useCase;
        _alertIfSleepy = alertIfSleepy;
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            _useCase.Execute();
            await _alertIfSleepy.ExecuteTiredAsync();
        }
    }
}
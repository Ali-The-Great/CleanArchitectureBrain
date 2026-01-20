using CleanDesignBrain.Application.UseCases;

namespace CleanDesignBrain.Infrastructure;


public class HungerBackgroundService : BackgroundService
{
    private readonly AlertIfHungryUseCase _useCase;
    private readonly MakeHungryUseCase _makeHungry;

    public HungerBackgroundService(AlertIfHungryUseCase useCase, MakeHungryUseCase makeHungry)
    {
        _useCase = useCase;
        _makeHungry = makeHungry;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(20), stoppingToken);
            _makeHungry.Execute();
            await _useCase.ExecuteAsync();
        }
    }
}
namespace CleanDesignBrain.Application.UseCases;

using CleanDesignBrain.Application.Ports;
using CleanDesignBrain.Domain;


public class AlertIfSleepyUseCase
{
    private readonly Brain _brain;
    private readonly ITiredExecutor _executor;

    public AlertIfSleepyUseCase(Brain brain, ITiredExecutor executor)
    {
        _brain = brain;
        _executor = executor;
    }

    public async Task ExecuteTiredAsync()
    {
        if (_brain.CanSleep())
        {
            await _executor.ExecuteTiredAsync();
        }
    }
}
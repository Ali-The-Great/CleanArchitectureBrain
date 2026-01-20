using CleanDesignBrain.Application.Ports;
using CleanDesignBrain.Domain;

namespace CleanDesignBrain.Application.UseCases;

public class AlertIfHungryUseCase
{
    private readonly Brain _brain;
    private readonly IHungerAlerter _hungerAlerter;

    public AlertIfHungryUseCase(Brain brain, IHungerAlerter hungerAlerter)
    {
        _brain = brain;
        _hungerAlerter = hungerAlerter;
    }

    public async Task ExecuteAsync()
    {
        if (_brain.CanEat())
        {
            await _hungerAlerter.AlertHungerAsync();
        }
    }
}
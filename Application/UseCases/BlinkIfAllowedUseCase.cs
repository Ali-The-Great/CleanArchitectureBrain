namespace CleanDesignBrain.Application.UseCases;
using CleanDesignBrain.Application.Ports;
using CleanDesignBrain.Domain;

public class BlinkIfAllowedUseCase
{
    private readonly Brain _brain;
    private readonly IBlinkExecutor _blinkExecutor;

    public BlinkIfAllowedUseCase(Brain brain, IBlinkExecutor blinkExecutor)
    {
        _brain = brain;
        _blinkExecutor = blinkExecutor;
    }

    public async Task ExecuteAsync()
    {
        if (_brain.CanBlink())
        {
            await _blinkExecutor.ExecuteBlinkAsync();
        }
    }
}
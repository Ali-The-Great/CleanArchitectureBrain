namespace CleanDesignBrain.Application.UseCases;
using CleanDesignBrain.Domain;
public class SleepUseCase
{
    private readonly Brain _brain;

    public SleepUseCase(Brain brain)
    {
        _brain = brain;
    }

    public void Execute()
    {
        _brain.Sleep();
    }
}
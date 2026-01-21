using CleanDesignBrain.Domain;

namespace CleanDesignBrain.Application.UseCases;

public class MakeSleepyUseCase
{
    private readonly Brain _brain;

    public MakeSleepyUseCase(Brain brain)
    {
        _brain = brain;
    }

    public void Execute()
    {
        _brain.BecomeTired();
    }
}
using CleanDesignBrain.Domain;

namespace CleanDesignBrain.Application.UseCases;

public class MakeHungryUseCase
{
    private readonly Brain _brain;

    public MakeHungryUseCase(Brain brain)
    {
        _brain = brain;
    }

    public void Execute()
    {
        _brain.BecomeHungry();
    }
}
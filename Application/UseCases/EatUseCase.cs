namespace CleanDesignBrain.Application.UseCases;
using CleanDesignBrain.Domain;

public class EatUseCase
{
    private readonly Brain _brain;

    public EatUseCase(Brain brain)
    {
        _brain = brain;
    }

    public void Execute()
    {
        _brain.Eat();
    }
    
}
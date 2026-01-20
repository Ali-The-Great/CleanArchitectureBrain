namespace CleanDesignBrain.Domain;

public class Brain
{
    public bool IsAwake { get; private set; } = true;
    public bool IsHungry { get; private set; } = false;

    public void Sleep()
    {
        IsAwake = false;
    }

    public bool CanBlink() => IsAwake;

    public bool CanEat() => IsHungry;

    public void Eat()
    {
        if (!IsHungry)
            return;

        IsHungry = false;
    }
    
    public void BecomeHungry()
    {   
        IsHungry = true;
    }

}
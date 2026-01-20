namespace CleanDesignBrain.Application.Ports;

public interface IHungerAlerter
{
    Task AlertHungerAsync();
}
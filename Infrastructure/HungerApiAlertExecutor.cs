namespace CleanDesignBrain.Infrastructure;

using CleanDesignBrain.Application.Ports;
public class HungerApiAlertExecutor : IHungerAlerter
{
    public async Task AlertHungerAsync()
    {
        Console.WriteLine("I AM HUNGRY!!!!");
        await Task.CompletedTask;
    }
}
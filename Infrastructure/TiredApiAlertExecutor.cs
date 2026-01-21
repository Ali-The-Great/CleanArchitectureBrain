using CleanDesignBrain.Application.Ports;

namespace CleanDesignBrain.Infrastructure;

public class TiredApiAlertExecutor : ITiredExecutor
{
    public async Task ExecuteTiredAsync()
    {
        Console.WriteLine("I am tired...");
        await Task.CompletedTask;
    }
}
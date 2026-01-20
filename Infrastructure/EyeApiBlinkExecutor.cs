namespace CleanDesignBrain.Infrastructure;

using CleanDesignBrain.Application.Ports;

public class EyeApiBlinkExecutor: IBlinkExecutor
{
    public async Task ExecuteBlinkAsync()
    {
        // Simulate calling an external API / hardware
        Console.WriteLine("👁 Eye blinked");
        await Task.CompletedTask;
    }
        
}
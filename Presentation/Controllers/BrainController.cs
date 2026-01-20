using CleanDesignBrain.Application.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace CleanDesignBrain.Presentation.Controllers;

[ApiController]
[Route("api/brain")]

public class BrainController : ControllerBase
{
    
    private readonly SleepUseCase _sleepUseCase;
    private readonly EatUseCase _eatUseCase;
    
    public BrainController(SleepUseCase sleepUseCase, EatUseCase eatUseCase)
    {
        _sleepUseCase = sleepUseCase;
        _eatUseCase = eatUseCase;
    }

    [HttpPost("sleep")]
    public IActionResult Sleep()
    {
        _sleepUseCase.Execute();
        return Ok("😴 Brain is now sleeping");
    }
    
    [HttpPost("eat")]
    public IActionResult Eat()
    {
        _eatUseCase.Execute();
        return Ok("EATING ! YUM !");
    }
}
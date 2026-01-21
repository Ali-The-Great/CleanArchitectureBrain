using CleanDesignBrain.Application.Ports;
using CleanDesignBrain.Application.UseCases;
using CleanDesignBrain.Domain;
using CleanDesignBrain.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Domain
builder.Services.AddSingleton<Brain>();

// Application
builder.Services.AddScoped<SleepUseCase>();
builder.Services.AddScoped<BlinkIfAllowedUseCase>();
builder.Services.AddScoped<AlertIfHungryUseCase>();
builder.Services.AddScoped<EatUseCase>();
builder.Services.AddScoped<MakeHungryUseCase>();
builder.Services.AddScoped<MakeSleepyUseCase>();
builder.Services.AddScoped<AlertIfSleepyUseCase>();

// Infrastructure
builder.Services.AddScoped<IBlinkExecutor, EyeApiBlinkExecutor>();
builder.Services.AddHostedService<BlinkBackgroundService>();
builder.Services.AddScoped<IHungerAlerter, HungerApiAlertExecutor>();
builder.Services.AddHostedService<HungerBackgroundService>();
builder.Services.AddScoped<ITiredExecutor, TiredApiAlertExecutor>();
builder.Services.AddHostedService<TiredBackgroundService>();


var app = builder.Build();

app.MapControllers();
app.MapGet("/", () => "API is running");
app.Run();
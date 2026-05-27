using regexp01;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddScoped<iWhatSolverCanDo, templateSolver>();
builder.Services.AddSingleton<iJsonDocProvider, jsonDocProvider>();


var host = builder.Build();
host.Run();
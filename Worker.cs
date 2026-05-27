namespace regexp01;

public class Worker(IServiceProvider _servProvider, ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var aTemp = _servProvider.CreateScope().ServiceProvider.GetRequiredService<iWhatSolverCanDo>();
        var aTemplate = System.IO.File.ReadAllText("theTemplate.txt");
        var hihi = aTemp.solveTheResult(aTemplate);
        Console.WriteLine(hihi);

        Environment.Exit(0);
    }
}

using System.ComponentModel;
using System.Diagnostics;

namespace Monitor.Worker;

public class  Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;

    public Worker(ILogger<Worker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
       using var cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");

        cpuCounter.NextValue();

        while (!stoppingToken.IsCancellationRequested)
        {
            float cpuUsage = cpuCounter.NextValue();

            //Aqui pegamos a memoria RAM disponível
            using var ramCounter = new PerformanceCounter("Memory", "Available MBytes");
            float ramAvailable = ramCounter.NextValue();

            _logger.LogInformation("CPU Usage: {CpuUsage}% | Available RAM: {RamAvailable} MB",
                DateTimeOffset.Now,
                cpuUsage.ToString("F2"),
                ramAvailable);


            // Espera 2 segundos antes de coletar os dados novamente
            await Task.Delay(2000, stoppingToken);

            
        }
    }

}
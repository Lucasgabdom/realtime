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
        // Criamos os dois contadores FORA do loop (instanciamos uma única vez)
        using var cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
        using var ramCounter = new PerformanceCounter("Memory", "Available MBytes");

        // Leitura inicial para o contador de CPU "aquecer"
        cpuCounter.NextValue();

        while (!stoppingToken.IsCancellationRequested)
        {
            // Apenas pegamos o valor atual (operação leve)
            float cpuUsage = cpuCounter.NextValue();
            float ramAvailable = ramCounter.NextValue();

            // No LogInformation, o primeiro texto é o "template", os outros são os dados
            _logger.LogInformation("Hora: {Time} | CPU: {Cpu}% | RAM: {Ram}MB",
            DateTimeOffset.Now,   // Vai para a chave {Time}
            cpuUsage.ToString("F2"), // Vai para a chave {Cpu}
            ramAvailable          // Vai para a chave {Ram}
            );

            await Task.Delay(2000, stoppingToken);
        }
    }

}
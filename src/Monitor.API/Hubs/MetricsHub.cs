using Microsoft.AspNetCore.SignalR;

namespace Monitor.API.Hubs;


// ":" Indica que MetricsHub herda de Hub. 
public class MetricsHub : Hub
{
        // Crie um método que o Worker var chamar.
        //Ele deve ser "async Task" porque comunicação de rede levam tempo.
        public async Task SendMetrics(double cpu, double ram)
    {
        // Aqui dizemos: "Para todos os clientes conectados, 
        // envie uma mensagem chamada 'ReceiveMetrics' com esses dados"
        // Tente escrever essa linha usando o objeto 'Clients'

        await Clients.All.SendAsync("ReceiveMetrics", cpu, ram);

    }
}
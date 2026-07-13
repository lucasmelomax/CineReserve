
using CineReserve.Application.Interfaces.Messaging;
using CineReserve.Infrastructure;
using CineReserve.Infrastructure.Messaging;
using CineReserve.Worker.Consumers;

namespace CineReserve.Worker
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);

            builder.Configuration.AddUserSecrets<Program>();

            builder.Services.AddWorkerInfrastructure(builder.Configuration);

            builder.Services.AddHostedService<PaymentApprovedConsumer>();

            var host = builder.Build();

            host.Run();
        }


    }
}
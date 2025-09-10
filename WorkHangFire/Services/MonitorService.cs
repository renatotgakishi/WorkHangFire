
using Hangfire;
using Hangfire.Console;
using Hangfire.Server;

namespace WorkHangFire.Services
{
    public class MonitorService : IHostedService
    {
        public Task StopAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await AddJobHangFire();
        }

        private async Task AddJobHangFire()
        {
            BackgroundJob.Schedule(() => printMessage("agendamento!", null), TimeSpan.FromSeconds(5));

            var jobId = BackgroundJob.Enqueue("teste", () => printMessage("fila", null));

            BackgroundJob.ContinueJobWith(jobId, () => printMessage($"rodou apos terminar jobId {jobId}", null));

            RecurringJob.AddOrUpdate("recorrente", () => printMessage("recorrente", null), MinuteInterval(5));
        }

        public void printMessage(string message, PerformContext context)
        {
            context.WriteLine(message);

        }

        public static string MinuteInterval(int minutes)
        {
            return $"*/{minutes} * * * *";
        }
    }
}
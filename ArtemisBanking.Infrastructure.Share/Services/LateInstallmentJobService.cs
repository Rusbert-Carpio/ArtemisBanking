using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ArtemisBanking.Infrastructure.Shared.Services
{
    public class LateInstallmentJobServices : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public LateInstallmentJobServices(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await ProcessLateInstallmentsAsync();

                var now = DateTime.UtcNow;
                var nextRun = now.Date.AddDays(1);
                await Task.Delay(nextRun - now, stoppingToken);
            }
        }

        private async Task ProcessLateInstallmentsAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var repo = scope.ServiceProvider
                .GetRequiredService<IRepositoryFactory>()
                .GetRepository<LoanInstallment>();

            var today = DateTime.UtcNow.Date;

            var lateInstallments = await repo.GetAllAsync(
                x => !x.IsPaid && !x.IsDeleted && x.DueDate.Date < today);

            foreach (var installment in lateInstallments.Where(i => !i.IsLate))
            {
                installment.IsLate = true;
                await repo.UpdateAsync(installment);
            }

            var paidLate = await repo.GetAllAsync(
                x => x.IsPaid && x.IsLate && !x.IsDeleted);

            foreach (var installment in paidLate)
            {
                installment.IsLate = false;
                await repo.UpdateAsync(installment);
            }
        }
    }
}
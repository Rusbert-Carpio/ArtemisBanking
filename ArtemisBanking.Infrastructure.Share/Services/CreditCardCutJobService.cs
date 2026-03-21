using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ArtemisBanking.Infrastructure.Shared.Services
{
    public class CreditCardCutJobServices : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public CreditCardCutJobServices(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await ProcessCutsAsync();

                var now = DateTime.UtcNow;
                var nextRun = now.Date.AddDays(1);
                await Task.Delay(nextRun - now, stoppingToken);
            }
        }

        private async Task ProcessCutsAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var repo = scope.ServiceProvider
                .GetRequiredService<IRepositoryFactory>()
                .GetRepository<CreditCard>();

            var today = DateTime.UtcNow;

            var cards = await repo.GetAllAsync(
                x => x.Status == CreditCardStatus.Active
                     && !x.IsDeleted
                     && x.CutDay == today.Day
                     && (!x.LastCutDate.HasValue
                         || x.LastCutDate.Value.Month != today.Month
                         || x.LastCutDate.Value.Year != today.Year));

            foreach (var card in cards)
            {
                card.BalanceAtCut = card.CurrentDebit;
                card.LastCutDate = today;
                card.PaymentDueDate = today.AddDays(45);
                card.MinimumPayment = card.BalanceAtCut > 0
                    ? Math.Max(Math.Round(card.BalanceAtCut * 0.05m, 2), 500)
                    : 0;
                card.CutProcessed = true;

                await repo.UpdateAsync(card);
            }
        }
    }
}
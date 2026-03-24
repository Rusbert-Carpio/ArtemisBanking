using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using System.Security.Cryptography;
using System.Text;

namespace InvestmentApp.Core.Application.Helpers
{
    public static class HashHelper
    {
        public static async Task<string> GenerateUniqueCardNumberAsync(IRepository<CreditCard> repo)
        {
            var random = new Random();
            string cardNumber;

            do
            {
                // 16 dígitos en grupos de 4
                cardNumber = string.Concat(
                    Enumerable.Range(0, 4)
                        .Select(_ => random.Next(1000, 9999).ToString()));

                var exists = (await repo.GetAllAsync())
                    .Any(c => c.CardNumber == cardNumber);

                if (!exists) break;
            } while (true);

            return cardNumber;
        }

        public static string GenerateCvc()
        {
            return new Random().Next(100, 999).ToString();
        }

        public static string HashCvc(string cvc)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(cvc));
            return Convert.ToHexString(bytes).ToLower();
        }

    }
}

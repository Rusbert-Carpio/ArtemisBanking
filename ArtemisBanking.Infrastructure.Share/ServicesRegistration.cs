using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ArtemisBanking.Infrastructure.Shared.Services;

namespace ArtemisBanking.Infrastructure.Shared
{
    public static class ServicesRegistration
    {
        public static void AddSharedLayerIoc(this IServiceCollection services, IConfiguration config)
        {
            #region Configurations
            services.Configure<EmailSettings>(config.GetSection("EmailSettings"));
            #endregion

            #region Services IOC
            services.AddScoped<IEmailService, EmailService>();
            #endregion

            #region Jobs
            services.AddHostedService<CreditCardCutJobServices>();
            services.AddHostedService<LateInstallmentJobServices>();
            #endregion
        }
    }
}

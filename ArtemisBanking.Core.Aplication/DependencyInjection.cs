using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.Interfaces.Services;
using ArtemisBanking.Core.Aplication.Mappings;
using ArtemisBanking.Core.Aplication.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ArtemisBanking.Core.Aplication
{
    public static class DependencyInjection
    {
        public static void AddApplicationLayerIoc(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg => { }, typeof(GeneralProfile).Assembly);
            services.AddScoped<ICustomerDashboardService, CustomerDashboardService>();
            services.AddScoped<IBeneficiaryService, BeneficiaryService>();
            services.AddScoped<ISavingsAccountService, SavingsAccountService>();
            services.AddScoped<IAccountTransactionService, AccountTransactionService>();
            #region Services IOC
            services.AddScoped<ISavingsAccountService, SavingsAccountService>();
            services.AddScoped<IAccountTransactionService, AccountTransactionService>();
            services.AddScoped<ITellerDashboardService, TellerDashboardService>();
            services.AddScoped<ILoanService, LoanService>();
            services.AddScoped<ICreditCardService, CreditCardService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IBeneficiaryService, BeneficiaryService>();
            services.AddScoped<ICustomerCreditCardPaymentService, CustomerCreditCardPaymentService>();
            services.AddScoped<ICustomerOwnTransferService, CustomerOwnTransferService>();
            services.AddScoped<ICustomerLoanPaymentService, CustomerLoanPaymentService>();
            services.AddScoped<ICustomerCashAdvanceService, CustomerCashAdvanceService>();
            services.AddScoped<ICustomerDashboardService, CustomerDashboardService>();
            services.AddScoped<IAccountTransactionCustomerService, AccountTransactionCustomerService>();
            services.AddScoped<ICustomerTransferService, CustomerTransferService>();
            services.AddScoped<ICustomerXpressService, CustomerXpressService>();
            #endregion
        }
    }
}
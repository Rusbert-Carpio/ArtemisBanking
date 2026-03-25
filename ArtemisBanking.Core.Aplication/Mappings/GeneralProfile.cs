using ArtemisBanking.Core.Aplication.Dtos;
using ArtemisBanking.Core.Aplication.Dtos.CreditCard;
using ArtemisBanking.Core.Aplication.Dtos.Loan;
using ArtemisBanking.Core.Aplication.Dtos.SavingsAccount;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CashTransaction;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CreditCard;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.Loan;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.TransferToThird;
using ArtemisBanking.Core.Aplication.Dtos.TellerDTOs;
using ArtemisBanking.Core.Aplication.ViewModels;
using ArtemisBanking.Core.Aplication.ViewModels.TellerView;
using ArtemisBanking.Core.Aplication.ViewModels.TellerView.CreditCard;
using ArtemisBanking.Core.Aplication.ViewModels.TellerView.Loan;
using ArtemisBanking.Core.Aplication.ViewModels.TellerView.TransferToThirdParty;
using ArtemisBanking.Core.Application.ViewModels;
using ArtemisBanking.Core.Domain.Entities;
using AutoMapper;
using System.Transactions;
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction;

namespace ArtemisBanking.Core.Aplication.Mappings
{
    public class GeneralProfile : Profile
    {
        public GeneralProfile()
        {
            #region AccountTransaction
            CreateMap<AccountTransaction, AccountTransactionDto>()
                .ForMember(d => d.Date, o => o.MapFrom(s => s.CreatedDate))
                .ForMember(d => d.OperationType, o => o.MapFrom(s => s.OperationType.ToString()))
                .ForMember(d => d.MovementType, o => o.MapFrom(s => s.MovementType.ToString()))
                .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));
            #endregion

            #region SavingsAccount
            CreateMap<SavingAccount, SavingsAccountDto>()
                .ForMember(d => d.AccountNumber, o => o.MapFrom(s => s.AccountId.ToString()))
                .ForMember(d => d.AccountType, o => o.MapFrom(s => s.AccountType.ToString()))
                .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
                .ForMember(d => d.CustomerId, o => o.MapFrom(s => s.CustomerId.ToString()))
                .ForMember(d => d.Transactions, o => o.MapFrom(s =>
                    (s.IncomingTransactions ?? new List<AccountTransaction>())
                    .Concat(s.OutgoingTransactions ?? new List<AccountTransaction>())
                    .OrderByDescending(t => t.CreatedDate)
                    .ToList()))
                .ForMember(d => d.CustomerFullName, o => o.Ignore())
                .ForMember(d => d.CustomerIdentification, o => o.Ignore())
                .ForMember(d => d.HasError, o => o.Ignore())
                .ForMember(d => d.Errors, o => o.Ignore());

            CreateMap<SavingsAccountViewModel, SavingAccount>()
                .ForMember(d => d.AccountId, o => o.Ignore())
                .ForMember(d => d.AdminId, o => o.Ignore())
                .ForMember(d => d.IsActive, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.Status, o => o.Ignore())
                .ForMember(d => d.IsDeleted, o => o.Ignore())
                .ForMember(d => d.CreatedById, o => o.Ignore())
                .ForMember(d => d.CreatedDate, o => o.Ignore());
            #endregion

            #region Transaction

            CreateMap<CashTransactionViewModel, CashTransactionDto>();
            CreateMap<ConfirmCashTransactionViewModel, CashTransactionDto>();

            CreateMap<CreditCardPaymentConfirmationDto, CreditCardPaymentConfirmationViewModel>();
            CreateMap<PayCreditCardDto, PayCreditCardViewModel>();

            CreateMap<PayLoanInstallmentDto, PayLoanInstallmentViewModel>();
            CreateMap<ConfirmLoanPaymentDto, ConfirmLoanPaymentViewModel>();

            CreateMap<TransferToThirdPartyDto, TransferToThirdPartyViewModel>();
            CreateMap<ConfirmTransferToThirdPartyDto, ConfirmTransferToThirdPartyViewModel>();


            #endregion

            #region Loan
            CreateMap<Loan, LoanDto>()
                .ForMember(d => d.MonthlyPayment, o => o.MapFrom(s => s.MonthlyMayment))
                .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
                .ForMember(d => d.PendingAmount, o => o.MapFrom(s => s.TotalAmountToPay - s.AmountPaid))
                .ForMember(d => d.CustomerFullName, o => o.Ignore())
                .ForMember(d => d.CustomerIdentification, o => o.Ignore())
                .ForMember(d => d.IsHighRisk, o => o.Ignore())
                .ForMember(d => d.HasError, o => o.Ignore())
                .ForMember(d => d.Errors, o => o.Ignore());

            CreateMap<LoanViewModel, Loan>()
                .ForMember(d => d.LoanNumber, o => o.Ignore())
                .ForMember(d => d.AdminId, o => o.Ignore())
                .ForMember(d => d.MonthlyMayment, o => o.Ignore())
                .ForMember(d => d.TotalAmountToPay, o => o.Ignore())
                .ForMember(d => d.Status, o => o.Ignore())
                .ForMember(d => d.IsDeleted, o => o.Ignore())
                .ForMember(d => d.CreatedById, o => o.Ignore())
                .ForMember(d => d.CreatedDate, o => o.Ignore());

            CreateMap<PayLoanInstallmentDto, PayLoanInstallmentViewModel>()
                .ReverseMap()
                .ForMember(d => d.TellerId, o => o.Ignore()); 

            CreateMap<PayLoanInstallmentDto, ConfirmLoanPaymentViewModel>()
                .ReverseMap()
                .ForMember(d => d.TellerId, o => o.Ignore()); 



            #endregion

            #region AmortizationSchedule
            CreateMap<LoanInstallment, LoanInstallmentDto>()
                .ForMember(d => d.InstallmentNumber, o => o.Ignore());
            #endregion

            #region CreditCard
            CreateMap<CreditCard, CreditCardDto>()
                .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
                .ForMember(d => d.ExpirationDate, o => o.MapFrom(s => s.ExpirationDate.ToString("MM/yy")))
                .ForMember(d => d.CustomerFullName, o => o.Ignore())
                .ForMember(d => d.CustomerIdentification, o => o.Ignore())
                .ForMember(d => d.CardTransactions, o => o.MapFrom(s => s.CardTransactions))
                .ForMember(d => d.CvcPlain, o => o.Ignore())
                .ForMember(d => d.HasError, o => o.Ignore())
                .ForMember(d => d.Errors, o => o.Ignore());

            CreateMap<CreditCardViewModel, CreditCard>()
                .ForMember(d => d.CardNumber, o => o.Ignore())
                .ForMember(d => d.AdminId, o => o.Ignore())
                .ForMember(d => d.CurrentDebit, o => o.Ignore())
                .ForMember(d => d.ExpirationDate, o => o.Ignore())
                .ForMember(d => d.CVC, o => o.Ignore())
                .ForMember(d => d.Status, o => o.Ignore())
                .ForMember(d => d.IsDeleted, o => o.Ignore())
                .ForMember(d => d.CreatedById, o => o.Ignore())
                .ForMember(d => d.CreatedDate, o => o.Ignore());

            CreateMap<PayCreditCardDto, PayCreditCardViewModel>()
                .ReverseMap()
                .ForMember(d => d.TellerId, o => o.Ignore());

            #endregion

            #region Beneficiary
            #endregion

            #region Commerce
            #endregion

            #region Dashboard

            CreateMap<TellerDashboardDto, TellerDashboardViewModel>().ReverseMap();

            #endregion

            #region ThirdPartyTransfer

            CreateMap<TransferToThirdPartyDto, TransferToThirdPartyViewModel>()
                .ReverseMap()
                .ForMember(d => d.TellerId, o => o.Ignore());

            CreateMap<TransferToThirdPartyDto, ConfirmTransferToThirdPartyViewModel>()
                .ForMember(d => d.DestinationAccountHolder, o => o.Ignore())
                .ReverseMap()
                .ForMember(d => d.TellerId, o => o.Ignore());

            #endregion
        }
    }
}
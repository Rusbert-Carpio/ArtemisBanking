using ArtemisBanking.Core.Aplication.Dtos;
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
using AutoMapper;
using System.Transactions;

namespace ArtemisBanking.Core.Aplication.Mappings
{
    public class GeneralProfile : Profile
    {
        public GeneralProfile()
        {

            #region SavingsAccount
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
            #endregion

            #region AmortizationSchedule
            #endregion

            #region CreditCard
            #endregion

            #region CardConsumption
            #endregion

            #region Beneficiary
            #endregion

            #region Commerce
            #endregion

            #region Dashboard

            CreateMap<TellerDashboardDto, TellerDashboardViewModel>().ReverseMap();

            #endregion

        }
    }
}
using ArtemisBanking.Core.Aplication.Dtos.Loan;
using ArtemisBanking.Core.Aplication.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArtemisBanking.Core.Aplication.Interfaces
{
    public interface ILoanService
    {
        Task<LoanDto> GetByIdAsync(int id);
        Task<List<LoanDto>> GetAllAsync();
        Task<List<LoanDto>> GetByCustomerIdAsync(string customerId);
        Task<List<LoanInstallmentDto>> GetInstallmentsAsync(int loanId);
        Task<HighRiskCheckDto> CheckHighRiskAsync(string customerId, decimal newLoanAmount, decimal interestRate, int termMonths);
        Task<LoanDto> CreateAsync(LoanViewModel vm);
        Task UpdateInterestRateAsync(int loanId, decimal newRate);
        Task PayInstallmentAsync(int loanId, decimal paymentAmount);
    }
}

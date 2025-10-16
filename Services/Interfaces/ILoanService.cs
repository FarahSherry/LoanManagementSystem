using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LoanManagementSystem.Models;
using LoanManagementSystem.Enums;


namespace LoanManagementSystem.Services.Interfaces
{
    public interface ILoanService
    {
        void AddLoan(int customerId, decimal loanAmount, decimal interestRate,
                    int loanTermMonths, DateTime startDate, LoanTypes loanType);
        Loan GetLoanById(int loanId);
        List<Loan> GetAllLoans();
        List<Loan> GetLoansByCustomerId(int customerId);

        // Loan Status Operations
        List<Loan> GetActiveLoans();
        List<Loan> GetOverdueLoans();
        void UpdateLoanStatus(int loanId, LoanStatus newStatus);
        void CheckAndMarkPaidOff(int loanId);

        // Display Operations
        void DisplayAllLoans();
        void DisplayLoanDetails(int loanId);
        void DisplayActiveLoans();
        void DisplayOverdueLoans();
        void DisplayLoanStatistics();

        // Calculations
        decimal CalculateMonthlyPayment(Loan loan);
    }
}

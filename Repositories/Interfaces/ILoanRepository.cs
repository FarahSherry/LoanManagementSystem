using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoanManagementSystem.Models;
using LoanManagementSystem.Enums;

namespace LoanManagementSystem.Repositories.Interfaces
{
    public interface ILoanRepository : IRepository<Loan>
    {
        List<Loan> GetLoansByCustomerId(int customerId);

        List<Loan> GetActiveLoansByCustomerId(int customerId);
        List<Loan> GetLoansByStatus(LoanStatus status);
        List<Loan> GetOverdueLoans();

        List<Loan> GetLoansWithPayments(int days);
        List<Loan> GetLoansWithCustomerAndPayments(int days);
    }
}

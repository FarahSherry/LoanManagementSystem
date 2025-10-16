using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoanManagementSystem.Models;

namespace LoanManagementSystem.Repositories.Interfaces
{
    public interface IPaymentRepository : IRepository<Payment>
    {
        List<Payment> GetPaymentsByLoan(int loanId);
        List<Payment>  GetPaymentsWithloan(DateTime startDate, DateTime endDate);
        decimal GetTotalPaymentsByLoan(int loanId);


        List<Payment> GetRecentPayments(int numberOfDays);
    }
}

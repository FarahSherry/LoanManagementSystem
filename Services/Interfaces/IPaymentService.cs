using LoanManagementSystem.Enums;
using LoanManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.Interfaces
{
    public interface IPaymentService
    {
        // Basic CRUD Operations
        void RecordPayment(int loanId, decimal paymentAmount, PaymentType paymentType, string notes = null);
        Payment GetPaymentById(int paymentId);
        List<Payment> GetAllPayments();
        List<Payment> GetPaymentHistory(int loanId);
        void DeletePayment(int paymentId);

        // Display Operations
        void DisplayPaymentHistory(int loanId);
        void DisplayAllPayments();
        void DisplayPaymentDetails(int paymentId);
        void DisplayRecentPayments(int numberOfDays = 30);
        void DisplayPaymentStatistics();
    }
}

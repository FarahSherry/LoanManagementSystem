using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LoanManagementSystem.Data;
using LoanManagementSystem.Enums;
using LoanManagementSystem.Models;
using LoanManagementSystem.Repositories.Interfaces;



namespace LoanManagementSystem.Repositories.Implementations
{
    public class PaymentRepository : Repository<Payment> , IPaymentRepository
    {
        public PaymentRepository(LoanDbContext context) : base(context) { }

        public List<Payment> GetPaymentsByLoan(int loanId)
        {
            return _dbSet.Include(p => p.Loan)
                   .Where(p =>p.LoanId == loanId)
                   .OrderByDescending(p => p.PaymentDate)
                   .ToList();
        }

        public List<Payment> GetPaymentsWithloan(DateTime startDate, DateTime endDate)
        {
            return _dbSet.Include(p => p.Loan)
                .ThenInclude(l => l.Customer)
                .Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate)  
                .OrderByDescending(p => p.PaymentDate)  
                .ToList(); 


        }

        public decimal GetTotalPaymentsByLoan(int loanId)
        {
            return _dbSet.Where(p => p.LoanId == loanId)
                .Sum(p => p.PaymentAmount);
                
        }

        public List<Payment> GetRecentPayments(int numberOfDays)
        {
            var cutoffDate = DateTime.Now.AddDays(-numberOfDays);
            return _dbSet.Include(p => p.Loan)
            .ThenInclude(l => l.Customer)
            .Where(p => p.PaymentDate >= cutoffDate)
            .OrderByDescending(p => p.PaymentDate)
            .ToList();
        }

        // Override GetAll to include related data by default
        public override IEnumerable<Payment> GetAll()
        {
           
            return _dbSet.Include(p => p.Loan)
                         .ThenInclude(l => l.Customer)
                         .OrderByDescending(p => p.PaymentDate)
                         .ToList();
        }

        // Override GetById to include related data by default
        public override Payment GetById(int id)
        {
            return _dbSet.Include(p => p.Loan)
                         .ThenInclude(l => l.Customer)
                         .FirstOrDefault(p => p.PaymentId == id);
        }







    } 
}

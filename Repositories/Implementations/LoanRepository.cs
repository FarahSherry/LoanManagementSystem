using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LoanManagementSystem.Data;
using LoanManagementSystem.Models;
using LoanManagementSystem.Enums;
using LoanManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Repositories.Implementations
{
    public class LoanRepository : Repository<Loan>, ILoanRepository
    {
        public LoanRepository(LoanDbContext context) : base(context)
        {
        }
        public List<Loan> GetLoansByCustomerId(int customerId)
        {
            return _dbSet.Include(l => l.Payments)
                         .Where(l => l.CustomerId == customerId)
                         .ToList();
        }

        public List<Loan> GetActiveLoansByCustomerId(int customerId)
        {
            return _dbSet.Include(l => l.Payments)
                         .Where(l => l.CustomerId == customerId && l.Status == LoanStatus.Active)
                         .ToList();
        }
        public List<Loan> GetLoansByStatus(LoanStatus status)
        {
            return _dbSet.Include(l => l.Payments)
                .Include(l => l.Customer)
                         .Where(l => l.Status == status)
                         .ToList();
        }
        public List<Loan> GetOverdueLoans()
        {
            var today = DateTime.Now;
            return _dbSet.Include(l => l.Payments)
                .Include(l => l.Customer)
                         .Where(l => l.Status == LoanStatus.Active && l.StartDate.AddMonths(l.LoanTermMonths) < today)
                         .ToList();
        }
       
        public List<Loan> GetLoansWithPayments(int days)
        {
            var cutoffDate = DateTime.Now.AddDays(-days);
            return _dbSet
                .Include(l => l.Customer)
                .Include(l => l.Payments.Where(p => p.PaymentDate >= cutoffDate))
                .ToList();
        }
       
        public List<Loan> GetLoansWithCustomerAndPayments(int days)
        {

            var cutoffDate = DateTime.Now.AddDays(-days);
            return _dbSet
                .Include(l => l.Customer)
                .Include(l => l.Payments.Where(p => p.PaymentDate >= cutoffDate))
                .ToList();

        }


        // Override GetAll to include related data by default
        public override IEnumerable<Loan> GetAll()
        {
            _context.ChangeTracker.Clear();
            return _dbSet.Include(l => l.Payments)
                         .Include(l => l.Customer)
                         .ToList();
        }

        //override GetById to include related data by default
        public override Loan GetById(int id)
        {
            return _dbSet.Include(l => l.Payments)
                         .Include(l => l.Customer)
                         .FirstOrDefault(l => l.LoanId == id);
        }


    }

}

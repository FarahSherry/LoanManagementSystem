using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using LoanManagementSystem.Data;
using LoanManagementSystem.Models;
using LoanManagementSystem.Enums;
using Microsoft.EntityFrameworkCore;

using LoanManagementSystem.Repositories.Interfaces;
using LoanManagementSystem.Services.Interfaces;

namespace LoanManagementSystem.Services.Implementations
{
    public class LoanService : ILoanService
    {

        //  Dependency Injection - Repositories injected through constructor
        private readonly ILoanRepository _loanRepository;
        private readonly ICustomerRepository _customerRepository;

        public LoanService(ILoanRepository loanRepository, ICustomerRepository customerRepository)
        {
            _loanRepository = loanRepository;
            _customerRepository = customerRepository;
        }


        //method 1: add a new loan for a customer
        public void AddLoan(int customerId, decimal loanAmount, decimal interestRate, int loanTermMonths, DateTime startDate, LoanTypes loanType)
        {
            var customer = _customerRepository.GetById(customerId);
            
                if (customer == null)
                {
                    Console.WriteLine("Customer not found. Please provide a valid customer ID.");
                    return;
                }




                var loan = new Loan
                {
                    CustomerId = customerId,
                    LoanAmount = loanAmount,
                    InterestRate = interestRate,
                    LoanTermMonths = loanTermMonths,
                    StartDate = startDate,
                    LoanType = loanType,
                    Status = LoanStatus.Active
                };
                //add loan to Repository
                _loanRepository.Add(loan);


                Console.WriteLine($"✅ Loan created successfully!");
                Console.WriteLine($"   Loan ID: {loan.LoanId}");
                Console.WriteLine($"   Loan Amount: ${loan.LoanAmount:N2}");
                Console.WriteLine($"   Interest Rate: {loan.InterestRate}%");
                Console.WriteLine($"   Total Amount Due: ${loan.TotalAmountDue:N2}");
                Console.WriteLine($"   Monthly Payment: ${CalculateMonthlyPayment(loan):N2}");
                Console.WriteLine($"   Due Date: {loan.DueDate:MMM dd, yyyy}");
            
        }
        //method 2: get all loans
        public List<Loan> GetAllLoans()
        {
            return _loanRepository.GetAll().ToList();
        }


        //method 3: get loan by id
        public Loan? GetLoanById(int loanId)
        {
            return _loanRepository.GetById(loanId);
        }

        //method 4: get loans by customer id
        public List<Loan> GetLoansByCustomerId(int customerId)
        {
            return _loanRepository.GetLoansByCustomerId(customerId);
        }


        //method 5 : Get active loans
        public List<Loan> GetActiveLoans()
        {
            return _loanRepository.GetLoansByStatus(LoanStatus.Active);
        }

        //method 6: get overdue loans
        public List<Loan> GetOverdueLoans()
        {
            return _loanRepository.GetOverdueLoans();
        }

        //method 7 :Display all loans
        public void DisplayAllLoans()
        {
            var loans = GetAllLoans();
            if (loans.Count == 0)
            {
                Console.WriteLine("No loans found.");
                return;
            }
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                           LOAN LIST                            ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");


            foreach (var loan in loans)
            {
                Console.WriteLine($"Loan ID: {loan.LoanId}");
                Console.WriteLine($"Customer: {loan.Customer.FullName} (ID: {loan.CustomerId})");
                Console.WriteLine($"Type: {loan.LoanType}");
                Console.WriteLine($"Loan Amount: ${loan.LoanAmount:N2}");
                Console.WriteLine($"Interest Rate: {loan.InterestRate}%");
                Console.WriteLine($"Total Amount Due: ${loan.TotalAmountDue:N2}");
                Console.WriteLine($"Total Paid: ${loan.TotalPaid:N2}");
                Console.WriteLine($"Remaining Balance: ${loan.RemainingBalance:N2}");
                Console.WriteLine($"Status: {loan.Status}");
                Console.WriteLine($"Start Date: {loan.StartDate:MMM dd, yyyy}");
                Console.WriteLine($"Due Date: {loan.DueDate:MMM dd, yyyy}");

                if (loan.IsOverdue)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("⚠️  OVERDUE!");
                    Console.ResetColor();
                }

                Console.WriteLine("─────────────────────────────────────────────────────────────────────────────────");
            }

        }

        //method 8: display loan details
        public void DisplayLoanDetails(int loanId)
        {
            var loan = GetLoanById(loanId);

            if (loan == null)
            {
                Console.WriteLine($"❌ Loan with ID {loanId} not found.");
                return;

            }

            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                               LOAN DETAILS                                     ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════╝\n");

            Console.WriteLine($"Loan ID: {loan.LoanId}");
            Console.WriteLine($"Customer: {loan.Customer.FullName} (ID: {loan.CustomerId})");
            Console.WriteLine($"Type: {loan.LoanType}");
            Console.WriteLine($"Status: {loan.Status}");
            Console.WriteLine($"\n--- Financial Details ---");
            Console.WriteLine($"Loan Amount: ${loan.LoanAmount:N2}");
            Console.WriteLine($"Interest Rate: {loan.InterestRate}%");
            Console.WriteLine($"Term: {loan.LoanTermMonths} months");
            Console.WriteLine($"Total Interest: ${loan.TotalInterest:N2}");
            Console.WriteLine($"Total Amount Due: ${loan.TotalAmountDue:N2}");
            Console.WriteLine($"Suggested Monthly Payment: ${CalculateMonthlyPayment(loan):N2}");
            Console.WriteLine($"\n--- Payment Status ---");
            Console.WriteLine($"Total Paid: ${loan.TotalPaid:N2}");
            Console.WriteLine($"Remaining Balance: ${loan.RemainingBalance:N2}");
            Console.WriteLine($"Number of Payments: {loan.Payments.Count}");
            Console.WriteLine($"\n--- Dates ---");
            Console.WriteLine($"Start Date: {loan.StartDate:MMM dd, yyyy}");
            Console.WriteLine($"Due Date: {loan.DueDate:MMM dd, yyyy}");

            if (loan.IsOverdue)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                var daysOverdue = (DateTime.Now - loan.DueDate).Days;
                Console.WriteLine($" OVERDUE by {daysOverdue} days!");
                Console.ResetColor();
            }

            // Display payment history
            if (loan.Payments.Count > 0)
            {
                Console.WriteLine("\n--- Payment History ---");
                foreach (var payment in loan.Payments.OrderByDescending(p => p.PaymentDate))
                {
                    Console.WriteLine($"  {payment.PaymentDate:MMM dd, yyyy}: ${payment.PaymentAmount:N2} ({payment.PaymentType})");
                }
            }


        }

        //method 9 : calculate monthly payment 
        public decimal CalculateMonthlyPayment(Loan loan)
        {
            if (loan.LoanTermMonths == 0)
            {
                return 0;
            }

            //simple clalculation : total amount due / Terms months
            // for more accurate amortization use the formula 
            decimal monthlyInterestRate = (loan.InterestRate / 100) / 12;
            if (monthlyInterestRate == 0)
            {
                // No interest case
                return loan.LoanAmount / loan.LoanTermMonths;
            }

            // Amortization formula: P * [r(1+r)^n] / [(1+r)^n - 1]
            double principal = (double)loan.LoanAmount;
            double rate = (double)monthlyInterestRate;
            int periods = loan.LoanTermMonths;

            double payment = principal * (rate * Math.Pow(1 + rate, periods)) /
                            (Math.Pow(1 + rate, periods) - 1);

            return Math.Round((decimal)payment, 2);

        }

        //method 10 : update loan status
        public void UpdateLoanStatus(int loanId, LoanStatus newStatus)
        {
            
                var loan = _loanRepository.GetById(loanId);

                if (loan == null)
                {
                    Console.WriteLine($" Loan with ID {loanId} not found.");
                    return;
                }

                var oldStatus = loan.Status;
                loan.Status = newStatus;
                _loanRepository.Update(loan);

                Console.WriteLine($" Loan #{loanId} status updated from {oldStatus} to {newStatus}");

            
        }

        //method 11 check and mark loans as paid off
        public void CheckAndMarkPaidOff(int loanId)
        {
           

                var loan = _loanRepository.GetById(loanId);


                if (loan == null)
                {
                    Console.WriteLine($" Loan with ID {loanId} not found.");
                    return;
                }

                //check if remaining balance is 0 or negative
                if (loan.RemainingBalance <= 0)
                {
                    loan.Status = LoanStatus.PaidOff;
                    _loanRepository.Update(loan);
                    Console.WriteLine($" Loan #{loanId} is now marked as PAID OFF!");
                }
                else
                {
                    Console.WriteLine($"Remaining balance: ${loan.RemainingBalance:N2}");
                }

            




        }

        //method 12 : Get loan Statistics
        public void DisplayLoanStatistics()
        {
            
                var allLoans = GetAllLoans();

                if (allLoans.Count == 0)
                {
                    Console.WriteLine("No loans to analyze");
                }

                var totalLoans = allLoans.Count;
                var activeLoans = allLoans.Count(l => l.Status == LoanStatus.Active);
                var paidOffLoans = allLoans.Count(l => l.Status == LoanStatus.PaidOff);
                var overdueLoans = allLoans.Count(l => l.Status == LoanStatus.Overdue);

                var totalLoanAmount = allLoans.Sum(l => l.LoanAmount);
                var totalAmountDue = allLoans.Sum(l => l.TotalAmountDue);
                var totalPaid = allLoans.Sum(l => l.TotalPaid);
                var totalOutstanding = allLoans.Where(l => l.Status == LoanStatus.Active)
                                               .Sum(l => l.RemainingBalance);


                Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                      LOAN STATISTICS                           ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

                Console.WriteLine($"Total Loans: {totalLoans}");
                Console.WriteLine($"  • Active: {activeLoans}");
                Console.WriteLine($"  • Paid Off: {paidOffLoans}");
                Console.WriteLine($"  • Overdue: {overdueLoans}");

                Console.WriteLine($"\nFinancial Summary:");
                Console.WriteLine($"  • Total Loan Amount: ${totalLoanAmount:N2}");
                Console.WriteLine($"  • Total Amount Due (with interest): ${totalAmountDue:N2}");
                Console.WriteLine($"  • Total Paid: ${totalPaid:N2}");
                Console.WriteLine($"  • Total Outstanding: ${totalOutstanding:N2}");

                // Loan type breakdown
                Console.WriteLine($"\nLoans by Type:");
                foreach (LoanTypes type in Enum.GetValues(typeof(LoanTypes)))
                {
                    var count = allLoans.Count(l => l.LoanType == type);
                    if (count > 0)
                    {
                        Console.WriteLine($"  • {type}: {count}");
                    }
                }

            
        }

        //method 13 display active loans summary 
        public void DisplayActiveLoans()
        {
            var activeLoans = GetActiveLoans();

            if (activeLoans.Count == 0)
            {
                Console.WriteLine("no active loans");
                return;
            }
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                              ACTIVE LOANS                                      ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════╝\n");

            foreach (var loan in activeLoans)
            {
                Console.WriteLine($"#{loan.LoanId} | {loan.Customer.FullName} | {loan.LoanType}");
                Console.WriteLine($"   Balance: ${loan.RemainingBalance:N2} of ${loan.TotalAmountDue:N2}");
                Console.WriteLine($"   Due: {loan.DueDate:MMM dd, yyyy}");

                if (loan.IsOverdue)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"    OVERDUE");
                    Console.ResetColor();
                }
                Console.WriteLine("─────────────────────────────────────────────────────────────────────────────────");
            }

        }

        //method 14  display overdue loans
        public void DisplayOverdueLoans()
        {
            var overdueLoans = GetOverdueLoans();

            if (overdueLoans.Count == 0)
            {
                Console.WriteLine("no overdue loans");
                return;

            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                              ⚠️  OVERDUE LOANS                                  ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════╝");
            Console.ResetColor();

            foreach (var loan in overdueLoans)
            {
                var daysOverdue = (DateTime.Now - loan.DueDate).Days;
                Console.WriteLine($"\n#{loan.LoanId} | {loan.Customer.FullName}");
                Console.WriteLine($"   Type: {loan.LoanType}");
                Console.WriteLine($"   Balance: ${loan.RemainingBalance:N2}");
                Console.WriteLine($"   Due Date: {loan.DueDate:MMM dd, yyyy}");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"   Days Overdue: {daysOverdue}");
                Console.ResetColor();
                Console.WriteLine("─────────────────────────────────────────────────────────────────────────────────");
            }

        }

    }
}

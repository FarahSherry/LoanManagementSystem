using LoanManagementSystem.Data;
using LoanManagementSystem.Enums;
using LoanManagementSystem.Models;
using LoanManagementSystem.Repositories.Implementations;
using LoanManagementSystem.Repositories.Interfaces;
using LoanManagementSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.Implemenations
{
    public class PaymentService : IPaymentService
    {

        // Dependency Injection - Repositories injected through constructor
        private readonly IPaymentRepository _paymentRepository;
        private readonly ILoanRepository _loanRepository;

        public PaymentService(IPaymentRepository paymentRepository, ILoanRepository loanRepository)
        {
            _paymentRepository = paymentRepository;
            _loanRepository = loanRepository;
        }



        //method 1: record a new payment
        public void RecordPayment(int loanId, decimal paymentAmount, PaymentType paymentType, string? notes = null)
        {
            
                //check if the loan exists
                var loan = _loanRepository.GetById(loanId);

                if (loan == null)
                {
                    Console.WriteLine("Loan not found.");
                    return;
                }

                //check if loan is active
                if (loan.Status != LoanStatus.Active)
                {
                    Console.WriteLine("Cannot record payment for a loan that is not active.");
                    return;
                }

                //check if te payment amount is valid
                if (paymentAmount <= 0)
                {
                    Console.WriteLine("Payment amount must be greater than zero.");
                    return;
                }

                //check if the payment exceeds remaining balance
                if (paymentAmount > (loan.TotalAmountDue - loan.TotalPaid))
                {
                    Console.WriteLine("Payment amount exceeds remaining balance.");
                    return;
                }

                //create new payment
                var payment = new Payment
                {
                    LoanId = loanId,
                    PaymentAmount = paymentAmount,
                    PaymentDate = DateTime.Now,
                    PaymentType = paymentType,
                    Notes = notes
                };
            //add payment using reposiroty
            _paymentRepository.Add(payment);
            Console.WriteLine($"Payment of {paymentAmount:C} recorded for Loan ID: {loanId}");

            //check if the loan should be marked a spaid off
            loan = _loanRepository.GetById(loanId);

            Console.WriteLine($"\nPayment recorded successfully!");
                Console.WriteLine($"   Payment ID: {payment.PaymentId}");
                Console.WriteLine($"   Amount: ${payment.PaymentAmount:N2}");
                Console.WriteLine($"   Date: {payment.PaymentDate:MMM dd, yyyy}");
                Console.WriteLine($"   Remaining Balance: ${loan.RemainingBalance:N2}");

           

                // Step 8: Auto-update loan status if fully paid
                if (loan.RemainingBalance <= 0)
                {
                    loan.Status = LoanStatus.PaidOff;
                    _loanRepository.Update(loan);
                    Console.WriteLine($"\n🎉 Congratulations! Loan #{loanId} is now PAID OFF!");
                }

            
        }

        //method 2 : get payment history for a loan
        public List<Payment> GetPaymentHistory(int loanId)
        {
           return _paymentRepository.GetPaymentsByLoan(loanId);
        }

        //method 3: get payment by id 
        public Payment? GetPaymentById(int paymentId)
        {
            return _paymentRepository.GetById(paymentId);
        }

        //method4 get all payment
        public List<Payment> GetAllPayments()
        {
            return _paymentRepository.GetAll().ToList();
        }

        //method 5 display payment history for a loan
        public void DisplayPaymentHistory(int loanId)
        {

            var loan = _loanRepository.GetById(loanId);
                if (loan == null)
                {
                    Console.WriteLine("Loan not found.");
                    return;
                }

                if (loan.Payments.Count == 0)
                {
                    Console.WriteLine("No payments found for this loan.");
                    return;
                }

                Console.WriteLine("\n╔════════════════════════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                            PAYMENT HISTORY                                     ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════╝\n");

                Console.WriteLine($"Loan ID: {loan.LoanId}");
                Console.WriteLine($"Customer: {loan.Customer.FullName}");
                Console.WriteLine($"Loan Amount: ${loan.LoanAmount:N2}");
                Console.WriteLine($"Total Amount Due: ${loan.TotalAmountDue:N2}");
                Console.WriteLine($"Total Paid: ${loan.TotalPaid:N2}");
                Console.WriteLine($"Remaining Balance: ${loan.RemainingBalance:N2}");
                Console.WriteLine($"\n--- Payment Records ({loan.Payments.Count} payments) ---\n");

                var orderedPayments = loan.Payments.OrderByDescending(p => p.PaymentDate);

                foreach (var payment in orderedPayments)
                {
                    Console.WriteLine($"Payment #{payment.PaymentId}");
                    Console.WriteLine($"  Date: {payment.PaymentDate:MMM dd, yyyy hh:mm tt}");
                    Console.WriteLine($"  Amount: ${payment.PaymentAmount:N2}");
                    Console.WriteLine($"  Type: {payment.PaymentType}");

                    if (!string.IsNullOrWhiteSpace(payment.Notes))
                    {
                        Console.WriteLine($"  Notes: {payment.Notes}");
                    }

                    Console.WriteLine("─────────────────────────────────────────────────────────────────────────────────");
                }



            
        }

        //method 6 : display all payments
        public void DisplayAllPayments()
        {
            var payments = GetAllPayments();
            if (payments.Count == 0)
            {
                Console.WriteLine("No payments found.");
                return;
            }
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                        ALL PAYMENTS                            ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");
            foreach (var payment in payments)
            {
                Console.WriteLine($"Payment ID: {payment.PaymentId}");
                Console.WriteLine($"Loan ID: {payment.LoanId} (Customer: {payment.Loan.Customer.FullName})");
                Console.WriteLine($"Amount: ${payment.PaymentAmount:N2}");
                Console.WriteLine($"Date: {payment.PaymentDate:MMM dd, yyyy hh:mm tt}");
                Console.WriteLine($"Type: {payment.PaymentType}");
                if (!string.IsNullOrWhiteSpace(payment.Notes))
                {
                    Console.WriteLine($"Notes: {payment.Notes}");
                }
                Console.WriteLine("─────────────────────────────────────────────────────────────────");
            }


        }

        //method 7 display payment details by id
        public void DisplayPaymentDetails(int paymentId)
        {
            var payment = GetPaymentById(paymentId);
            if (payment == null)
            {
                Console.WriteLine("Payment not found.");
                return;
            }
            //load related loan and customer
            using (var context = new LoanDbContext())
            {
                context.Entry(payment).Reference(p => p.Loan).Load();
                context.Entry(payment.Loan).Reference(l => l.Customer).Load();
            }
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                      PAYMENT DETAILS                           ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");
            Console.WriteLine($"Payment ID: {payment.PaymentId}");
            Console.WriteLine($"Loan ID: {payment.LoanId}");
            Console.WriteLine($"Customer: {payment.Loan.Customer.FullName}");
            Console.WriteLine($"Amount: ${payment.PaymentAmount:N2}");
            Console.WriteLine($"Date: {payment.PaymentDate:MMM dd, yyyy hh:mm tt}");
            Console.WriteLine($"Type: {payment.PaymentType}");
            if (!string.IsNullOrWhiteSpace(payment.Notes))
            {
                Console.WriteLine($"Notes: {payment.Notes}");
            }
            Console.WriteLine("─────────────────────────────────────────────────────────────────");
        }


        //method 8 : delete a payment(void/ cancel)
        public void DeletePayment(int paymentId)
        {

            var payment = _paymentRepository.GetById(paymentId);
                        
                if (payment == null)
                {
                    Console.WriteLine("Payment not found.");
                    return;
                }


                Console.WriteLine($"⚠️  Warning: You are about to delete this payment:");
                Console.WriteLine($"   Payment ID: {payment.PaymentId}");
                Console.WriteLine($"   Amount: ${payment.PaymentAmount:N2}");
                Console.WriteLine($"   Date: {payment.PaymentDate:MMM dd, yyyy}");
                Console.Write("\nAre you sure? (yes/no): ");

                var confirmation = Console.ReadLine()?.ToLower();

                if (confirmation != "yes")
                {
                    Console.WriteLine("❌ Deletion cancelled.");
                    return;
                }

            // Check if deleting this payment will affect loan status
          
            var loanWasPaidOff = payment.Loan.Status == LoanStatus.PaidOff;


            _paymentRepository.Delete(payment);


            // Update loan status if needed
            if (loanWasPaidOff)
                {
                    var loan = _loanRepository.GetById(paymentId);
                    if (loan != null && loan.RemainingBalance > 0)
                    {
                        loan.Status = LoanStatus.Active;
                        _loanRepository.Update(loan);
                        Console.WriteLine($"ℹ️  Loan #{loan.LoanId} status changed back to Active.");
                    }
                }

                Console.WriteLine($"✅ Payment #{paymentId} deleted successfully.");
            
        }

        //METHOD 9get payment statisitcs
        public void DisplayPaymentStatistics()
        {
                
                var allPayments = GetAllPayments();

                if (allPayments.Count == 0)
                {
                    Console.WriteLine(" No payments to analyze.");
                    return;
                }

                var totalPayments = allPayments.Count;
                var totalAmount = allPayments.Sum(p => p.PaymentAmount);
                var averagePayment = allPayments.Average(p => p.PaymentAmount);
                var largestPayment = allPayments.Max(p => p.PaymentAmount);
                var smallestPayment = allPayments.Min(p => p.PaymentAmount);

                Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                    PAYMENT STATISTICS                          ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

                Console.WriteLine($"Total Payments: {totalPayments}");
                Console.WriteLine($"Total Amount Collected: ${totalAmount:N2}");
                Console.WriteLine($"Average Payment: ${averagePayment:N2}");
                Console.WriteLine($"Largest Payment: ${largestPayment:N2}");
                Console.WriteLine($"Smallest Payment: ${smallestPayment:N2}");

                // Payment type breakdown
                Console.WriteLine($"\nPayments by Type:");
                foreach (PaymentType type in Enum.GetValues(typeof(PaymentType)))
                {
                    var count = allPayments.Count(p => p.PaymentType == type);
                    var amount = allPayments.Where(p => p.PaymentType == type).Sum(p => p.PaymentAmount);

                    if (count > 0)
                    {
                        Console.WriteLine($"  • {type}: {count} payment(s), ${amount:N2}");
                    }
                }

                // Recent payments (last 7 days)
                var recentPayments = allPayments.Where(p => p.PaymentDate >= DateTime.Now.AddDays(-7)).ToList();
                if (recentPayments.Count > 0)
                {
                    Console.WriteLine($"\nRecent Payments (Last 7 days):");
                    Console.WriteLine($"  Count: {recentPayments.Count}");
                    Console.WriteLine($"  Total: ${recentPayments.Sum(p => p.PaymentAmount):N2}");
                }

            

        }

        //method 10 Get recent payments
        public void DisplayRecentPayments(int numberOfDays = 30)
        {
           

                var cutoffDate = DateTime.Now.AddDays(-numberOfDays);

                var recentPayments = _paymentRepository.GetRecentPayments(numberOfDays);

                if (recentPayments.Count == 0)
                {
                    Console.WriteLine($"📭 No payments found in the last {numberOfDays} days.");
                    return;
                }

                Console.WriteLine($"\n╔════════════════════════════════════════════════════════════════════════════════╗");
                Console.WriteLine($"║                   RECENT PAYMENTS (Last {numberOfDays} days)                              ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════╝\n");

                Console.WriteLine($"Total Payments: {recentPayments.Count}");
                Console.WriteLine($"Total Amount: ${recentPayments.Sum(p => p.PaymentAmount):N2}\n");

                foreach (var payment in recentPayments)
                {
                    Console.WriteLine($"#{payment.PaymentId} | {payment.PaymentDate:MMM dd, yyyy} | ${payment.PaymentAmount:N2}");
                    Console.WriteLine($"   Customer: {payment.Loan.Customer.FullName} | Loan: #{payment.LoanId}");
                    Console.WriteLine("─────────────────────────────────────────────────────────────────────────────────");
                }
            

        }

    }
}

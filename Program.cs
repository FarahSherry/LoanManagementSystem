// See https://aka.ms/new-console-template for more information
using LoanManagementSystem.Enums;
using LoanManagementSystem.Repositories.Implementations;
using LoanManagementSystem.Repositories.Interfaces;
using LoanManagementSystem.Services;
using LoanManagementSystem.Data;
using LoanManagementSystem.Services.Implemenations;
using LoanManagementSystem.Services.Implementations;
using LoanManagementSystem.Services.Interfaces;
using System;
using System.Runtime.InteropServices.Marshalling;

namespace LoanManagementSystem
{
    class Program
    {

        // Create service instances
        static ICustomerService customerService;
        static ILoanService loanService;
        static IPaymentService paymentService;


        static void Main(string[] args)
        {
            using (var context = new LoanDbContext())
            {
                // Ensure database is created
                context.Database.EnsureCreated();

                // Create repositories (Data Access Layer)
                ICustomerRepository customerRepository = new CustomerRepository(context);
                ILoanRepository loanRepository = new LoanRepository(context);
                IPaymentRepository paymentRepository = new PaymentRepository(context);

                // Create services with dependency injection (Business Logic Layer)
                customerService = new CustomerService(customerRepository);
                loanService = new LoanService(loanRepository, customerRepository);
                paymentService = new PaymentService(paymentRepository, loanRepository);





                Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║          LOAN MANAGEMENT SYSTEM - WELCOME                      ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
                Console.WriteLine();

                bool exit = false;

                while (!exit)
                {
                    DisplayMainMenu();
                    var choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            CustomerMenu();
                            break;
                        case "2":
                            LoanMenu();
                            break;
                        case "3":
                            PaymentMenu();
                            break;
                        case "4":
                            ReportsMenu();
                            break;
                        case "5":
                            exit = true;
                            Console.WriteLine("\n👋 Thank you for using Loan Management System. Goodbye!");
                            break;
                        default:
                            Console.WriteLine("❌ Invalid choice. Please try again.");
                            break;
                    }

                    if (!exit)
                    {
                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
            }
        }

        static void DisplayMainMenu()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                        MAIN MENU                               ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
            Console.WriteLine("  1. Customer Management");
            Console.WriteLine("  2. Loan Management");
            Console.WriteLine("  3. Payment Management");
            Console.WriteLine("  4. Reports & Statistics");
            Console.WriteLine("  5. Exit");
            Console.WriteLine("─────────────────────────────────────────────────────────────────");
            Console.Write("Enter your choice: ");
        }

        #region Customer Management

        static void CustomerMenu()
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();
                Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                   CUSTOMER MANAGEMENT                          ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
                Console.WriteLine("  1. Add New Customer");
                Console.WriteLine("  2. View All Customers");
                Console.WriteLine("  3. Search Customer");
                Console.WriteLine("  4. View Customer Details");
                Console.WriteLine("  5. Update Customer");
                Console.WriteLine("  6. Delete Customer");
                Console.WriteLine("  7. Back to Main Menu");
                Console.WriteLine("─────────────────────────────────────────────────────────────────");
                Console.Write("Enter your choice: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddNewCustomer();
                        break;
                    case "2":
                        customerService.DisplayAllCustomers();
                        break;
                    case "3":
                        SearchCustomer();
                        break;
                    case "4":
                        ViewCustomerDetails();
                        break;
                    case "5":
                        UpdateCustomer();
                        break;
                    case "6":
                        DeleteCustomer();
                        break;
                    case "7":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("❌ Invalid choice. Please try again.");
                        break;
                }

                if (!back)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        static void AddNewCustomer()
        {
            Console.WriteLine("\n--- Add New Customer ---");

            Console.Write("First Name: ");
            var firstName = Console.ReadLine();

            Console.Write("Last Name: ");
            var lastName = Console.ReadLine();

            Console.Write("Email: ");
            var email = Console.ReadLine();

            Console.Write("Phone Number: ");
            var phoneNumber = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("❌ First Name, Last Name, and Email are required!");
                return;
            }

            customerService.AddCustomer(firstName, lastName, email, phoneNumber);
        }

        static void SearchCustomer()
        {
            Console.Write("\nEnter search term (name or email): ");
            var searchTerm = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                Console.WriteLine("❌ Search term cannot be empty!");
                return;
            }

            customerService.SearchCustomers(searchTerm);
        }

        static void ViewCustomerDetails()
        {
            Console.Write("\nEnter Customer ID: ");
            if (int.TryParse(Console.ReadLine(), out int customerId))
            {
                customerService.DisplayCustomerDetails(customerId);
            }
            else
            {
                Console.WriteLine("❌ Invalid Customer ID!");
            }
        }

        static void UpdateCustomer()
        {
            Console.Write("\nEnter Customer ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int customerId))
            {
                Console.WriteLine("❌ Invalid Customer ID!");
                return;
            }

            Console.WriteLine("Leave blank to keep current value:");

            Console.Write("First Name: ");
            var firstName = Console.ReadLine();

            Console.Write("Last Name: ");
            var lastName = Console.ReadLine();

            Console.Write("Email: ");
            var email = Console.ReadLine();

            Console.Write("Phone Number: ");
            var phoneNumber = Console.ReadLine();

            customerService.UpdateCustomer(customerId, firstName, lastName, email, phoneNumber);
        }

        static void DeleteCustomer()
        {
            Console.Write("\nEnter Customer ID to delete: ");
            if (int.TryParse(Console.ReadLine(), out int customerId))
            {
                customerService.DeleteCustomer(customerId);
            }
            else
            {
                Console.WriteLine("❌ Invalid Customer ID!");
            }
        }

        #endregion

        #region Loan Management

        static void LoanMenu()
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();
                Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                     LOAN MANAGEMENT                            ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
                Console.WriteLine("  1. Create New Loan");
                Console.WriteLine("  2. View All Loans");
                Console.WriteLine("  3. View Loan Details");
                Console.WriteLine("  4. View Customer's Loans");
                Console.WriteLine("  5. View Active Loans");
                Console.WriteLine("  6. View Overdue Loans");
                Console.WriteLine("  7. Update Loan Status");
                Console.WriteLine("  8. Back to Main Menu");
                Console.WriteLine("─────────────────────────────────────────────────────────────────");
                Console.Write("Enter your choice: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateNewLoan();
                        break;
                    case "2":
                        loanService.DisplayAllLoans();
                        break;
                    case "3":
                        ViewLoanDetails();
                        break;
                    case "4":
                        ViewCustomerLoans();
                        break;
                    case "5":
                        loanService.DisplayActiveLoans();
                        break;
                    case "6":
                        loanService.DisplayOverdueLoans();
                        break;
                    case "7":
                        UpdateLoanStatus();
                        break;
                    case "8":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("❌ Invalid choice. Please try again.");
                        break;
                }

                if (!back)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        static void CreateNewLoan()
        {
            Console.WriteLine("\n--- Create New Loan ---");

            Console.Write("Customer ID: ");
            if (!int.TryParse(Console.ReadLine(), out int customerId))
            {
                Console.WriteLine("❌ Invalid Customer ID!");
                return;
            }

            Console.Write("Loan Amount: $");
            if (!decimal.TryParse(Console.ReadLine(), out decimal loanAmount) || loanAmount <= 0)
            {
                Console.WriteLine("❌ Invalid loan amount!");
                return;
            }

            Console.Write("Interest Rate (annual %): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal interestRate) || interestRate < 0)
            {
                Console.WriteLine("❌ Invalid interest rate!");
                return;
            }

            Console.Write("Term (months): ");
            if (!int.TryParse(Console.ReadLine(), out int termMonths) || termMonths <= 0)
            {
                Console.WriteLine("❌ Invalid term!");
                return;
            }

            Console.WriteLine("\nLoan Types:");
            Console.WriteLine("  1. Personal");
            Console.WriteLine("  2. Mortgage");
            Console.WriteLine("  3. Auto");
            Console.WriteLine("  4. Business");
            Console.WriteLine("  5. Student");
            Console.WriteLine("  6. Other");

            Console.Write("Select Loan Type (1-6): ");
            if (!int.TryParse(Console.ReadLine(), out int loanTypeChoice) || loanTypeChoice < 1 || loanTypeChoice > 6)
            {
                Console.WriteLine("❌ Invalid loan type!");
                return;
            }

            // Convert user choice to enum - make sure to cast to LoanTypes
            LoanTypes loanType = (LoanTypes)(loanTypeChoice - 1);

            // Call AddLoan with the correct parameter
            loanService.AddLoan(customerId, loanAmount, interestRate, termMonths, DateTime.Now , loanType);
        }


        static void ViewLoanDetails()
        {
            Console.Write("\nEnter Loan ID: ");
            if (int.TryParse(Console.ReadLine(), out int loanId))
            {
                loanService.DisplayLoanDetails(loanId);
            }
            else
            {
                Console.WriteLine("❌ Invalid Loan ID!");
            }
        }

        static void ViewCustomerLoans()
        {
            Console.Write("\nEnter Customer ID: ");
            if (!int.TryParse(Console.ReadLine(), out int customerId))
            {
                Console.WriteLine("❌ Invalid Customer ID!");
                return;
            }

            var loans = loanService.GetLoansByCustomerId(customerId);

            if (loans.Count == 0)
            {
                Console.WriteLine($"📭 No loans found for Customer ID {customerId}.");
                return;
            }

            Console.WriteLine($"\n--- Loans for Customer ID {customerId} ---\n");
            foreach (var loan in loans)
            {
                Console.WriteLine($"Loan #{loan.LoanId} | {loan.LoanType} | ${loan.LoanAmount:N2}");
                Console.WriteLine($"  Status: {loan.Status} | Balance: ${loan.RemainingBalance:N2}");
                Console.WriteLine("─────────────────────────────────────────────────────────────────");
            }
        }

        static void UpdateLoanStatus()
        {
            Console.Write("\nEnter Loan ID: ");
            if (!int.TryParse(Console.ReadLine(), out int loanId))
            {
                Console.WriteLine("❌ Invalid Loan ID!");
                return;
            }

            Console.WriteLine("\nLoan Status Options:");
            int index = 1;
            foreach (LoanStatus status in Enum.GetValues(typeof(LoanStatus)))
            {
                Console.WriteLine($"  {index}. {status}");
                index++;
            }

            Console.Write("Select Status (1-4): ");
            if (!int.TryParse(Console.ReadLine(), out int statusChoice) || statusChoice < 1 || statusChoice > 4)
            {
                Console.WriteLine("❌ Invalid status!");
                return;
            }

            LoanStatus selectedStatus = (LoanStatus)(statusChoice - 1);
            loanService.UpdateLoanStatus(loanId, selectedStatus);
        }

        #endregion

        #region Payment Management

        static void PaymentMenu()
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();
                Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                   PAYMENT MANAGEMENT                           ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
                Console.WriteLine("  1. Record Payment");
                Console.WriteLine("  2. View Payment History (by Loan)");
                Console.WriteLine("  3. View All Payments");
                Console.WriteLine("  4. View Payment Details");
                Console.WriteLine("  5. View Recent Payments");
                Console.WriteLine("  6. Delete Payment");
                Console.WriteLine("  7. Back to Main Menu");
                Console.WriteLine("─────────────────────────────────────────────────────────────────");
                Console.Write("Enter your choice: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RecordPayment();
                        break;
                    case "2":
                        ViewPaymentHistory();
                        break;
                    case "3":
                        paymentService.DisplayAllPayments();
                        break;
                    case "4":
                        ViewPaymentDetails();
                        break;
                    case "5":
                        ViewRecentPayments();
                        break;
                    case "6":
                        DeletePayment();
                        break;
                    case "7":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("❌ Invalid choice. Please try again.");
                        break;
                }

                if (!back)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        static void RecordPayment()
        {
            Console.WriteLine("\n--- Record Payment ---");

            Console.Write("Loan ID: ");
            if (!int.TryParse(Console.ReadLine(), out int loanId))
            {
                Console.WriteLine("❌ Invalid Loan ID!");
                return;
            }

            Console.Write("Payment Amount: $");
            if (!decimal.TryParse(Console.ReadLine(), out decimal paymentAmount) || paymentAmount <= 0)
            {
                Console.WriteLine("❌ Invalid payment amount!");
                return;
            }

            Console.WriteLine("\nPayment Types:");
            int index = 1;
            foreach (PaymentType type in Enum.GetValues(typeof(PaymentType)))
            {
                Console.WriteLine($"  {index}. {type}");
                index++;
            }

            Console.Write("Select Payment Type (1-4): ");
            if (!int.TryParse(Console.ReadLine(), out int typeChoice) || typeChoice < 1 || typeChoice > 4)
            {
                Console.WriteLine("❌ Invalid payment type!");
                return;
            }

            PaymentType selectedType = (PaymentType)(typeChoice - 1);

            Console.Write("Notes (optional, press Enter to skip): ");
            var notes = Console.ReadLine();

            paymentService.RecordPayment(loanId, paymentAmount, selectedType, notes);
        }

        static void ViewPaymentHistory()
        {
            Console.Write("\nEnter Loan ID: ");
            if (int.TryParse(Console.ReadLine(), out int loanId))
            {
                paymentService.DisplayPaymentHistory(loanId);
            }
            else
            {
                Console.WriteLine("❌ Invalid Loan ID!");
            }
        }

        static void ViewPaymentDetails()
        {
            Console.Write("\nEnter Payment ID: ");
            if (int.TryParse(Console.ReadLine(), out int paymentId))
            {
                paymentService.DisplayPaymentDetails(paymentId);
            }
            else
            {
                Console.WriteLine("❌ Invalid Payment ID!");
            }
        }

        static void ViewRecentPayments()
        {
            Console.Write("\nNumber of days (default 30): ");
            var input = Console.ReadLine();

            int days = 30;
            if (!string.IsNullOrWhiteSpace(input) && int.TryParse(input, out int parsedDays))
            {
                days = parsedDays;
            }

            paymentService.DisplayRecentPayments(days);
        }

        static void DeletePayment()
        {
            Console.Write("\nEnter Payment ID to delete: ");
            if (int.TryParse(Console.ReadLine(), out int paymentId))
            {
                paymentService.DeletePayment(paymentId);
            }
            else
            {
                Console.WriteLine("❌ Invalid Payment ID!");
            }
        }

        #endregion

        #region Reports and Statistics

        static void ReportsMenu()
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();
                Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                  REPORTS & STATISTICS                          ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
                Console.WriteLine("  1. Loan Statistics");
                Console.WriteLine("  2. Payment Statistics");
                Console.WriteLine("  3. Overdue Loans Report");
                Console.WriteLine("  4. Active Loans Summary");
                Console.WriteLine("  5. Back to Main Menu");
                Console.WriteLine("─────────────────────────────────────────────────────────────────");
                Console.Write("Enter your choice: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        loanService.DisplayLoanStatistics();
                        break;
                    case "2":
                        paymentService.DisplayPaymentStatistics();
                        break;
                    case "3":
                        loanService.DisplayOverdueLoans();
                        break;
                    case "4":
                        loanService.DisplayActiveLoans();
                        break;
                    case "5":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("❌ Invalid choice. Please try again.");
                        break;
                }

                if (!back)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        #endregion
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LoanManagementSystem.Data;
using LoanManagementSystem.Models;

using LoanManagementSystem.Repositories.Interfaces;
using LoanManagementSystem.Services.Interfaces;

using Microsoft.EntityFrameworkCore;


namespace LoanManagementSystem.Services.Implementations
{
    public class CustomerService : ICustomerService 
    {
        //  Dependency Injection - Repository injected through constructor
        private readonly ICustomerRepository _customerRepository;


        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }



        //method 1 : add a new customer 
        public void AddCustomer(string firstName, string lastName, string email, string phoneNumber)
        {
            //chekc if email already exists
            if(_customerRepository.EmailExists(email))
            {
                Console.WriteLine("A customer with this email already exists.");
                return;
            }

            //create a new customer 
            var customer = new Customer
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PhoneNumber = phoneNumber,
                DateRegistered = DateTime.Now
            };
            

            // Add customer using repository
            _customerRepository.Add(customer);

            Console.WriteLine($"Customer '{customer.FullName}' added successfully! (ID: {customer.CustomerId})");

        }

        //method 2: get all customers
        public List<Customer> GetAllCustomers()
        {
           return _customerRepository.GetCustomersWithLoans();

        }

        //method 3: get customer by id
        public Customer? GetCustomerById(int customerId)
        {
            return _customerRepository.GetCustomerWithLoans(customerId);
        }

        // method 4 : Display all customers
        public void DisplayAllCustomers()
        {
            var customers = GetAllCustomers();
            if (customers.Count == 0)
            {
                Console.WriteLine("No customers found.");
                return;
            }

            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                        CUSTOMER LIST                           ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");


            foreach (var customer in customers)
            {
                Console.WriteLine($"ID: {customer.CustomerId}");
                Console.WriteLine($"Name: {customer.FullName}");
                Console.WriteLine($"Email: {customer.Email}");
                Console.WriteLine($"Phone: {customer.PhoneNumber ?? "N/A"}");
                Console.WriteLine($"Joined: {customer.DateRegistered:MMM dd, yyyy}");
                Console.WriteLine("─────────────────────────────────────────────────────────────────");
            }
        }

        //method 5: Display customer details with loans
        public void DisplayCustomerDetails(int customerId)
        {
            var customer = GetCustomerById(customerId);
            if (customer == null)
            {
                Console.WriteLine("Customer not found.");
                return;
            }
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                      CUSTOMER DETAILS                          ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");
            Console.WriteLine($"ID: {customer.CustomerId}");
            Console.WriteLine($"Name: {customer.FullName}");
            Console.WriteLine($"Email: {customer.Email}");
            Console.WriteLine($"Phone: {customer.PhoneNumber}");
            Console.WriteLine($"Registered: {customer.DateRegistered}");
            Console.WriteLine($"Total Loans: {customer.Loans.Count}");
            if (customer.Loans.Count > 0)
            {
                Console.WriteLine("\nLoans:");
                foreach (var loan in customer.Loans)
                {
                    Console.WriteLine($"  Loan ID: {loan.LoanId}, Amount: {loan.LoanAmount}, Type: {loan.LoanType}, " +
                        $"Status: {loan.Status}, Start Date: {loan.StartDate.ToShortDateString()}, Due Date: {loan.DueDate.ToShortDateString()}");
                }
            }
            else
            {
                Console.WriteLine("No loans found for this customer.");
            }
        }

        //method 6: update customer details
        public void UpdateCustomer(int customerId, string? firstName = null, string? lastName = null, string? email = null, string? phoneNumber = null)
        {
            
                var customer = _customerRepository.GetById(customerId);
                if (customer == null)
                {
                    Console.WriteLine("Customer not found.");
                    return;
                }
                //update fields if new values are provided
                if (!string.IsNullOrEmpty(firstName))
                    customer.FirstName = firstName;
                if (!string.IsNullOrEmpty(lastName))
                    customer.LastName = lastName;
                if (!string.IsNullOrEmpty(email))
                {
                    // Business Logic: Check if email is already taken by another customer
                    var existingCustomer = _customerRepository.GetByEmail(email);

                    if (existingCustomer != null && existingCustomer.CustomerId != customerId)
                    {
                        Console.WriteLine("This email is already in use by another customer.");
                        return;
                    }
                    customer.Email = email;
                }

                if (!string.IsNullOrEmpty(phoneNumber))
                    customer.PhoneNumber = phoneNumber;

                _customerRepository.Update(customer);
                Console.WriteLine($"Customer '{customer.FullName}' updated successfully!");
            
        }

        //method 7: delete customer
        public void DeleteCustomer(int customerId)
        {
            
                var customer = _customerRepository.GetCustomerWithLoans(customerId);
                if (customer == null)
                {
                    Console.WriteLine("Customer not found.");
                    return;
                }
                if (customer.Loans.Any())
                {
                    Console.WriteLine("Cannot delete customer with existing loans. Please delete associated loans first.");
                    return;
                }
            _customerRepository.Delete(customer);
            Console.WriteLine($"Customer '{customer.FullName}' deleted successfully!");
            
        }

        //method 8 : search customers by name 
        public List<Customer> SearchCustomers(string searchTerm)
        {
             var customers = _customerRepository.SearchByName(searchTerm);
                if (customers.Count == 0)
                {
                    Console.WriteLine("No customers found matching the search criteria.");
                    //return;
                }
                Console.WriteLine($"\nFound {customers.Count} customer(s) matching '{searchTerm}':");
                foreach (var customer in customers)
                {
                    Console.WriteLine($"ID: {customer.CustomerId}, Name: {customer.FullName}, Email: {customer.Email}");
                }
            return customers;
        }
    }
}

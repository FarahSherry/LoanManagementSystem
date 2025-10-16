using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LoanManagementSystem.Models;

namespace LoanManagementSystem.Services.Interfaces
{
    public interface ICustomerService
    {
        // Basic CRUD Operations
        void AddCustomer(string firstName, string lastName, string email, string phoneNumber);
        Customer GetCustomerById(int customerId);
        List<Customer> GetAllCustomers();
        void UpdateCustomer(int customerId, string firstName = null, string lastName = null,
                          string email = null, string phoneNumber = null);
        void DeleteCustomer(int customerId);

        // Search and Display Operations
        List<Customer> SearchCustomers(string searchTerm);
        void DisplayAllCustomers();
        void DisplayCustomerDetails(int customerId);
    }
}

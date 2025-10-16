using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoanManagementSystem.Models;


namespace LoanManagementSystem.Repositories.Interfaces
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Customer GetByEmail(string email);
        List<Customer> GetCustomersWithLoans(); 
        Customer GetCustomerWithLoans(int customerId);

        bool EmailExists(string email);

        List<Customer> SearchByName(string searchTerm);

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using LoanManagementSystem.Data;
using LoanManagementSystem.Models;
using LoanManagementSystem.Repositories.Interfaces;



namespace LoanManagementSystem.Repositories.Implementations
{
    public class CustomerRepository : Repository<Customer>, ICustomerRepository
    {
        public CustomerRepository(LoanDbContext context) : base(context)
        {
        }

        public Customer GetByEmail(string email)
        {
            return _dbSet.FirstOrDefault(c => c.Email == email);
        }

        public List<Customer> GetCustomersWithLoans()
        {
            return _dbSet.Include(c => c.Loans)
                         .ToList();
        }

        public Customer GetCustomerWithLoans(int customerId)
        {
            return _dbSet.Include(c => c.Loans)
                         .FirstOrDefault(c => c.CustomerId == customerId);
        }


        public bool EmailExists(string email)
        {
            return _dbSet.Any(c => c.Email == email);
        }

        public List<Customer> SearchByName(string searchTerm)
        {
            return _dbSet.Where(c => c.FirstName.Contains(searchTerm) || c.LastName.Contains(searchTerm))
                         .ToList();
        }

        //override GetAll to include loans by defaultcx zdccdacd0
    
        public override IEnumerable<Customer> GetAll()
        {
            _context.ChangeTracker.Clear();
            return _dbSet.Include(c => c.Loans)
                         .ToList();
        }

        //  ADD THIS METHOD TOO
        public override Customer GetById(int id)
        {
            return _dbSet.Include(c => c.Loans)
                         .FirstOrDefault(c => c.CustomerId == id);
        }


    } 
    
}

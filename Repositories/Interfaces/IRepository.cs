using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Repositories.Interfaces
{
    //generic it works with any type  <T> and t must be class 
    public interface  IRepository<T> where T : class
    {
        T GetById(int id);
        IEnumerable<T> GetAll();

        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        void SaveChanges();

    }
}

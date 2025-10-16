using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoanManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using LoanManagementSystem.Data;

namespace LoanManagementSystem.Repositories.Implementations
{
    //implementing generic class of hayal entity T 
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly LoanDbContext _context;
        protected  readonly DbSet<T> _dbSet;
        public Repository(LoanDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }
        
        //virtual = child classes can override this method
        public virtual T GetById(int id)
        {
            return _dbSet.Find(id);
        }

        public virtual IEnumerable<T> GetAll()
        {
            return _dbSet.ToList();
        }

        public virtual void Add(T entity)
        {
            _dbSet.Add(entity);
            _context.SaveChanges();
        }

        public virtual void Update(T entity)
        {
            _dbSet.Update(entity);
            _context.SaveChanges();
        }

        public virtual void Delete(T entity)
        {
            _dbSet.Remove(entity);
            _context.SaveChanges();
        }

        public virtual void SaveChanges()
        {
            _context.SaveChanges();
        }

    }
}

using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Windows;
using WPF.Data;
using WPF.db.UnitOfWork;
using WPF.Models;
using static WPF.Data.AppDbContext;

namespace WPF.db.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public IEnumerable<T> GetAll() => _dbSet.ToList();

        public T Get(int id) => _dbSet.Find(id);

        public void Insert(T entity) => _dbSet.Add(entity);

     
        public void Delete(T entity)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
                _dbSet.Attach(entity);
            _dbSet.Remove(entity);
        }   public void Update(T entity)
        {
            _dbSet.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }



        
        public async Task<List<User>> FilterAsync(string keyword)
        {
            using (var context = new AppDbContext())
            {
                return await context.Users
                    .Where(u => u.FullName.Contains(keyword) || u.Username.Contains(keyword))
                    .OrderByDescending(u => u.UserId)
                    .ToListAsync();
            }
        }
        public async Task<bool> CreateOrderWithReviewAsync(Order order, Review review)
        {
            using (var context = new AppDbContext())
            using (var transaction = context.Database.BeginTransaction())
            {
                try
                {
                    context.Orders.Add(order);
                    context.Reviews.Add(review);
                    await context.SaveChangesAsync();

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }
        
    }
}

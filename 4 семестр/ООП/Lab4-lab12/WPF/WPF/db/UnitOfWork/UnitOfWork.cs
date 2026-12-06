using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.Data;
using WPF.db.Repository;
using WPF.Models;

namespace WPF.db.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IRepository<User> Users { get; }
        public IRepository<Service> Services { get; }
        public IRepository<Order> Orders { get; }
        public IRepository<Review> Reviews { get; }
        public IRepository<ConsultationRequest> ConsultationRequests { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Users = new Repository<User>(_context);
            Services = new Repository<Service>(_context);
            Orders = new Repository<Order>(_context);
            Reviews = new Repository<Review>(_context);
            ConsultationRequests = new Repository<ConsultationRequest>(_context);
        }

        public int Complete() => _context.SaveChanges();

        public void Dispose() => _context.Dispose();

    }

}

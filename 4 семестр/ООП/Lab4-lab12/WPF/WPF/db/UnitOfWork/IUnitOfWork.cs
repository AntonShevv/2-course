using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.db.Repository;
using WPF.Models;

namespace WPF.db.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<User> Users { get; }
        IRepository<Service> Services { get; }
        IRepository<Order> Orders { get; }
        IRepository<Review> Reviews { get; }
        IRepository<ConsultationRequest> ConsultationRequests { get; }

        int Complete(); 
    }

}

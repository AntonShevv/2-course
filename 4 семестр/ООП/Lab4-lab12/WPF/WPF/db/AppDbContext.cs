using System.Data.Entity;
using WPF;
using System.ComponentModel.DataAnnotations;
using WPF.Models;
using WPF.Data;
using WPF.db.UnitOfWork;
namespace WPF.Data
{

    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=AppDbContext")
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<ConsultationRequest> ConsultationRequests { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasMany(u => u.Reviews)
                .WithRequired(r => r.User)
                .HasForeignKey(r => r.UserId);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Orders)
                .WithOptional(o => o.User)
                .HasForeignKey(o => o.UserId);

            modelBuilder.Entity<User>()
                .HasMany(u => u.ConsultationRequests)
                .WithRequired(cr => cr.User)
                .HasForeignKey(cr => cr.UserId);

            modelBuilder.Entity<Service>()
                .HasMany(s => s.Orders)
                .WithRequired(o => o.Service)
                .HasForeignKey(o => o.ServiceId);

            modelBuilder.Entity<Service>()
                .HasMany(s => s.Reviews)
                .WithRequired(r => r.Service)
                .HasForeignKey(r => r.ServiceId);
        }
    }
}

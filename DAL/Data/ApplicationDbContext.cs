using Demo2;
using Microsoft.EntityFrameworkCore;
using Demo2.Models;
using System.Reflection;
using DAL.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using DAL.Entities.Identity;
namespace DAL.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {

        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }

       

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}

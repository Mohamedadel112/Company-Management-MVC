using DAL.Data;
using DAL.Repositories.Generic;
using Demo2.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(ApplicationDbContext Context) : base(Context)
        {
        }
    }
}

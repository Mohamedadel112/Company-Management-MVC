using DAL.Data;
using DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbcontext;
        public UnitOfWork(ApplicationDbContext dbcontext)
        {
            this._dbcontext = dbcontext;                                                
        }

        public IEmployeeRepository EmpRepo => new EmployeeRepository(_dbcontext);
        public IDepartmentRepository DeptRepo => new DepartmentRepository(_dbcontext);

        public async Task<int> CompleteAsync()
        {
            return await _dbcontext.SaveChangesAsync();
        }

    

        public async ValueTask DisposeAsync()
        {
            await _dbcontext.DisposeAsync();
        }

    }
}

using DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.UnitOfWork
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        public IEmployeeRepository EmpRepo { get; }
        public IDepartmentRepository DeptRepo { get; }

        Task<int> CompleteAsync();


    }
}

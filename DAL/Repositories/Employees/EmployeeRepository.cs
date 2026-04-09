using DAL.Data;
using DAL.Entities;
using DAL.Repositories.Generic;
using Microsoft.EntityFrameworkCore;


namespace DAL.Repositories;

public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(ApplicationDbContext Context) : base(Context)
    {

    }
}

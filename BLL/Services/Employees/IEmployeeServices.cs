using BLL.DepartmentTransferObject.Employees;
using System.Buffers;


namespace BLL.Services.Employees
{
    public interface IEmployeeServices
    {
       Task<IEnumerable<EmployeeToReturnDto>> GetAllAsync(string SearchValue);
       Task<EmployeeDetailsResponse?> GetByIdAsync(int id);
       Task<int >AddAsync(EmployeeAddRequest request);
       Task<int >UpdateAsync(EmployeeUpdateRequest request);
       Task<bool> DeleteAsync(int id);
    }
}

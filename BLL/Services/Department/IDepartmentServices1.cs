using BLL.DepartmentTransferObject.Departments;
using System.Buffers;

namespace Demo2.Services.Department
{
    public interface IDepartmentServices1
    {
      Task<IEnumerable<DepartmentResponse>>GetAllAsync();
      Task<DepartmentDetailsResponse?> GetByIdAsync(int id);
      Task<int >AddAsync(DepartmentRequest request);
      Task<int >UpdateAsync(DepartmentUpdateRequest request);
      Task<bool> DeleteAsync(int id);
    }
}
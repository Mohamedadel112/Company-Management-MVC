using BLL.DepartmentTransferObject.Departments;
using DAL.Data;
using DAL.Repositories;
using DAL.UnitOfWork;
using Demo2.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Demo2.Services.Department
{
    public class DepartmentServices(IUnitOfWork unitOfWork ,ApplicationDbContext context) : IDepartmentServices1
    // injection
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<DepartmentDetailsResponse?> GetByIdAsync(int id)
        {
            var department =await _unitOfWork.DeptRepo.GetByIdAsync(id);
            return department is null ? null : department.ToDetailsResponse();
        }

        public async Task<IEnumerable<DepartmentResponse>> GetAllAsync()
        {
            //string search = SearchValue?.ToLower() ?? " ";
            var departments =await _unitOfWork.DeptRepo.GetAllAsync();
            return departments.Where(d => !d.ISDeleted)
                               .Select(e => e.ToResponse())
                                .Where(e => e != null);
        }

        public async Task<int> AddAsync(DepartmentRequest request)
        {
            var department = request.ToEntity();
            _unitOfWork.DeptRepo.Add(department);
            return await _unitOfWork.CompleteAsync();
        }

        public async Task<int> UpdateAsync(DepartmentUpdateRequest request)
        {
            //var Exist = await _context.Departments.FindAsync(request.ID);
            //if (Exist == null) throw new Exception("Department Not Found");
            var department = request.ToEntity(request.CreateOn);
            _unitOfWork.DeptRepo.Update(department);
            //_context.Entry(Exist).CurrentValues.SetValues(department);
            return await _unitOfWork.CompleteAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var DeptRepository = _unitOfWork.DeptRepo;

            var department =await DeptRepository.GetByIdAsync(id);
            if (department is null)
            {
                return false;
            }
            DeptRepository.Delete(department);

            return await _unitOfWork.CompleteAsync()>0?true:false; 
        }

    }
}

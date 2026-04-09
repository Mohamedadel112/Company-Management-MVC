using BLL.Comman.Services.AttachmentServices;
using BLL.DepartmentTransferObject.Employees;
using DAL.Repositories;
using DAL.UnitOfWork;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Employees
{
    public class EmployeeServices(IUnitOfWork unitOfWork,IAttachmentServices Attachment) : IEmployeeServices
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IAttachmentServices _attachment = Attachment;
        public async Task<IEnumerable<EmployeeToReturnDto>> GetAllAsync(string SearchValue)
        {
            string search = SearchValue?.ToLower() ?? " ";
            var departments =await _unitOfWork.EmpRepo.GetAllAsync();
            return  departments.Where(e=>!e.ISDeleted&&(string.IsNullOrEmpty(search) ||e.name.ToLower().Contains(search)))
                              .Select(d => d.ToResponse())
                               .Where(d => d != null);
        }


        public async Task<EmployeeDetailsResponse?> GetByIdAsync(int id)
        {
            var department =await _unitOfWork.EmpRepo.GetByIdAsync(id);
            return department is null ? null : department.ToDetailsResponse();
        }


        public async Task<int> AddAsync(EmployeeAddRequest request)
        {
            var employee = request.ToEntity();
            if (request.Image != null)
            {
                var uploadedImage = await _attachment.UploadAsync(request.Image, "images");
                if (uploadedImage != null)
                    employee.ImageUrl = uploadedImage;
            }

            _unitOfWork.EmpRepo.Add(employee);
            return await _unitOfWork.CompleteAsync();
        }


        public async Task<int> UpdateAsync(EmployeeUpdateRequest request)
        {
            var employee = request.ToEntity();
            _unitOfWork.EmpRepo.Update(employee);
            return await _unitOfWork.CompleteAsync();
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var EmpRepository = _unitOfWork.EmpRepo;
            var Emp =await EmpRepository.GetByIdAsync(id);

            if(Emp != null)
                EmpRepository.Delete(Emp) ;
           return await _unitOfWork.CompleteAsync()>0;
        }



    }
}

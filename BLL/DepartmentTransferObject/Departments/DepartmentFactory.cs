using Demo2.Models;

namespace BLL.DepartmentTransferObject.Departments
{
    public static class DepartmentFactory
    {

        public static DepartmentResponse ToResponse(this Department department)
        {
            return new()
            {

                Code = department.Code,
                Name = department.Name,
                Description = department.Description,
                Id = department.Id,
                CreateOn = department.CreateOn,
            };
        }

        public static DepartmentDetailsResponse ToDetailsResponse(this Department department)
        {
            return new()
            {
                Id = department.Id,
                Code = department.Code,
                Name = department.Name,
                ISDeleted = department.ISDeleted,
                Description = department.Description,
                CreateBy = department.CreateBy,
                CreateOn = department.CreateOn,
                LastModifiedBy = department.LastModifiedBy,
                LastModifiedOn = department.LastModifiedOn,
            };
        }

        public static Department ToEntity(this DepartmentRequest request)
        {
            return new()
            {
                Code = request.Code,
                Name = request.Name,
                Description = request.Description,
                CreateOn = request.CreationDate,
                LastModifiedBy=1,
                CreateBy=1,
                LastModifiedOn=DateTime.UtcNow,
            };
        }

        public static Department ToEntity(this DepartmentUpdateRequest request, DateOnly existing)
        {
            return new()
            {
                Id = request.ID,
                Code = request.Code,
                Name = request.Name,
                Description = request.Description,
                CreationDate=existing 

            };
        }

    }
}

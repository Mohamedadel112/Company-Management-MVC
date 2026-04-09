using System.ComponentModel.DataAnnotations;

namespace BLL.DepartmentTransferObject.Departments
{
    public class DepartmentRequest
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string? Description { get; set; }
        public DateOnly CreationDate { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace BLL.DepartmentTransferObject.Departments
{
    public class DepartmentResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string? Description { get; set; }
        [Display(Name = "Creation Date")]
        public DateOnly CreateOn { get; set; }

    }
}

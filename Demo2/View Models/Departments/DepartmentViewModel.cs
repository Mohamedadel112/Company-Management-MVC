namespace Presentation_Layer.View_Models
{
    public class DepartmentViewModel
    {
        public string Name { get; set; } = null!;
        public string?Description { get; set; }
        public string Code { get; set; }=null!;
        public DateOnly CreationDate { get; set; }

    }
}

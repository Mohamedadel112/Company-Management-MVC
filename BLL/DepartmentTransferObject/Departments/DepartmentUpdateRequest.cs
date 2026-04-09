namespace BLL.DepartmentTransferObject.Departments
{
    public class DepartmentUpdateRequest
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string? Description { get; set; }
        public DateOnly CreateOn { get; set; }
    }
}

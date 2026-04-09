namespace BLL.DepartmentTransferObject.Departments
{
    public class DepartmentDetailsResponse
    {
        public int Id { get; set; }
        public bool ISDeleted { get; set; }
        public DateOnly CreateOn { get; set; }
        public int CreateBy { get; set; }
        public int LastModifiedBy { get; set; }
        public DateTime LastModifiedOn { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string? Description { get; set; }
    }
}

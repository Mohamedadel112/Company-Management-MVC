using DAL.Entities;

namespace Demo2.Models
{
    public class Department : Base
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string? Description { get; set; }
        public DateOnly CreationDate { get; set; }
        public virtual ICollection<Employee> Employees { get; set; } = new  HashSet<Employee>();
    }
}

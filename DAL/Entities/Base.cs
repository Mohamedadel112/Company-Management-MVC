namespace Demo2.Models
{
    public class Base
    {
        public int Id { get; set; }
        public bool ISDeleted { get; set; }
        public DateOnly CreateOn { get; set; }
        public int CreateBy { get; set; }
        public int LastModifiedBy { get; set; }
        public DateTime LastModifiedOn { get; set; }

    }
}

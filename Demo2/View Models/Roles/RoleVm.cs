namespace Presentation_Layer.View_Models.Roles
{
    public class RoleVm
    {
        public string Id { get; set; }
        public string Name { get; set; }

        public List<RoleUserVm> Users { get; set; } = new List<RoleUserVm>();
        public RoleVm()
        {
            Id = Guid.NewGuid().ToString();
        }
    }
}

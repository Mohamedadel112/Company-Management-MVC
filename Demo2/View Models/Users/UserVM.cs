namespace Presentation_Layer.View_Models.Users
{
    public class UserVM
    {
        public string Id { get; set; }
        public string Fname { get; set; }
        public string Lname { get; set; }
        public string Email { get; set; }

        public IEnumerable<string> Roles { get; set; } = new List<string>();


    }
}

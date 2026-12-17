namespace StudentPortal.Web.Models
{
    public class AddStudentViewModel
    {
        public string Name { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public DateOnly DateOfBirth { get; set; }

        public string Gender { get; set; } = string.Empty;
        public bool Subscribed { get; set; }
    }
}

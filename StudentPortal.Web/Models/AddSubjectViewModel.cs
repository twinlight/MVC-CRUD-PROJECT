namespace StudentPortal.Web.Models
{
    public class AddSubjectViewModel
    {
        public int Id { get; set; }
        public string CourseCode { get; set; }

        public string SubjectName { get; set; }

        public decimal CreditHours { get; set; }

        public bool Elective { get; set; }
    }
}

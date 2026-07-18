namespace UniManage.Models
{
    public class Course
    {
        public string? CourseId { get; set; }

        public string? CourseName { get; set; }

        public string? LecturerName { get; set; }

        public string? Timeline { get; set; }

        public int EnrollmentLimit { get; set; }

        public int CurrentStudents { get; set; }
    }
}
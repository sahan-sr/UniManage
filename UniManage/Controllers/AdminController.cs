using Microsoft.AspNetCore.Mvc;
using UniManage.Models;

public class AdminController : Controller
{
    public IActionResult Dashboard(string username)
    {
        ViewBag.Username = username;
        ViewBag.Lecturers = JsonHelper.GetUsers()
    .Where(u => u.Role == "Lecturer")
    .ToList();
        ViewBag.TotalUsers = JsonHelper.GetUsers().Count;

        ViewBag.TotalStudents = JsonHelper.GetUsers()
            .Count(u => u.Role == "Student");

        ViewBag.TotalLecturers = JsonHelper.GetUsers()
            .Count(u => u.Role == "Lecturer");

        ViewBag.TotalCourses = JsonHelper.GetCourses().Count;

        ViewBag.TotalEnrollments = JsonHelper.GetEnrollments().Count;

        ViewBag.TotalAssignments = JsonHelper.GetAssignments().Count;

        var courses = JsonHelper.GetCourses();

        return View(courses);
    }

    [HttpPost]
    public IActionResult AddCourse(
    string username,
    string courseId,
    string courseName,
    string lecturerName,
    string timeline,
    int enrollmentLimit)
    {
        var courses = JsonHelper.GetCourses();

        courses.Add(new Course
        {
            CourseId = courseId,
            CourseName = courseName,
            LecturerName = lecturerName,
            Timeline = timeline,
            EnrollmentLimit = enrollmentLimit,
            CurrentStudents = 0
        });

        JsonHelper.SaveCourses(courses);

        TempData["Message"] = "Course Added Successfully!";

        return RedirectToAction("Dashboard", new { username });
    }


    [HttpPost]
    public IActionResult DeleteCourse(string courseId, string username)
    {
        var courses = JsonHelper.GetCourses();

        var course = courses.FirstOrDefault(c => c.CourseId == courseId);

        if (course != null)
        {
            courses.Remove(course);

            JsonHelper.SaveCourses(courses);

            TempData["Message"] = "Course Removed Successfully!";
        }

        return RedirectToAction("Dashboard", new { username });
    }
}
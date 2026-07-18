using Microsoft.AspNetCore.Mvc;
using UniManage.Models;
using Microsoft.AspNetCore.Http;
using System.IO;

public class StudentController : Controller
{
    public IActionResult Dashboard(string username)
    {
        ViewBag.Username = username;

        ViewBag.Courses = JsonHelper.GetCourses();

        ViewBag.Assignments = JsonHelper.GetAssignments();

        ViewBag.Submissions = JsonHelper.GetSubmissions()
    .Where(s => s.StudentName == username)

        
    .ToList();

        ViewBag.Messages = JsonHelper.GetMessages()
    .Where(m => m.Receiver == username)
    .ToList();

        ViewBag.Lecturers = JsonHelper.GetUsers()
            .Where(u => u.Role == "Lecturer")
            .ToList();

        var enrollments = JsonHelper.GetEnrollments()
            .Where(e => e.StudentName == username)
            .ToList();

        ViewBag.TotalMyCourses = enrollments.Count;

        ViewBag.TotalAssignments = JsonHelper.GetAssignments().Count;

        ViewBag.TotalMessages = JsonHelper.GetMessages()
            .Count(m => m.Receiver == username);

        

        return View(enrollments);
    }

    [HttpPost]
    public IActionResult Enroll(string username, string courseId)
    {
        var courses = JsonHelper.GetCourses();

        var enrollments = JsonHelper.GetEnrollments();

        var course = courses.FirstOrDefault(c => c.CourseId == courseId);

        if (course == null)
        {
            return RedirectToAction("Dashboard", new { username });
        }

        bool alreadyEnrolled = enrollments.Any(e =>
            e.StudentName == username &&
            e.CourseId == courseId);

        if (alreadyEnrolled)
        {
            TempData["Message"] = "Already Enrolled!";

            return RedirectToAction("Dashboard", new { username });
        }

        if (course.CurrentStudents >= course.EnrollmentLimit)
        {
            TempData["Message"] = "Course Enrollment Limit Reached!";

            return RedirectToAction("Dashboard", new { username });
        }

        enrollments.Add(new Enrollment
        {
            StudentName = username,
            CourseId = course.CourseId,
            CourseName = course.CourseName
        });

        course.CurrentStudents++;

        JsonHelper.SaveEnrollments(enrollments);

        JsonHelper.SaveCourses(courses);

        TempData["Message"] = "Enrollment Successful!";

        return RedirectToAction("Dashboard", new { username });
    }

    [HttpPost]
    public async Task<IActionResult> SubmitAssignment(
    string username,
    string courseId,
    string assignmentTitle,
    IFormFile assignmentFile)
    {
        string fileName = "";

        if (assignmentFile != null)
        {
            fileName = Guid.NewGuid().ToString() +
                       Path.GetExtension(assignmentFile.FileName);

            string path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/uploads",
                fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await assignmentFile.CopyToAsync(stream);
            }
        }

        var submissions = JsonHelper.GetSubmissions();

        submissions.Add(new Submission
        {
            StudentName = username,
            CourseId = courseId,
            AssignmentTitle = assignmentTitle,
            FileName = fileName,
            Grade = "Pending",
            Feedback = "Pending"
        });

        JsonHelper.SaveSubmissions(submissions);

        TempData["Message"] = "Assignment Submitted Successfully!";

        return RedirectToAction("Dashboard", new { username });
    }

    [HttpPost]
    public IActionResult SendMessage(
    string sender,
    string receiver,
    string messageText)
    {
        var messages = JsonHelper.GetMessages();

        messages.Add(new Message
        {
            Sender = sender,
            Receiver = receiver,
            MessageText = messageText,
            DateTimeSent = DateTime.Now.ToString()
        });

        JsonHelper.SaveMessages(messages);

        TempData["Message"] = "Message Sent Successfully!";

        return RedirectToAction("Dashboard", new { username = sender });
    }
}
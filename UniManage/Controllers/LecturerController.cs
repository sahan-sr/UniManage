using Microsoft.AspNetCore.Mvc;
using UniManage.Models;
using Microsoft.AspNetCore.Http;
using System.IO;

public class LecturerController : Controller
{
    public IActionResult Dashboard(string username)
    {
        ViewBag.Username = username;

        var courses = JsonHelper.GetCourses()
            .Where(c => c.LecturerName == username)
            .ToList();

        ViewBag.Assignments = JsonHelper.GetAssignments();

        ViewBag.Submissions = JsonHelper.GetSubmissions();

        ViewBag.Messages = JsonHelper.GetMessages()
    .Where(m => m.Receiver == username)
    .ToList();

        ViewBag.Students = JsonHelper.GetUsers()
            .Where(u => u.Role == "Student")
            .ToList();

        ViewBag.TotalCourses = courses.Count;

        ViewBag.TotalAssignments = JsonHelper.GetAssignments()
            .Count(a => a.LecturerName == username);

        ViewBag.TotalSubmissions = JsonHelper.GetSubmissions().Count;

        return View(courses);
    }

    [HttpPost]
    public async Task<IActionResult> AddAssignment(
    string username,
    string courseId,
    string assignmentTitle,
    string deadline,
    IFormFile materialFile)
    {
        string fileName = "";

        if (materialFile != null)
        {
            fileName = Guid.NewGuid().ToString() +
                       Path.GetExtension(materialFile.FileName);

            string path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/uploads",
                fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await materialFile.CopyToAsync(stream);
            }
        }

        var assignments = JsonHelper.GetAssignments();

        assignments.Add(new Assignment
        {
            CourseId = courseId,
            AssignmentTitle = assignmentTitle,
            Deadline = deadline,
            LecturerName = username,
            MaterialFile = fileName
        });

        JsonHelper.SaveAssignments(assignments);

        TempData["Message"] = "Assignment Added Successfully!";

        return RedirectToAction("Dashboard", new { username });
    }

    [HttpPost]
    public IActionResult GradeSubmission(
        string username,
        string studentName,
        string assignmentTitle,
        string grade,
        string feedback)
    {
        var submissions = JsonHelper.GetSubmissions();

        var submission = submissions.FirstOrDefault(s =>
            s.StudentName == studentName &&
            s.AssignmentTitle == assignmentTitle);

        if (submission != null)
        {
            submission.Grade = grade;
            submission.Feedback = feedback;

            JsonHelper.SaveSubmissions(submissions);
        }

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
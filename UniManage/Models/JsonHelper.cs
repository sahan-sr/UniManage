using System.Text.Json;
using UniManage.Models;

public static class JsonHelper
{
    private static string usersPath = "Data/users.json";

    private static string coursesPath = "Data/courses.json";

    private static string enrollmentsPath = "Data/enrollments.json";

    private static string assignmentsPath = "Data/assignments.json";

    private static string submissionsPath = "Data/submissions.json";

    private static string messagesPath = "Data/messages.json";

    // ================= USERS =================

    public static List<User> GetUsers()
    {
        if (!File.Exists(usersPath))
        {
            return new List<User>();
        }

        string json = File.ReadAllText(usersPath);

        if (string.IsNullOrEmpty(json))
        {
            return new List<User>();
        }

        return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
    }

    public static void SaveUsers(List<User> users)
    {
        string json = JsonSerializer.Serialize(users, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(usersPath, json);
    }

    // ================= COURSES =================

    public static List<Course> GetCourses()
    {
        if (!File.Exists(coursesPath))
        {
            return new List<Course>();
        }

        string json = File.ReadAllText(coursesPath);

        if (string.IsNullOrEmpty(json))
        {
            return new List<Course>();
        }

        return JsonSerializer.Deserialize<List<Course>>(json) ?? new List<Course>();
    }

    public static void SaveCourses(List<Course> courses)
    {
        string json = JsonSerializer.Serialize(courses, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(coursesPath, json);
    }

    public static List<Enrollment> GetEnrollments()
    {
        if (!File.Exists(enrollmentsPath))
        {
            return new List<Enrollment>();
        }

        string json = File.ReadAllText(enrollmentsPath);

        if (string.IsNullOrEmpty(json))
        {
            return new List<Enrollment>();
        }

        return JsonSerializer.Deserialize<List<Enrollment>>(json) ?? new List<Enrollment>();
    }

    public static void SaveEnrollments(List<Enrollment> enrollments)
    {
        string json = JsonSerializer.Serialize(enrollments, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(enrollmentsPath, json);
    }

    public static List<Assignment> GetAssignments()
    {
        if (!File.Exists(assignmentsPath))
        {
            return new List<Assignment>();
        }

        string json = File.ReadAllText(assignmentsPath);

        if (string.IsNullOrEmpty(json))
        {
            return new List<Assignment>();
        }

        return JsonSerializer.Deserialize<List<Assignment>>(json) ?? new List<Assignment>();
    }

    public static void SaveAssignments(List<Assignment> assignments)
    {
        string json = JsonSerializer.Serialize(assignments, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(assignmentsPath, json);
    }

    public static List<Submission> GetSubmissions()
    {
        if (!File.Exists(submissionsPath))
        {
            return new List<Submission>();
        }

        string json = File.ReadAllText(submissionsPath);

        if (string.IsNullOrEmpty(json))
        {
            return new List<Submission>();
        }

        return JsonSerializer.Deserialize<List<Submission>>(json) ?? new List<Submission>();
    }

    public static void SaveSubmissions(List<Submission> submissions)
    {
        string json = JsonSerializer.Serialize(submissions, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(submissionsPath, json);
    }

    public static List<Message> GetMessages()
    {
        if (!File.Exists(messagesPath))
        {
            return new List<Message>();
        }

        string json = File.ReadAllText(messagesPath);

        if (string.IsNullOrEmpty(json))
        {
            return new List<Message>();
        }

        return JsonSerializer.Deserialize<List<Message>>(json) ?? new List<Message>();
    }

    public static void SaveMessages(List<Message> messages)
    {
        string json = JsonSerializer.Serialize(messages, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(messagesPath, json);
    }

}
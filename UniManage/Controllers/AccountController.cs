using Microsoft.AspNetCore.Mvc;
using UniManage.Models;

public class AccountController : Controller
{
    [HttpPost]
    public IActionResult Register(string email, string username, string password, string role)
    {
        var users = JsonHelper.GetUsers();

        bool userExists = users.Any(u => u.Username == username);

        if (userExists)
        {
            TempData["Message"] = "Username already exists!";
            return View("~/Views/Home/Index.cshtml");
        }

        if (string.IsNullOrWhiteSpace(email) ||
   string.IsNullOrWhiteSpace(username) ||
   string.IsNullOrWhiteSpace(password))
        {
            TempData["Message"] = "All Fields Are Required!";

            return View("~/Views/Home/Index.cshtml");
        }

        if (password.Length < 6)
        {
            TempData["Message"] = "Password Must Be At Least 6 Characters!";

            return View("~/Views/Home/Index.cshtml");
        }

        users.Add(new User
        {
            Email = email,
            Username = username,
            Password = password,
            Role = role
        });

        JsonHelper.SaveUsers(users);

        TempData["Message"] = "Registration Successful!";

        return View("~/Views/Home/Index.cshtml");
    }

    [HttpPost]
    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            TempData["Message"] = "Please Enter Username and Password!";

            return View("~/Views/Home/Index.cshtml");
        }

        var users = JsonHelper.GetUsers();

        var user = users.FirstOrDefault(u =>
            u.Username == username &&
            u.Password == password);

        if (user != null)
        {
            TempData["Message"] = "Login Successful!";

            if (user.Role == "Student")
                return RedirectToAction("Dashboard", "Student",
                    new { username = user.Username });

            if (user.Role == "Lecturer")
                return RedirectToAction("Dashboard", "Lecturer",
                    new { username = user.Username });

            if (user.Role == "Admin")
                return RedirectToAction("Dashboard", "Admin",
                    new { username = user.Username });
        }

        TempData["Message"] = "Invalid Username or Password!";

        return View("~/Views/Home/Index.cshtml");
    }

    public IActionResult Logout()
    {
        TempData["Message"] = "Logout Successful!";

        return RedirectToAction("Index", "Home");
    }
}
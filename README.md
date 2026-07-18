UniManage - University Course Management System (UCMS)
Overview

UniManage is a web-based University Course Management System developed using ASP.NET Core MVC with the C# programming language in Visual Studio.

The purpose of the system is to provide a centralized platform where Students, Lecturers, and Administrators can manage university academic activities through role-based dashboards.

This project was developed as an academic coursework to demonstrate the implementation of the MVC architecture, Object-Oriented Programming (OOP), CRUD operations, authentication, file handling, and JSON-based data storage.

  Technologies Used - 
  
ASP.NET Core MVC
C#
HTML5
CSS3
Razor Views
Visual Studio 2022
JSON File Database
Git & GitHub

  System Features - 
  
User Authentication-
User Registration
User Login
Logout
Role-based Authentication
Three User Roles
Student
Lecturer
Administrator

Student Features- 
View available courses
Enroll in courses
View enrolled courses
Download assignment materials
Upload assignment submissions
View grades
View lecturer feedback
Send messages to lecturers
Receive inbox messages
Dashboard statistics

Lecturer Features-
View assigned courses
Create assignments
Upload assignment materials
View student submissions
Download submitted assignments
Grade assignments
Provide student feedback
Send messages to students
View inbox messages
Dashboard statistics

Administrator Features- 
Create courses
Delete courses
Assign lecturers to courses
View all registered courses
View university statistics
Dashboard analytics
System overview 

Project Structure
UniManage
│
├── Controllers
│   ├── AccountController.cs
│   ├── StudentController.cs
│   ├── LecturerController.cs
│   ├── AdminController.cs
│   └── HomeController.cs
│
├── Models
│   ├── User.cs
│   ├── Course.cs
│   ├── Enrollment.cs
│   ├── Assignment.cs
│   ├── Submission.cs
│   ├── Message.cs
│   └── JsonHelper.cs
│
├── Views
│   ├── Home
│   ├── Student
│   ├── Lecturer
│   ├── Admin
│   └── Shared
│
├── Data
│   ├── users.json
│   ├── courses.json
│   ├── enrollments.json
│   ├── assignments.json
│   ├── submissions.json
│   └── messages.json
│
└── wwwroot

MVC Architecture - The project follows the Model-View-Controller (MVC) design pattern.

Models - Contain the data structure of the application.

Examples:
User
Course
Enrollment
Assignment
Submission
Message

Views - Responsible for displaying the user interface.

Examples:
Login Page
Student Dashboard
Lecturer Dashboard
Admin Dashboard

Controllers - Process requests from users and connect Views with Models.

Examples:
Register users
Authenticate login
Add courses
Enroll students
Create assignments
Grade submissions
Send messages

JSON Database - Instead of SQL Server, this project uses JSON files as a lightweight local database.

Stored files include -
users.json
courses.json
enrollments.json
assignments.json
submissions.json
messages.json

The JsonHelper class performs- 

Reading JSON data
Writing JSON data
Updating records
Saving changes

Object-Oriented Programming Concepts Used - 
Classes
Objects
Properties
Methods
Encapsulation
Collections (List<T>)
Object Initialization

Security Features - 
Role-based login
Authentication
Required input validation
Password verification
File upload handling
Route protection

Installation Guide - 

1. Clone Repository
git clone https://github.com/YOUR_USERNAME/UniManageSystem.git

2. Open Project
Open the solution in Visual Studio 2022

3. Restore Packages
Visual Studio restores NuGet packages automatically.If not, Build → Restore NuGet Packages

5. Run the Project
Press F5 or Ctrl + F5
The application will open in your default web browser.

Default Workflow
Register
Select role
Enter email
Enter username
Enter password

↓

Account saved to

users.json

↓

Login

↓

Dashboard based on role

Future Improvements- 
SQL Server Database
Password Hashing
Email Verification
Forgot Password
JWT Authentication
Profile Pictures
Notifications
Attendance Management
Timetable Management
Online Exams
Cloud Storage
Admin Reports with Charts

Learning Outcomes - 

This project demonstrates knowledge of, 

ASP.NET Core MVC
C#
MVC Architecture
Object-Oriented Programming
CRUD Operations
File Upload
JSON Data Storage
Authentication
Role-Based Authorization
Git Version Control
GitHub Repository Management

Author - 

Sahan Rashmika
BEng (Hons) Software Engineering, London metropolitan 

License - 
This project was developed for educational purposes as part of university coursework. It may be freely used for learning and reference.

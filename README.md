# GroomEase: A Pet Grooming Appointment and Management System

ASP.NET Core MVC (C#) + MySQL (Laragon) + Entity Framework Core.

## What you need
- .NET SDK 10 
- Laragon with MySQL running
- VS Code (or Visual Studio)

## First-time setup
1. Start MySQL in Laragon.

2. Open `appsettings.json` and check the connection string. Laragon's default is user `root` with an empty password. Change it if yours is different.

3. Open a terminal in this folder and run:
    dotnet run

4. Open http://localhost:5080

The database `groomease_db` and the sample data are created automatically on the first run.

## Demo accounts
Role                        Email                       Password 

Admin (Shop Owner)  admin@groomease.com                 Admin123 
Groomer             groomer@groomease.com               Groomer123  
Groomer             groomer2@groomease.com              Groomer123 
Customer            customer@groomease.com              Customer123 

New customers can register from the Register page. Admins can add groomers and other admins from Users.
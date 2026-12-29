
# Internship and Academy Management System (I&AMS)

## About the Project

I&AMS is a full stack web development project developed to manage internship and academy related activities in one platform.

The main purpose of this system is to make the management process easier and reduce manual work. It provides a web-based platform for managing different activities related to internships and academy operations.

## Technologies Used

- ASP.NET Core Web API
- ASP.NET Core MVC
- C#
- Entity Framework Core
- JWT Authentication
- SQL Server
- HTML
- CSS
- JavaScript
- Bootstrap

## Main Features

- User Authentication and Authorization
- JWT Based Authentication
- Internship Management
- Academy Management
- Database Operations
- REST API Integration
- MVC Based User Interface
- Entity Framework Core for Database Management

## Project Setup

Follow these steps to run the project on your local machine.

### 1. Clone the Repository

```bash
git clone YOUR_GITHUB_REPOSITORY_URL
```

### 2. Open the Project

- Open the cloned project folder.
- Open `IAMS.slnx` in Visual Studio.

### 3. Configure the Application

- Create your local `appsettings.json` files using the provided `appsettings.example.json` files.
- Add your SQL Server connection string.
- Add your JWT secret key.
- Make sure SQL Server is running.

### 4. Update the Database

```bash
dotnet ef database update
```

### 5. Run the Project

Run both API and Web projects.

## Configuration

For security reasons, actual `appsettings.json` files are not included in this repository because they contain sensitive information.

Example configuration files are provided for reference.

You need to create your own local `appsettings.json` files before running the application.

## Database

This project uses Microsoft SQL Server as the database and Entity Framework Core for database operations.

## Authentication

JWT (JSON Web Token) is used for authentication and authorization to provide secure access to the application.

## Developer

Developed as a Full Stack Web Development Project.

**Project Name:** Internship and Academy Management System (I&AMS)

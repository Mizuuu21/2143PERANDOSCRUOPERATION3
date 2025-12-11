# Student Management System - 2143PERANDOS

## ASP.NET MVC CRUD Application with Entity Framework and MS SQL

### ? System Features
- ? Log-In System with Session Management
- ? Dashboard with Statistics
- ? Student CRUD Operations
- ? Course CRUD Operations
- ? Reports:
  - All Students List
  - Students Per Course
  - Birthday Celebrants Per Month
  - Percentage of Students Per Course (Chart)
  - Gender Distribution (Chart)

### ?? Database Tables
The following tables have been created:
- `2143PERANDOSSTUDENT` - Student information
- `2143PERANDOSCOURSE` - Course information
- `2143PERANDOSUSER` - User authentication

### ?? Getting Started

#### Prerequisites
- .NET 8 SDK
- SQL Server LocalDB or SQL Server
- Visual Studio 2022 or VS Code

#### Database Setup
1. The database has already been created and migrated successfully
2. Database name: `2143PERANDOSDB`
3. Connection string is in `appsettings.json`

#### Adding Sample Data
To add sample data for testing:

1. Open SQL Server Management Studio (SSMS) or use Visual Studio's SQL Server Object Explorer
2. Connect to `(localdb)\mssqllocaldb`
3. Find the database `2143PERANDOSDB`
4. Run the script from `SeedData.sql` file

OR use the following SQL directly:

```sql
-- Insert a test user for login
INSERT INTO [2143PERANDOSUSER] (FNAME, LNAME, MNAME, PASSWORD)
VALUES ('John', 'Doe', 'M', 'password123');

-- Insert sample courses
INSERT INTO [2143PERANDOSCOURSE] (DESCRIPTION)
VALUES 
('Bachelor of Science in Computer Science'),
('Bachelor of Science in Information Technology'),
('Bachelor of Science in Business Administration'),
('Bachelor of Arts in Psychology'),
('Bachelor of Science in Engineering');
```

#### Running the Application
1. Open the solution in Visual Studio
2. Press F5 or click Run
3. The application will open in your browser
4. Use the following credentials to login:
   - **First Name:** John
   - **Last Name:** Doe
   - **Password:** password123

### ?? Project Structure

```
2143PERANDOSCRUOPERATION3/
??? Controllers/
?   ??? _2143PERANDOSLOGIN.cs (Login Controller)
?   ??? _2143PERANDOSDASHBOARD.cs (Dashboard Controller)
?   ??? _2143PERANDOSSTUDENTCONTROLLER.cs (Student CRUD)
?   ??? _2143PERANDOSCOURSECONTROLLER.cs (Course CRUD)
?   ??? _2143PERANDOSREPORTS.cs (Reports Controller)
??? Models/
?   ??? _2143PERANDOSSTUDENT.cs
?   ??? _2143PERANDOSCOURSE.cs
?   ??? _2143PERANDOSUSER.cs
??? Data/
?   ??? ApplicationDbContext.cs
??? Views/
?   ??? _2143PERANDOSLOGIN/
?   ??? _2143PERANDOSDASHBOARD/
?   ??? _2143PERANDOSSTUDENTCONTROLLER/
?   ??? _2143PERANDOSCOURSECONTROLLER/
?   ??? _2143PERANDOSREPORTS/
??? Program.cs
```

### ?? Features Implemented

#### 1. Login System
- Session-based authentication
- User credentials validation
- Logout functionality

#### 2. Dashboard
- Total Students count
- Total Courses count
- Male/Female student counts
- Quick navigation links

#### 3. Student Management (CRUD)
- Create new students
- View all students
- Edit student information
- Delete students
- Foreign key relationship with courses

#### 4. Course Management (CRUD)
- Create new courses
- View all courses
- Edit course information
- Delete courses

#### 5. Reports
- **All Students:** Complete list of all students
- **Students Per Course:** Filter students by course
- **Birthday Celebrants:** Filter students by birth month
- **Course Statistics:** Pie chart showing student distribution
- **Gender Statistics:** Doughnut chart showing gender distribution

### ?? Technologies Used
- ASP.NET Core MVC 8.0
- Entity Framework Core 8.0
- SQL Server LocalDB
- Bootstrap 5
- Chart.js (for graphs)
- jQuery

### ?? Security Notes
- Passwords are stored as plain text for demonstration purposes
- In production, use proper password hashing (e.g., ASP.NET Core Identity)
- Session management is implemented for authentication

### ?? Notes
- All naming conventions follow the assignment requirements
- Table names use the format: `[STUDENTNUMBER][LASTNAME][TABLENAME]`
- Controller names use the format: `_[STUDENTNUMBER][LASTNAME][CONTROLLERNAME]`
- View names follow similar conventions

### ?? Troubleshooting

If you encounter database connection issues:
1. Check if SQL Server LocalDB is installed
2. Verify the connection string in `appsettings.json`
3. Run migrations again: `dotnet ef database update`

If you need to reset the database:
1. `dotnet ef database drop`
2. `dotnet ef database update`

### ????? Student Information
- Student Number: 2143
- Last Name: PERANDOS
- Project Name: CRUOPERATION3

---
© 2025 Student Management System - 2143PERANDOS





































































































































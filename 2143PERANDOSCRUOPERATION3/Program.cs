using _2143PERANDOSCRUOPERATION3.Data;
using _2143PERANDOSCRUOPERATION3.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Run database seed on startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.Migrate();

        // Seed Users
        if (!context.Users.Any())
        {
            context.Users.Add(new _2143PERANDOSUSER { FNAME = "Christian Jake", LNAME = "Perandos", MNAME = "A", PASSWORD = "password123" });
            context.SaveChanges();
        }

        // Seed Courses
        if (!context.Courses.Any())
        {
            var courses = new[]
            {
                new _2143PERANDOSCOURSE { DESCRIPTION = "Bachelor of Science in Computer Science" },
                new _2143PERANDOSCOURSE { DESCRIPTION = "Bachelor of Science in Information Technology" },
                new _2143PERANDOSCOURSE { DESCRIPTION = "Bachelor of Science in Business Administration" },
                new _2143PERANDOSCOURSE { DESCRIPTION = "Bachelor of Arts in Psychology" },
                new _2143PERANDOSCOURSE { DESCRIPTION = "Bachelor of Science in Engineering" }
            };
            context.Courses.AddRange(courses);
            context.SaveChanges();
        }

        // Seed Students (only if none)
        if (!context.Students.Any())
        {
            var students = new[]
            {
                new _2143PERANDOSSTUDENT { FNAME = "Alice", LNAME = "Smith", MNAME = "B", BDAY = new DateTime(2003,3,15), GENDER = "Female", COURSEID = 1 },
                new _2143PERANDOSSTUDENT { FNAME = "Bob", LNAME = "Johnson", MNAME = "C", BDAY = new DateTime(2002,7,22), GENDER = "Male", COURSEID = 1 },
                new _2143PERANDOSSTUDENT { FNAME = "Charlie", LNAME = "Williams", MNAME = "D", BDAY = new DateTime(2003,11,30), GENDER = "Male", COURSEID = 2 },
                new _2143PERANDOSSTUDENT { FNAME = "Diana", LNAME = "Brown", MNAME = "E", BDAY = new DateTime(2002,5,10), GENDER = "Female", COURSEID = 2 },
                new _2143PERANDOSSTUDENT { FNAME = "Eve", LNAME = "Davis", MNAME = "F", BDAY = new DateTime(2003,1,25), GENDER = "Female", COURSEID = 3 }
            };
            context.Students.AddRange(students);
            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetService<ILogger<Program>>();
        logger?.LogError(ex, "An error occurred seeding the DB.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",












    pattern: "{controller=_2143PERANDOSLOGIN}/{action=Index}/{id?}");

app.Run();

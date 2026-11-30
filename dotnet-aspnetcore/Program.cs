using Hogwarts.Api.Common;
using Hogwarts.Api.Courses;
using Hogwarts.Api.Houses;
using Hogwarts.Api.Students;
using Hogwarts.Api.Teachers;

// Must run before the builder is created so the values are visible to the configuration system.
DotEnv.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDatabase(builder.Configuration);

builder.Services.AddScoped<HouseRepository>();
builder.Services.AddScoped<TeacherRepository>();
builder.Services.AddScoped<StudentRepository>();
builder.Services.AddScoped<CourseRepository>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // OpenAPI document at /openapi/v1.json
}

app.MapHouseEndpoints();
app.MapTeacherEndpoints();
app.MapStudentEndpoints();
app.MapCourseEndpoints();

app.Run();

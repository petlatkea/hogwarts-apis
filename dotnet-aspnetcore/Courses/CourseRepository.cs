using Dapper;
using Hogwarts.Api.Houses;
using Hogwarts.Api.Students;
using Hogwarts.Api.Teachers;
using Npgsql;

namespace Hogwarts.Api.Courses;

public sealed class CourseRepository(NpgsqlDataSource dataSource)
{
    private const string SelectCourse = $"""
        SELECT c.id, c.name, c.school_year,
               t.id, t.name,
               {HouseRepository.Columns}
        FROM course c
        JOIN teacher t ON t.id = c.teacher_id
        JOIN house h   ON h.id = t.house_id
        """;

    private const string SelectEnrolledStudents = $"""
        SELECT cs.course_id, s.id, s.name, s.school_year, {HouseRepository.Columns}
        FROM course_student cs
        JOIN student s ON s.id = cs.student_id
        JOIN house h   ON h.id = s.house_id
        """;

    /// <summary>A student together with the course they are enrolled in (internal row shape only).</summary>
    private sealed record EnrolledStudent : Student
    {
        public long CourseId { get; init; }
    }

    private static Student ToStudent(EnrolledStudent row) => new()
    {
        Id = row.Id,
        Name = row.Name,
        SchoolYear = row.SchoolYear,
        House = row.House,
    };

    /// <summary>Two queries (courses, then all enrollments) instead of one per course.</summary>
    public async Task<IReadOnlyList<Course>> FindAllAsync()
    {
        await using var connection = await dataSource.OpenConnectionAsync();

        var courses = (await QueryCoursesAsync(connection, SelectCourse + " ORDER BY c.id")).ToList();

        var enrolled = await connection.QueryAsync<EnrolledStudent, House, EnrolledStudent>(
            SelectEnrolledStudents + " ORDER BY s.name",
            (student, house) => student with { House = house },
            splitOn: "id");

        var studentsByCourse = enrolled
            .GroupBy(e => e.CourseId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<Student>)g.Select(ToStudent).ToList());

        return courses
            .Select(c => c with { Students = studentsByCourse.GetValueOrDefault(c.Id, []) })
            .ToList();
    }

    public async Task<Course?> FindByIdAsync(long id)
    {
        await using var connection = await dataSource.OpenConnectionAsync();

        var course = (await QueryCoursesAsync(connection, SelectCourse + " WHERE c.id = @Id", new { Id = id }))
            .FirstOrDefault();
        if (course is null)
        {
            return null;
        }

        var enrolled = await connection.QueryAsync<EnrolledStudent, House, EnrolledStudent>(
            SelectEnrolledStudents + " WHERE cs.course_id = @CourseId ORDER BY s.name",
            (student, house) => student with { House = house },
            new { CourseId = id },
            splitOn: "id");

        return course with { Students = enrolled.Select(ToStudent).ToList() };
    }

    private static Task<IEnumerable<Course>> QueryCoursesAsync(
        NpgsqlConnection connection, string sql, object? parameters = null) =>
        connection.QueryAsync<Course, Teacher, House, Course>(
            sql,
            (course, teacher, house) => course with { Teacher = teacher with { House = house } },
            parameters,
            splitOn: "id,id");

    public async Task<bool> ExistsAsync(long id)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        return await connection.ExecuteScalarAsync<bool>(
            "SELECT EXISTS (SELECT 1 FROM course WHERE id = @Id)",
            new { Id = id });
    }

    public async Task<Course> CreateAsync(CourseRequest request)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        var id = await connection.ExecuteScalarAsync<long>(
            """
            INSERT INTO course (name, school_year, teacher_id)
            VALUES (@Name, @SchoolYear, @TeacherId)
            RETURNING id
            """,
            new { request.Name, request.SchoolYear, request.TeacherId });
        return (await FindByIdAsync(id))!;
    }

    /// <returns>The updated course, or null if it does not exist.</returns>
    public async Task<Course?> UpdateAsync(long id, CourseRequest request)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        var rows = await connection.ExecuteAsync(
            """
            UPDATE course
            SET name = @Name, school_year = @SchoolYear, teacher_id = @TeacherId
            WHERE id = @Id
            """,
            new { Id = id, request.Name, request.SchoolYear, request.TeacherId });
        return rows == 0 ? null : await FindByIdAsync(id);
    }

    /// <summary>Enrollments are removed by ON DELETE CASCADE.</summary>
    /// <returns>True if a row was deleted.</returns>
    public async Task<bool> DeleteAsync(long id)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        return await connection.ExecuteAsync("DELETE FROM course WHERE id = @Id", new { Id = id }) > 0;
    }

    /// <summary>Idempotent: enrolling an already-enrolled student is a no-op.</summary>
    public async Task AddStudentAsync(long courseId, long studentId)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        await connection.ExecuteAsync(
            """
            INSERT INTO course_student (course_id, student_id)
            VALUES (@CourseId, @StudentId)
            ON CONFLICT DO NOTHING
            """,
            new { CourseId = courseId, StudentId = studentId });
    }

    /// <returns>True if the student was enrolled and has been removed.</returns>
    public async Task<bool> RemoveStudentAsync(long courseId, long studentId)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        var rows = await connection.ExecuteAsync(
            "DELETE FROM course_student WHERE course_id = @CourseId AND student_id = @StudentId",
            new { CourseId = courseId, StudentId = studentId });
        return rows > 0;
    }
}

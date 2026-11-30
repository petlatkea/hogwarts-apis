using Dapper;
using Hogwarts.Api.Houses;
using Npgsql;

namespace Hogwarts.Api.Students;

public sealed class StudentRepository(NpgsqlDataSource dataSource)
{
    private const string Select = $"""
        SELECT s.id, s.name, s.school_year, {HouseRepository.Columns}
        FROM student s
        JOIN house h ON h.id = s.house_id
        """;

    public async Task<IReadOnlyList<Student>> FindAllAsync()
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        var students = await connection.QueryAsync<Student, House, Student>(
            Select + " ORDER BY s.id",
            (student, house) => student with { House = house },
            splitOn: "id");
        return students.ToList();
    }

    public async Task<Student?> FindByIdAsync(long id)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        var students = await connection.QueryAsync<Student, House, Student>(
            Select + " WHERE s.id = @Id",
            (student, house) => student with { House = house },
            new { Id = id },
            splitOn: "id");
        return students.FirstOrDefault();
    }

    public async Task<bool> ExistsAsync(long id)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        return await connection.ExecuteScalarAsync<bool>(
            "SELECT EXISTS (SELECT 1 FROM student WHERE id = @Id)",
            new { Id = id });
    }

    public async Task<Student> CreateAsync(StudentRequest request)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        var id = await connection.ExecuteScalarAsync<long>(
            """
            INSERT INTO student (name, house_id, school_year)
            VALUES (@Name, @HouseId, @SchoolYear)
            RETURNING id
            """,
            new { request.Name, request.HouseId, request.SchoolYear });
        return (await FindByIdAsync(id))!;
    }

    /// <returns>The updated student, or null if it does not exist.</returns>
    public async Task<Student?> UpdateAsync(long id, StudentRequest request)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        var rows = await connection.ExecuteAsync(
            """
            UPDATE student
            SET name = @Name, house_id = @HouseId, school_year = @SchoolYear
            WHERE id = @Id
            """,
            new { Id = id, request.Name, request.HouseId, request.SchoolYear });
        return rows == 0 ? null : await FindByIdAsync(id);
    }

    /// <returns>True if a row was deleted.</returns>
    public async Task<bool> DeleteAsync(long id)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        return await connection.ExecuteAsync("DELETE FROM student WHERE id = @Id", new { Id = id }) > 0;
    }
}

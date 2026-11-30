package com.example.hogwarts.student;

import java.sql.ResultSet;
import java.sql.SQLException;
import java.util.List;
import java.util.Optional;

import org.springframework.jdbc.core.RowMapper;
import org.springframework.jdbc.core.simple.JdbcClient;
import org.springframework.stereotype.Repository;

import com.example.hogwarts.house.HouseRepository;

@Repository
public class StudentRepository {

    private static final String SELECT = """
            SELECT s.id, s.name, s.school_year, %s
            FROM student s
            JOIN house h ON h.id = s.house_id
            """.formatted(HouseRepository.COLUMNS);

    private static final RowMapper<Student> ROW_MAPPER = (rs, rowNum) -> mapStudent(rs);

    private final JdbcClient jdbc;

    public StudentRepository(JdbcClient jdbc) {
        this.jdbc = jdbc;
    }

    /** Expects the columns produced by {@link #SELECT}; reused by the course repository. */
    public static Student mapStudent(ResultSet rs) throws SQLException {
        return new Student(
                rs.getLong("id"),
                rs.getString("name"),
                HouseRepository.mapHouse(rs),
                rs.getInt("school_year"));
    }

    public List<Student> findAll() {
        return jdbc.sql(SELECT + " ORDER BY s.id")
                .query(ROW_MAPPER)
                .list();
    }

    public Optional<Student> findById(long id) {
        return jdbc.sql(SELECT + " WHERE s.id = :id")
                .param("id", id)
                .query(ROW_MAPPER)
                .optional();
    }

    public boolean existsById(long id) {
        return jdbc.sql("SELECT EXISTS (SELECT 1 FROM student WHERE id = :id)")
                .param("id", id)
                .query(Boolean.class)
                .single();
    }

    /** @return the generated id */
    public long insert(StudentRequest request) {
        return jdbc.sql("""
                        INSERT INTO student (name, house_id, school_year)
                        VALUES (:name, :houseId, :schoolYear)
                        RETURNING id
                        """)
                .param("name", request.name())
                .param("houseId", request.houseId())
                .param("schoolYear", request.schoolYear())
                .query(Long.class)
                .single();
    }

    /** @return number of rows updated (0 if the student does not exist) */
    public int update(long id, StudentRequest request) {
        return jdbc.sql("""
                        UPDATE student
                        SET name = :name, house_id = :houseId, school_year = :schoolYear
                        WHERE id = :id
                        """)
                .param("id", id)
                .param("name", request.name())
                .param("houseId", request.houseId())
                .param("schoolYear", request.schoolYear())
                .update();
    }

    /** @return number of rows deleted (0 if the student does not exist) */
    public int deleteById(long id) {
        return jdbc.sql("DELETE FROM student WHERE id = :id")
                .param("id", id)
                .update();
    }
}

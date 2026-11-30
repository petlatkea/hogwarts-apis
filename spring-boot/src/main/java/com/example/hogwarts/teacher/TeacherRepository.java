package com.example.hogwarts.teacher;

import java.sql.ResultSet;
import java.sql.SQLException;
import java.util.List;
import java.util.Optional;

import org.springframework.jdbc.core.RowMapper;
import org.springframework.jdbc.core.simple.JdbcClient;
import org.springframework.stereotype.Repository;

import com.example.hogwarts.house.HouseRepository;

@Repository
public class TeacherRepository {

    private static final String SELECT = """
            SELECT t.id, t.name, %s
            FROM teacher t
            JOIN house h ON h.id = t.house_id
            """.formatted(HouseRepository.COLUMNS);

    private static final RowMapper<Teacher> ROW_MAPPER = (rs, rowNum) -> mapTeacher(rs);

    private final JdbcClient jdbc;

    public TeacherRepository(JdbcClient jdbc) {
        this.jdbc = jdbc;
    }

    private static Teacher mapTeacher(ResultSet rs) throws SQLException {
        return new Teacher(rs.getLong("id"), rs.getString("name"), HouseRepository.mapHouse(rs));
    }

    public List<Teacher> findAll() {
        return jdbc.sql(SELECT + " ORDER BY t.id")
                .query(ROW_MAPPER)
                .list();
    }

    public Optional<Teacher> findById(long id) {
        return jdbc.sql(SELECT + " WHERE t.id = :id")
                .param("id", id)
                .query(ROW_MAPPER)
                .optional();
    }

    public boolean existsById(long id) {
        return jdbc.sql("SELECT EXISTS (SELECT 1 FROM teacher WHERE id = :id)")
                .param("id", id)
                .query(Boolean.class)
                .single();
    }

    /** @return the generated id */
    public long insert(TeacherRequest request) {
        return jdbc.sql("""
                        INSERT INTO teacher (name, house_id)
                        VALUES (:name, :houseId)
                        RETURNING id
                        """)
                .param("name", request.name())
                .param("houseId", request.houseId())
                .query(Long.class)
                .single();
    }

    /** @return number of rows updated (0 if the teacher does not exist) */
    public int update(long id, TeacherRequest request) {
        return jdbc.sql("""
                        UPDATE teacher
                        SET name = :name, house_id = :houseId
                        WHERE id = :id
                        """)
                .param("id", id)
                .param("name", request.name())
                .param("houseId", request.houseId())
                .update();
    }

    /** @return number of rows deleted (0 if the teacher does not exist) */
    public int deleteById(long id) {
        return jdbc.sql("DELETE FROM teacher WHERE id = :id")
                .param("id", id)
                .update();
    }
}

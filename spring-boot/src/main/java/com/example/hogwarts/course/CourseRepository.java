package com.example.hogwarts.course;

import static java.util.stream.Collectors.groupingBy;
import static java.util.stream.Collectors.mapping;
import static java.util.stream.Collectors.toList;

import java.util.List;
import java.util.Map;
import java.util.Optional;

import org.springframework.jdbc.core.RowMapper;
import org.springframework.jdbc.core.simple.JdbcClient;
import org.springframework.stereotype.Repository;

import com.example.hogwarts.house.HouseRepository;
import com.example.hogwarts.student.Student;
import com.example.hogwarts.student.StudentRepository;
import com.example.hogwarts.teacher.Teacher;

@Repository
public class CourseRepository {

    private static final String SELECT_COURSE = """
            SELECT c.id, c.name, c.school_year,
                   t.id AS teacher_id, t.name AS teacher_name,
                   %s
            FROM course c
            JOIN teacher t ON t.id = c.teacher_id
            JOIN house h   ON h.id = t.house_id
            """.formatted(HouseRepository.COLUMNS);

    private static final String SELECT_ENROLLED_STUDENTS = """
            SELECT cs.course_id, s.id, s.name, s.school_year, %s
            FROM course_student cs
            JOIN student s ON s.id = cs.student_id
            JOIN house h   ON h.id = s.house_id
            """.formatted(HouseRepository.COLUMNS);

    /** Maps a course row; students are filled in afterwards. */
    private static final RowMapper<Course> COURSE_MAPPER = (rs, rowNum) -> {
        Teacher teacher = new Teacher(
                rs.getLong("teacher_id"),
                rs.getString("teacher_name"),
                HouseRepository.mapHouse(rs));
        return new Course(rs.getLong("id"), rs.getString("name"), rs.getInt("school_year"), teacher, List.of());
    };

    private record Enrollment(long courseId, Student student) {
    }

    private static final RowMapper<Enrollment> ENROLLMENT_MAPPER = (rs, rowNum) ->
            new Enrollment(rs.getLong("course_id"), StudentRepository.mapStudent(rs));

    private final JdbcClient jdbc;

    public CourseRepository(JdbcClient jdbc) {
        this.jdbc = jdbc;
    }

    /** Two queries (courses, then all enrollments) instead of one per course. */
    public List<Course> findAll() {
        List<Course> courses = jdbc.sql(SELECT_COURSE + " ORDER BY c.id")
                .query(COURSE_MAPPER)
                .list();

        Map<Long, List<Student>> studentsByCourse = jdbc.sql(SELECT_ENROLLED_STUDENTS + " ORDER BY s.name")
                .query(ENROLLMENT_MAPPER)
                .list()
                .stream()
                .collect(groupingBy(Enrollment::courseId, mapping(Enrollment::student, toList())));

        return courses.stream()
                .map(c -> c.withStudents(studentsByCourse.getOrDefault(c.id(), List.of())))
                .toList();
    }

    public Optional<Course> findById(long id) {
        return jdbc.sql(SELECT_COURSE + " WHERE c.id = :id")
                .param("id", id)
                .query(COURSE_MAPPER)
                .optional()
                .map(course -> course.withStudents(findStudentsByCourseId(id)));
    }

    private List<Student> findStudentsByCourseId(long courseId) {
        return jdbc.sql(SELECT_ENROLLED_STUDENTS + " WHERE cs.course_id = :courseId ORDER BY s.name")
                .param("courseId", courseId)
                .query(ENROLLMENT_MAPPER)
                .list()
                .stream()
                .map(Enrollment::student)
                .toList();
    }

    public boolean existsById(long id) {
        return jdbc.sql("SELECT EXISTS (SELECT 1 FROM course WHERE id = :id)")
                .param("id", id)
                .query(Boolean.class)
                .single();
    }

    /** @return the generated id */
    public long insert(CourseRequest request) {
        return jdbc.sql("""
                        INSERT INTO course (name, school_year, teacher_id)
                        VALUES (:name, :schoolYear, :teacherId)
                        RETURNING id
                        """)
                .param("name", request.name())
                .param("schoolYear", request.schoolYear())
                .param("teacherId", request.teacherId())
                .query(Long.class)
                .single();
    }

    /** @return number of rows updated (0 if the course does not exist) */
    public int update(long id, CourseRequest request) {
        return jdbc.sql("""
                        UPDATE course
                        SET name = :name, school_year = :schoolYear, teacher_id = :teacherId
                        WHERE id = :id
                        """)
                .param("id", id)
                .param("name", request.name())
                .param("schoolYear", request.schoolYear())
                .param("teacherId", request.teacherId())
                .update();
    }

    /** @return number of rows deleted (0 if the course does not exist); enrollments are removed by ON DELETE CASCADE */
    public int deleteById(long id) {
        return jdbc.sql("DELETE FROM course WHERE id = :id")
                .param("id", id)
                .update();
    }

    /** Idempotent: enrolling an already-enrolled student is a no-op. */
    public void addStudent(long courseId, long studentId) {
        jdbc.sql("""
                        INSERT INTO course_student (course_id, student_id)
                        VALUES (:courseId, :studentId)
                        ON CONFLICT DO NOTHING
                        """)
                .param("courseId", courseId)
                .param("studentId", studentId)
                .update();
    }

    /** @return number of rows deleted (0 if the student was not enrolled) */
    public int removeStudent(long courseId, long studentId) {
        return jdbc.sql("DELETE FROM course_student WHERE course_id = :courseId AND student_id = :studentId")
                .param("courseId", courseId)
                .param("studentId", studentId)
                .update();
    }
}

class CourseRepository
  SELECT = <<~SQL.freeze
    SELECT c.id, c.name, c.school_year,
           t.id AS teacher_id, t.name AS teacher_name,
           #{HouseRepository::COLUMNS}
    FROM course c
    JOIN teacher t ON t.id = c.teacher_id
    JOIN house h   ON h.id = t.house_id
  SQL

  SELECT_ENROLLED_STUDENTS = <<~SQL.freeze
    SELECT cs.course_id, s.id, s.name, s.school_year, #{HouseRepository::COLUMNS}
    FROM course_student cs
    JOIN student s ON s.id = cs.student_id
    JOIN house h   ON h.id = s.house_id
  SQL

  class << self
    # Two queries (courses, then all enrollments) instead of one per course.
    def find_all
      courses = Db.select_all("#{SELECT} ORDER BY c.id")

      students_by_course = Db.select_all("#{SELECT_ENROLLED_STUDENTS} ORDER BY s.name")
                             .group_by { |row| row["course_id"] }
                             .transform_values { |rows| rows.map { |row| StudentRepository.to_student(row) } }

      courses.map { |row| to_course(row, students_by_course.fetch(row["id"], [])) }
    end

    def find(id)
      row = Db.select_one("#{SELECT} WHERE c.id = :id", id: id)
      return nil unless row

      students = Db.select_all("#{SELECT_ENROLLED_STUDENTS} WHERE cs.course_id = :id ORDER BY s.name", id: id)
                   .map { |student_row| StudentRepository.to_student(student_row) }

      to_course(row, students)
    end

    def exists?(id)
      !Db.select_one("SELECT 1 AS found FROM course WHERE id = :id", id: id).nil?
    end

    # @param attrs [Hash] :name, :school_year, :teacher_id
    def create(attrs)
      id = Db.select_value(<<~SQL, attrs)
        INSERT INTO course (name, school_year, teacher_id)
        VALUES (:name, :school_year, :teacher_id)
        RETURNING id
      SQL
      find(id)
    end

    # @return [Hash, nil] the updated course, or nil if it does not exist
    def update(id, attrs)
      affected = Db.execute(<<~SQL, attrs.merge(id: id))
        UPDATE course
        SET name = :name, school_year = :school_year, teacher_id = :teacher_id
        WHERE id = :id
      SQL
      affected.zero? ? nil : find(id)
    end

    # Enrollments are removed by ON DELETE CASCADE.
    # @return [Boolean] false if the course does not exist
    def delete(id)
      Db.execute("DELETE FROM course WHERE id = :id", id: id).positive?
    end

    # Idempotent: enrolling an already-enrolled student is a no-op.
    def add_student(course_id, student_id)
      Db.execute(<<~SQL, course_id: course_id, student_id: student_id)
        INSERT INTO course_student (course_id, student_id)
        VALUES (:course_id, :student_id)
        ON CONFLICT DO NOTHING
      SQL
    end

    # @return [Boolean] false if the student was not enrolled
    def remove_student(course_id, student_id)
      Db.execute(
        "DELETE FROM course_student WHERE course_id = :course_id AND student_id = :student_id",
        course_id: course_id, student_id: student_id
      ).positive?
    end

    private

    def to_course(row, students)
      {
        id: row["id"],
        name: row["name"],
        school_year: row["school_year"],
        teacher: {
          id: row["teacher_id"],
          name: row["teacher_name"],
          house: HouseRepository.to_house(row)
        },
        students: students
      }
    end
  end
end

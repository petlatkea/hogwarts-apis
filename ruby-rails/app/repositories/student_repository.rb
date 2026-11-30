class StudentRepository
  SELECT = <<~SQL.freeze
    SELECT s.id, s.name, s.school_year, #{HouseRepository::COLUMNS}
    FROM student s
    JOIN house h ON h.id = s.house_id
  SQL

  class << self
    def find_all
      Db.select_all("#{SELECT} ORDER BY s.id").map { |row| to_student(row) }
    end

    def find(id)
      row = Db.select_one("#{SELECT} WHERE s.id = :id", id: id)
      row && to_student(row)
    end

    def exists?(id)
      !Db.select_one("SELECT 1 AS found FROM student WHERE id = :id", id: id).nil?
    end

    # @param attrs [Hash] :name, :house_id, :school_year
    def create(attrs)
      id = Db.select_value(<<~SQL, attrs)
        INSERT INTO student (name, house_id, school_year)
        VALUES (:name, :house_id, :school_year)
        RETURNING id
      SQL
      find(id)
    end

    # @return [Hash, nil] the updated student, or nil if it does not exist
    def update(id, attrs)
      affected = Db.execute(<<~SQL, attrs.merge(id: id))
        UPDATE student
        SET name = :name, house_id = :house_id, school_year = :school_year
        WHERE id = :id
      SQL
      affected.zero? ? nil : find(id)
    end

    # @return [Boolean] false if the student does not exist
    def delete(id)
      Db.execute("DELETE FROM student WHERE id = :id", id: id).positive?
    end

    # Also used for rows from the course_student join (extra columns are ignored).
    def to_student(row)
      {
        id: row["id"],
        name: row["name"],
        house: HouseRepository.to_house(row),
        school_year: row["school_year"]
      }
    end
  end
end

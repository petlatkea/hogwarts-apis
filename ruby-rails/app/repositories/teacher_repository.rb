class TeacherRepository
  SELECT = <<~SQL.freeze
    SELECT t.id, t.name, #{HouseRepository::COLUMNS}
    FROM teacher t
    JOIN house h ON h.id = t.house_id
  SQL

  class << self
    def find_all
      Db.select_all("#{SELECT} ORDER BY t.id").map { |row| to_teacher(row) }
    end

    def find(id)
      row = Db.select_one("#{SELECT} WHERE t.id = :id", id: id)
      row && to_teacher(row)
    end

    # @param attrs [Hash] :name, :house_id
    def create(attrs)
      id = Db.select_value(<<~SQL, attrs)
        INSERT INTO teacher (name, house_id)
        VALUES (:name, :house_id)
        RETURNING id
      SQL
      find(id)
    end

    # @return [Hash, nil] the updated teacher, or nil if it does not exist
    def update(id, attrs)
      affected = Db.execute(<<~SQL, attrs.merge(id: id))
        UPDATE teacher
        SET name = :name, house_id = :house_id
        WHERE id = :id
      SQL
      affected.zero? ? nil : find(id)
    end

    # @return [Boolean] false if the teacher does not exist
    def delete(id)
      Db.execute("DELETE FROM teacher WHERE id = :id", id: id).positive?
    end

    def to_teacher(row)
      { id: row["id"], name: row["name"], house: HouseRepository.to_house(row) }
    end
  end
end

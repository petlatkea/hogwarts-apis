class HouseRepository
  # Column list with aliases, reusable by queries that join the house table (alias "h").
  COLUMNS = "h.id AS house_id, h.name AS house_name, h.founder, h.color1, h.color2".freeze

  class << self
    def find_all
      Db.select_all("SELECT #{COLUMNS} FROM house h ORDER BY h.id").map { |row| to_house(row) }
    end

    def find(id)
      row = Db.select_one("SELECT #{COLUMNS} FROM house h WHERE h.id = :id", id: id)
      row && to_house(row)
    end

    # Expects the columns listed in COLUMNS.
    def to_house(row)
      {
        id: row["house_id"],
        name: row["house_name"],
        founder: row["founder"],
        color1: row["color1"],
        color2: row["color2"]
      }
    end
  end
end

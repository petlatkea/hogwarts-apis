package com.example.hogwarts.house;

import java.sql.ResultSet;
import java.sql.SQLException;
import java.util.List;
import java.util.Optional;

import org.springframework.jdbc.core.RowMapper;
import org.springframework.jdbc.core.simple.JdbcClient;
import org.springframework.stereotype.Repository;

@Repository
public class HouseRepository {

    /** Column list with aliases, reusable by other repositories that join the house table (alias "h"). */
    public static final String COLUMNS =
            "h.id AS house_id, h.name AS house_name, h.founder, h.color1, h.color2";

    private static final RowMapper<House> ROW_MAPPER = (rs, rowNum) -> mapHouse(rs);

    private final JdbcClient jdbc;

    public HouseRepository(JdbcClient jdbc) {
        this.jdbc = jdbc;
    }

    public static House mapHouse(ResultSet rs) throws SQLException {
        return new House(
                rs.getLong("house_id"),
                rs.getString("house_name"),
                rs.getString("founder"),
                rs.getString("color1"),
                rs.getString("color2"));
    }

    public List<House> findAll() {
        return jdbc.sql("SELECT " + COLUMNS + " FROM house h ORDER BY h.id")
                .query(ROW_MAPPER)
                .list();
    }

    public Optional<House> findById(long id) {
        return jdbc.sql("SELECT " + COLUMNS + " FROM house h WHERE h.id = :id")
                .param("id", id)
                .query(ROW_MAPPER)
                .optional();
    }
}

from typing import Any

from psycopg import AsyncConnection

from app.exceptions import NotFoundError

# Column list with aliases, reusable by queries that join the house table (alias "h").
COLUMNS = "h.id AS house_id, h.name AS house_name, h.founder, h.color1, h.color2"


def to_house(row: dict[str, Any]) -> dict[str, Any]:
    return {
        "id": row["house_id"],
        "name": row["house_name"],
        "founder": row["founder"],
        "color1": row["color1"],
        "color2": row["color2"],
    }


async def find_all(conn: AsyncConnection) -> list[dict[str, Any]]:
    cur = await conn.execute(f"SELECT {COLUMNS} FROM house h ORDER BY h.id")
    return [to_house(row) for row in await cur.fetchall()]


async def get(conn: AsyncConnection, house_id: int) -> dict[str, Any]:
    cur = await conn.execute(f"SELECT {COLUMNS} FROM house h WHERE h.id = %(id)s", {"id": house_id})
    row = await cur.fetchone()
    if row is None:
        raise NotFoundError(f"House with id {house_id} not found")
    return to_house(row)

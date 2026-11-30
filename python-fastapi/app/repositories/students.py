from typing import Any

from psycopg import AsyncConnection

from app.exceptions import NotFoundError
from app.repositories import houses
from app.schemas.student import StudentIn

_SELECT = f"""
    SELECT s.id, s.name, s.school_year, {houses.COLUMNS}
    FROM student s
    JOIN house h ON h.id = s.house_id
"""


def to_student(row: dict[str, Any]) -> dict[str, Any]:
    """Expects the columns produced by _SELECT; reused by the course repository."""
    return {
        "id": row["id"],
        "name": row["name"],
        "house": houses.to_house(row),
        "school_year": row["school_year"],
    }


async def find_all(conn: AsyncConnection) -> list[dict[str, Any]]:
    cur = await conn.execute(_SELECT + " ORDER BY s.id")
    return [to_student(row) for row in await cur.fetchall()]


async def get(conn: AsyncConnection, student_id: int) -> dict[str, Any]:
    cur = await conn.execute(_SELECT + " WHERE s.id = %(id)s", {"id": student_id})
    row = await cur.fetchone()
    if row is None:
        raise NotFoundError(f"Student with id {student_id} not found")
    return to_student(row)


async def exists(conn: AsyncConnection, student_id: int) -> bool:
    cur = await conn.execute(
        "SELECT EXISTS (SELECT 1 FROM student WHERE id = %(id)s) AS found", {"id": student_id}
    )
    return (await cur.fetchone())["found"]


async def create(conn: AsyncConnection, data: StudentIn) -> dict[str, Any]:
    async with conn.transaction():
        cur = await conn.execute(
            """
            INSERT INTO student (name, house_id, school_year)
            VALUES (%(name)s, %(house_id)s, %(school_year)s)
            RETURNING id
            """,
            {"name": data.name, "house_id": data.house_id, "school_year": data.school_year},
        )
        row = await cur.fetchone()
        return await get(conn, row["id"])


async def update(conn: AsyncConnection, student_id: int, data: StudentIn) -> dict[str, Any]:
    async with conn.transaction():
        cur = await conn.execute(
            """
            UPDATE student
            SET name = %(name)s, house_id = %(house_id)s, school_year = %(school_year)s
            WHERE id = %(id)s
            """,
            {
                "id": student_id,
                "name": data.name,
                "house_id": data.house_id,
                "school_year": data.school_year,
            },
        )
        if cur.rowcount == 0:
            raise NotFoundError(f"Student with id {student_id} not found")
        return await get(conn, student_id)


async def delete(conn: AsyncConnection, student_id: int) -> None:
    cur = await conn.execute("DELETE FROM student WHERE id = %(id)s", {"id": student_id})
    if cur.rowcount == 0:
        raise NotFoundError(f"Student with id {student_id} not found")

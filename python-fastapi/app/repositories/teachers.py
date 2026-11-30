from typing import Any

from psycopg import AsyncConnection

from app.exceptions import NotFoundError
from app.repositories import houses
from app.schemas.teacher import TeacherIn

_SELECT = f"""
    SELECT t.id, t.name, {houses.COLUMNS}
    FROM teacher t
    JOIN house h ON h.id = t.house_id
"""


def to_teacher(row: dict[str, Any]) -> dict[str, Any]:
    return {"id": row["id"], "name": row["name"], "house": houses.to_house(row)}


async def find_all(conn: AsyncConnection) -> list[dict[str, Any]]:
    cur = await conn.execute(_SELECT + " ORDER BY t.id")
    return [to_teacher(row) for row in await cur.fetchall()]


async def get(conn: AsyncConnection, teacher_id: int) -> dict[str, Any]:
    cur = await conn.execute(_SELECT + " WHERE t.id = %(id)s", {"id": teacher_id})
    row = await cur.fetchone()
    if row is None:
        raise NotFoundError(f"Teacher with id {teacher_id} not found")
    return to_teacher(row)


async def create(conn: AsyncConnection, data: TeacherIn) -> dict[str, Any]:
    async with conn.transaction():
        cur = await conn.execute(
            """
            INSERT INTO teacher (name, house_id)
            VALUES (%(name)s, %(house_id)s)
            RETURNING id
            """,
            {"name": data.name, "house_id": data.house_id},
        )
        row = await cur.fetchone()
        return await get(conn, row["id"])


async def update(conn: AsyncConnection, teacher_id: int, data: TeacherIn) -> dict[str, Any]:
    async with conn.transaction():
        cur = await conn.execute(
            """
            UPDATE teacher
            SET name = %(name)s, house_id = %(house_id)s
            WHERE id = %(id)s
            """,
            {"id": teacher_id, "name": data.name, "house_id": data.house_id},
        )
        if cur.rowcount == 0:
            raise NotFoundError(f"Teacher with id {teacher_id} not found")
        return await get(conn, teacher_id)


async def delete(conn: AsyncConnection, teacher_id: int) -> None:
    cur = await conn.execute("DELETE FROM teacher WHERE id = %(id)s", {"id": teacher_id})
    if cur.rowcount == 0:
        raise NotFoundError(f"Teacher with id {teacher_id} not found")

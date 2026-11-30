from typing import Any

from psycopg import AsyncConnection

from app.exceptions import NotFoundError
from app.repositories import houses, students
from app.schemas.course import CourseIn

_SELECT_COURSE = f"""
    SELECT c.id, c.name, c.school_year,
           t.id AS teacher_id, t.name AS teacher_name,
           {houses.COLUMNS}
    FROM course c
    JOIN teacher t ON t.id = c.teacher_id
    JOIN house h   ON h.id = t.house_id
"""

_SELECT_ENROLLED_STUDENTS = f"""
    SELECT cs.course_id, s.id, s.name, s.school_year, {houses.COLUMNS}
    FROM course_student cs
    JOIN student s ON s.id = cs.student_id
    JOIN house h   ON h.id = s.house_id
"""


def _to_course(row: dict[str, Any], enrolled: list[dict[str, Any]]) -> dict[str, Any]:
    return {
        "id": row["id"],
        "name": row["name"],
        "school_year": row["school_year"],
        "teacher": {
            "id": row["teacher_id"],
            "name": row["teacher_name"],
            "house": houses.to_house(row),
        },
        "students": enrolled,
    }


async def find_all(conn: AsyncConnection) -> list[dict[str, Any]]:
    """Two queries (courses, then all enrollments) instead of one per course."""
    cur = await conn.execute(_SELECT_COURSE + " ORDER BY c.id")
    course_rows = await cur.fetchall()

    cur = await conn.execute(_SELECT_ENROLLED_STUDENTS + " ORDER BY s.name")
    students_by_course: dict[int, list[dict[str, Any]]] = {}
    for row in await cur.fetchall():
        students_by_course.setdefault(row["course_id"], []).append(students.to_student(row))

    return [_to_course(row, students_by_course.get(row["id"], [])) for row in course_rows]


async def get(conn: AsyncConnection, course_id: int) -> dict[str, Any]:
    cur = await conn.execute(_SELECT_COURSE + " WHERE c.id = %(id)s", {"id": course_id})
    row = await cur.fetchone()
    if row is None:
        raise NotFoundError(f"Course with id {course_id} not found")

    cur = await conn.execute(
        _SELECT_ENROLLED_STUDENTS + " WHERE cs.course_id = %(id)s ORDER BY s.name",
        {"id": course_id},
    )
    enrolled = [students.to_student(r) for r in await cur.fetchall()]
    return _to_course(row, enrolled)


async def exists(conn: AsyncConnection, course_id: int) -> bool:
    cur = await conn.execute(
        "SELECT EXISTS (SELECT 1 FROM course WHERE id = %(id)s) AS found", {"id": course_id}
    )
    return (await cur.fetchone())["found"]


async def create(conn: AsyncConnection, data: CourseIn) -> dict[str, Any]:
    async with conn.transaction():
        cur = await conn.execute(
            """
            INSERT INTO course (name, school_year, teacher_id)
            VALUES (%(name)s, %(school_year)s, %(teacher_id)s)
            RETURNING id
            """,
            {"name": data.name, "school_year": data.school_year, "teacher_id": data.teacher_id},
        )
        row = await cur.fetchone()
        return await get(conn, row["id"])


async def update(conn: AsyncConnection, course_id: int, data: CourseIn) -> dict[str, Any]:
    async with conn.transaction():
        cur = await conn.execute(
            """
            UPDATE course
            SET name = %(name)s, school_year = %(school_year)s, teacher_id = %(teacher_id)s
            WHERE id = %(id)s
            """,
            {
                "id": course_id,
                "name": data.name,
                "school_year": data.school_year,
                "teacher_id": data.teacher_id,
            },
        )
        if cur.rowcount == 0:
            raise NotFoundError(f"Course with id {course_id} not found")
        return await get(conn, course_id)


async def delete(conn: AsyncConnection, course_id: int) -> None:
    """Enrollments are removed by ON DELETE CASCADE."""
    cur = await conn.execute("DELETE FROM course WHERE id = %(id)s", {"id": course_id})
    if cur.rowcount == 0:
        raise NotFoundError(f"Course with id {course_id} not found")


async def add_student(conn: AsyncConnection, course_id: int, student_id: int) -> None:
    """Idempotent: enrolling an already-enrolled student is a no-op."""
    async with conn.transaction():
        if not await exists(conn, course_id):
            raise NotFoundError(f"Course with id {course_id} not found")
        if not await students.exists(conn, student_id):
            raise NotFoundError(f"Student with id {student_id} not found")
        await conn.execute(
            """
            INSERT INTO course_student (course_id, student_id)
            VALUES (%(course_id)s, %(student_id)s)
            ON CONFLICT DO NOTHING
            """,
            {"course_id": course_id, "student_id": student_id},
        )


async def remove_student(conn: AsyncConnection, course_id: int, student_id: int) -> None:
    cur = await conn.execute(
        "DELETE FROM course_student WHERE course_id = %(course_id)s AND student_id = %(student_id)s",
        {"course_id": course_id, "student_id": student_id},
    )
    if cur.rowcount == 0:
        raise NotFoundError(f"Student {student_id} is not enrolled in course {course_id}")

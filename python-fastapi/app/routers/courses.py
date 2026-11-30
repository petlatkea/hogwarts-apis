from fastapi import APIRouter, Response, status

from app.dependencies import Conn
from app.repositories import courses
from app.schemas.course import Course, CourseIn

router = APIRouter(prefix="/api/courses", tags=["courses"])


@router.get("", response_model=list[Course])
async def list_courses(conn: Conn):
    return await courses.find_all(conn)


@router.get("/{course_id}", response_model=Course)
async def get_course(course_id: int, conn: Conn):
    return await courses.get(conn, course_id)


@router.post("", response_model=Course, status_code=status.HTTP_201_CREATED)
async def create_course(data: CourseIn, conn: Conn, response: Response):
    created = await courses.create(conn, data)
    response.headers["Location"] = f"/api/courses/{created['id']}"
    return created


@router.put("/{course_id}", response_model=Course)
async def update_course(course_id: int, data: CourseIn, conn: Conn):
    return await courses.update(conn, course_id, data)


@router.delete("/{course_id}", status_code=status.HTTP_204_NO_CONTENT)
async def delete_course(course_id: int, conn: Conn):
    await courses.delete(conn, course_id)


@router.put("/{course_id}/students/{student_id}", status_code=status.HTTP_204_NO_CONTENT)
async def add_student(course_id: int, student_id: int, conn: Conn):
    await courses.add_student(conn, course_id, student_id)


@router.delete("/{course_id}/students/{student_id}", status_code=status.HTTP_204_NO_CONTENT)
async def remove_student(course_id: int, student_id: int, conn: Conn):
    await courses.remove_student(conn, course_id, student_id)

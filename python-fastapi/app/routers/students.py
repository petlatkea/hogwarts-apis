from fastapi import APIRouter, Response, status

from app.dependencies import Conn
from app.repositories import students
from app.schemas.student import Student, StudentIn

router = APIRouter(prefix="/api/students", tags=["students"])


@router.get("", response_model=list[Student])
async def list_students(conn: Conn):
    return await students.find_all(conn)


@router.get("/{student_id}", response_model=Student)
async def get_student(student_id: int, conn: Conn):
    return await students.get(conn, student_id)


@router.post("", response_model=Student, status_code=status.HTTP_201_CREATED)
async def create_student(data: StudentIn, conn: Conn, response: Response):
    created = await students.create(conn, data)
    response.headers["Location"] = f"/api/students/{created['id']}"
    return created


@router.put("/{student_id}", response_model=Student)
async def update_student(student_id: int, data: StudentIn, conn: Conn):
    return await students.update(conn, student_id, data)


@router.delete("/{student_id}", status_code=status.HTTP_204_NO_CONTENT)
async def delete_student(student_id: int, conn: Conn):
    await students.delete(conn, student_id)

from fastapi import APIRouter, Response, status

from app.dependencies import Conn
from app.repositories import teachers
from app.schemas.teacher import Teacher, TeacherIn

router = APIRouter(prefix="/api/teachers", tags=["teachers"])


@router.get("", response_model=list[Teacher])
async def list_teachers(conn: Conn):
    return await teachers.find_all(conn)


@router.get("/{teacher_id}", response_model=Teacher)
async def get_teacher(teacher_id: int, conn: Conn):
    return await teachers.get(conn, teacher_id)


@router.post("", response_model=Teacher, status_code=status.HTTP_201_CREATED)
async def create_teacher(data: TeacherIn, conn: Conn, response: Response):
    created = await teachers.create(conn, data)
    response.headers["Location"] = f"/api/teachers/{created['id']}"
    return created


@router.put("/{teacher_id}", response_model=Teacher)
async def update_teacher(teacher_id: int, data: TeacherIn, conn: Conn):
    return await teachers.update(conn, teacher_id, data)


@router.delete("/{teacher_id}", status_code=status.HTTP_204_NO_CONTENT)
async def delete_teacher(teacher_id: int, conn: Conn):
    await teachers.delete(conn, teacher_id)

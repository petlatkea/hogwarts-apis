from app.schemas.common import CamelModel, NonBlankStr, SchoolYear
from app.schemas.student import Student
from app.schemas.teacher import Teacher


class CourseIn(CamelModel):
    name: NonBlankStr
    school_year: SchoolYear
    teacher_id: int


class Course(CamelModel):
    id: int
    name: str
    school_year: int
    teacher: Teacher
    students: list[Student]

from app.schemas.common import CamelModel, NonBlankStr, SchoolYear
from app.schemas.house import House


class StudentIn(CamelModel):
    name: NonBlankStr
    house_id: int
    school_year: SchoolYear


class Student(CamelModel):
    id: int
    name: str
    house: House
    school_year: int

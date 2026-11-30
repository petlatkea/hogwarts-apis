from app.schemas.common import CamelModel, NonBlankStr
from app.schemas.house import House


class TeacherIn(CamelModel):
    name: NonBlankStr
    house_id: int


class Teacher(CamelModel):
    id: int
    name: str
    house: House

from app.schemas.common import CamelModel


class House(CamelModel):
    id: int
    name: str
    founder: str
    color1: str
    color2: str

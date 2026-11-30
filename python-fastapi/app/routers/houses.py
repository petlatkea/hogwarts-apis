from fastapi import APIRouter

from app.dependencies import Conn
from app.repositories import houses
from app.schemas.house import House

router = APIRouter(prefix="/api/houses", tags=["houses"])


@router.get("", response_model=list[House])
async def list_houses(conn: Conn):
    return await houses.find_all(conn)


@router.get("/{house_id}", response_model=House)
async def get_house(house_id: int, conn: Conn):
    return await houses.get(conn, house_id)

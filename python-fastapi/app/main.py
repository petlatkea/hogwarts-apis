from contextlib import asynccontextmanager

from fastapi import FastAPI

from app.config import get_settings
from app.database import create_pool
from app.exceptions import register_exception_handlers
from app.routers import courses, houses, students, teachers


@asynccontextmanager
async def lifespan(app: FastAPI):
    pool = create_pool(get_settings())
    await pool.open(wait=True, timeout=10)  # fail fast if the database is unreachable
    app.state.pool = pool
    yield
    await pool.close()


app = FastAPI(title="Hogwarts API", version="0.1.0", lifespan=lifespan)
register_exception_handlers(app)

app.include_router(houses.router)
app.include_router(teachers.router)
app.include_router(students.router)
app.include_router(courses.router)

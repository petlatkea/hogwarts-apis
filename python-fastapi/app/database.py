from psycopg.rows import dict_row
from psycopg_pool import AsyncConnectionPool

from app.config import Settings


def create_pool(settings: Settings) -> AsyncConnectionPool:
    """
    Connection pool with autocommit enabled and dict rows.

    Autocommit means single statements commit immediately; multi-statement units of work
    use an explicit `async with conn.transaction():` block in the repositories.
    """
    return AsyncConnectionPool(
        conninfo=settings.db_url,
        kwargs={
            "user": settings.db_user,
            "password": settings.db_password,
            "autocommit": True,
            "row_factory": dict_row,
        },
        min_size=1,
        max_size=10,
        open=False,  # opened explicitly in the app lifespan
    )

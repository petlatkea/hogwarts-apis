from functools import lru_cache
from pathlib import Path

from pydantic_settings import BaseSettings, SettingsConfigDict

PROJECT_DIR = Path(__file__).resolve().parents[1]  # python-fastapi/
REPO_ROOT = PROJECT_DIR.parent                      # repo root, holds the shared .env


class Settings(BaseSettings):
    """
    Reads DB_HOST, DB_PORT, DB_NAME, DB_USER and DB_PASSWORD from the environment or .env files.

    Priority (highest first): real environment variables, <repo root>/.env,
    python-fastapi/.env, defaults below.
    """

    model_config = SettingsConfigDict(
        env_file=(PROJECT_DIR / ".env", REPO_ROOT / ".env"),  # later files win
        env_file_encoding="utf-8",
        extra="ignore",  # the shared .env may contain keys for other backends
    )

    db_host: str = "localhost"
    db_port: int = 5432
    db_name: str = "hogwarts"
    db_user: str = "hogwarts"
    db_password: str = "hogwarts"

    @property
    def db_url(self) -> str:
        """Connection URI without credentials; user and password are passed separately (see database.py)."""
        return f"postgresql://{self.db_host}:{self.db_port}/{self.db_name}"


@lru_cache
def get_settings() -> Settings:
    return Settings()
from http import HTTPStatus

from fastapi import FastAPI, Request
from fastapi.exceptions import RequestValidationError
from fastapi.responses import JSONResponse
from psycopg.errors import ForeignKeyViolation


class NotFoundError(Exception):
    def __init__(self, detail: str):
        super().__init__(detail)
        self.detail = detail


def _problem(request: Request, status: int, detail: str) -> JSONResponse:
    """RFC 9457 problem+json body, same shape as the Spring Boot version."""
    return JSONResponse(
        status_code=status,
        media_type="application/problem+json",
        content={
            "type": "about:blank",
            "title": HTTPStatus(status).phrase,
            "status": status,
            "detail": detail,
            "instance": request.url.path,
        },
    )


def register_exception_handlers(app: FastAPI) -> None:
    @app.exception_handler(NotFoundError)
    async def not_found(request: Request, exc: NotFoundError) -> JSONResponse:
        return _problem(request, 404, exc.detail)

    @app.exception_handler(ForeignKeyViolation)
    async def foreign_key_violation(request: Request, exc: ForeignKeyViolation) -> JSONResponse:
        return _problem(
            request,
            409,
            "The operation violates a database constraint (a referenced entity does not exist, "
            "or the entity is still in use).",
        )

    # FastAPI defaults to 422; the shared API contract says 400 for validation errors.
    @app.exception_handler(RequestValidationError)
    async def validation_error(request: Request, exc: RequestValidationError) -> JSONResponse:
        detail = "; ".join(
            f"{'.'.join(str(part) for part in err['loc'][1:])}: {err['msg']}" for err in exc.errors()
        )
        return _problem(request, 400, detail or "Invalid request")

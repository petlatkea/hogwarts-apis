from typing import Annotated

from pydantic import BaseModel, ConfigDict, Field, StringConstraints
from pydantic.alias_generators import to_camel


class CamelModel(BaseModel):
    """snake_case in Python, camelCase on the wire (schoolYear, houseId, ...)."""

    model_config = ConfigDict(alias_generator=to_camel, populate_by_name=True)


NonBlankStr = Annotated[str, StringConstraints(strip_whitespace=True, min_length=1)]
SchoolYear = Annotated[int, Field(ge=1, le=7)]

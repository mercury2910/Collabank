from pydantic import BaseModel

class LocationResult(BaseModel):
    LocationId: int
    Score: float
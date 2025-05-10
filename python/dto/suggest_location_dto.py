from pydantic import BaseModel

class SuggestLocationDto(BaseModel):
    LocationId: int
    Distance: float
    CompletedRequest: int
    CompletedReqType: int
    AvgTime: float
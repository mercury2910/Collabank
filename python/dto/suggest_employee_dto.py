from pydantic import BaseModel

class SuggestEmployeeDto(BaseModel):
    EmployeeId: int
    RequestExec: int
    CompletedRequest: int
    CompletedReqType: int
    AvgTime: float
from pydantic import BaseModel

class EmployeeResult(BaseModel):
    EmployeeId: int
    Score: float
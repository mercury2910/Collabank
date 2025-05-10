from pydantic import BaseModel
from typing import List, Optional

class PredictRequestDto(BaseModel):
    ClusterId: int
    ReqTypeId: Optional[int] = None
    Year: int
    Months: List[int]

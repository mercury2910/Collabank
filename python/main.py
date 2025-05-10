from typing import List
from fastapi import FastAPI, HTTPException
from fastapi.middleware.cors import CORSMiddleware
from dto.predict_request_dto import PredictRequestDto
from dto.suggest_location_dto import SuggestLocationDto
from dto.suggest_employee_dto import SuggestEmployeeDto
from request_model import request_model_service
from location_model import location_model_service
from employee_model import employee_model_service

app = FastAPI()

# Configure CORS middleware (optional)
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],  # Adjust allowed origins as needed for security
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

@app.exception_handler(Exception)
async def global_exception_handler(request, exc):
    return HTTPException(status_code=500, detail=str(exc))

# Predict request
@app.post("/predict/request")
async def predict(request: PredictRequestDto):
    total_requests = await get_total_predicted_requests(request)
    return {"TotalRequest": total_requests}

async def get_total_predicted_requests(request: PredictRequestDto):
    try:
        return await request_model_service.predict_total_requests(request)
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))
    
# Suggest location
@app.post("/suggest/location")
async def suggest(request: List[SuggestLocationDto]):
    suggest_locations = await get_suggested_locations(request)
    return suggest_locations

async def get_suggested_locations(request: List[SuggestLocationDto]):
    try:
        return await location_model_service.suggest_location(request)
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

# Suggest employee
@app.post("/suggest/employee")
async def suggest(request: List[SuggestEmployeeDto]):
    suggest_employees = await get_suggested_employees(request)
    return suggest_employees

async def get_suggested_employees(request: List[SuggestEmployeeDto]):
    try:
        return await employee_model_service.suggest_employee(request)
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

# Configure OpenAPI and Redoc URLs
app.openapi_url = "/openapi.json"
app.redoc_url = "/redoc"

# Additional OpenAPI metadata (optional)
app.openapi_extra = {
    "info": {
        "title": "Your API Title",
        "description": "Your API Description",
        "version": "1.0"
    },
    "servers": [{"url": "http://localhost:8000", "description": "Local Development Server"}]
}

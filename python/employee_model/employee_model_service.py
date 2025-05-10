import pickle
from typing import List
from dto.employee_result import EmployeeResult
from dto.suggest_employee_dto import SuggestEmployeeDto
import logging

MODEL_PATH = "./employee_model/employee_model.pkl"

# Set up logging
logging.basicConfig(level=logging.INFO)
logger = logging.getLogger(__name__)

# Load the model globally to avoid loading it multiple times
model = None

def load_model():
    global model
    if model is None:
        try:
            with open(MODEL_PATH, 'rb') as pkl_file:
                model = pickle.load(pkl_file)
                logger.info("Model loaded successfully.")
        except Exception as e:
            logger.error(f"Error loading model: {e}")
            raise

async def suggest_employee(suggestions: List[SuggestEmployeeDto]) -> List[EmployeeResult]:
    load_model()  # Load the model if not already loaded
    
    # Extract features from suggestions
    features = [[
        suggestion.RequestExec,
        suggestion.CompletedRequest,
        suggestion.CompletedReqType,
        suggestion.AvgTime
    ] for suggestion in suggestions]

    logger.info(f"Features extracted: {features}")

    # Predict scores
    try:
        predicted_scores = model.predict(features)
        logger.info(f"Predicted scores: {predicted_scores}")
    except Exception as e:
        logger.error(f"Error during prediction: {e}")
        raise

    # Create EmployeeResult objects
    employee_results = [
        EmployeeResult(EmployeeId=suggestion.EmployeeId, Score=score)
        for suggestion, score in zip(suggestions, predicted_scores)
    ]

    return employee_results
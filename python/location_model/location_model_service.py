import pickle
from typing import List
from dto.location_result import LocationResult
from dto.suggest_location_dto import SuggestLocationDto
import logging

MODEL_PATH = "./location_model/location_model.pkl"

# Set up logging
logging.basicConfig(level=logging.INFO)
logger = logging.getLogger(__name__)

def load_model():
    with open(MODEL_PATH, 'rb') as pkl_file:
        return pickle.load(pkl_file)

async def suggest_location(suggestions: List[SuggestLocationDto]) -> List[LocationResult]:
    # Load the model
    model = load_model()
    
    # Extract features from suggestions
    features = [[suggestion.Distance, suggestion.CompletedRequest, suggestion.CompletedReqType, suggestion.AvgTime] for suggestion in suggestions]
    
    logger.info(f"Features extracted: {features}")

    # Predict scores
    try:
        predicted_scores = model.predict(features)
        logger.info(f"Predicted scores: {predicted_scores}")
    except Exception as e:
        logger.error(f"Error during prediction: {e}")
        raise

    # Create LocationResult objects
    location_results = []
    for suggestion, score in zip(suggestions, predicted_scores):
        location_results.append(LocationResult(LocationId=suggestion.LocationId, Score=score))

    return location_results

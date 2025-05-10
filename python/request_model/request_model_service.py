from datetime import datetime
import pickle
from typing import Dict, List, Optional
import pandas as pd

from dto.predict_request_dto import PredictRequestDto

MODEL_PATH = "./request_model/model.pkl"

def load_model():
    with open(MODEL_PATH, 'rb') as pkl_file:
        return pickle.load(pkl_file)
    
async def predict_total_requests(predict_request: PredictRequestDto) -> Dict[int, int]:
    # Load the model
    model = load_model()

    # Load the original data
    train = pd.read_csv('./request_model/train.csv')
    train['date'] = pd.to_datetime(train['date'], format="%Y-%m-%d")

    # Filter the data for the given store and optionally for the item
    if predict_request.ReqTypeId is not None:
        train_filtered = train[(train['store'] == predict_request.ClusterId) & (train['item'] == predict_request.ReqTypeId)]
    else:
        train_filtered = train[train['store'] == predict_request.ClusterId]

    train_filtered.set_index('date', inplace=True)

    total_requests = {}

    for month in predict_request.Months:
        # Generate date range for the month
        start_date = datetime(predict_request.Year, month, 1)
        end_date = datetime(predict_request.Year, month + 1, 1) - pd.Timedelta(days=1) if month != 12 else datetime(predict_request.Year, 12, 31)
        date_range = pd.date_range(start=start_date, end=end_date, freq='D')

        # Forecast requests for the date range
        steps = len(date_range)
        forecast = model.get_forecast(steps=steps)
        forecast_df = forecast.conf_int()
        forecast_df['forecast'] = forecast.predicted_mean

        # Sum the forecasted requests for the month
        month_forecast = forecast_df['forecast'].sum()

        # Round the forecast and add to the total requests dictionary
        total_requests[month] = round(month_forecast)

    return total_requests

from fastapi import FastAPI
from pydantic import BaseModel
from datetime import date
from typing import List, Optional
from collections import defaultdict

app = FastAPI()

class Tx(BaseModel):
    date: date
    amount: float
    category: Optional[str] = None

class ForecastReq(BaseModel):
    schema_version: int = 1
    user_id: str
    horizon_days: int = 30
    transactions: List[Tx]

@app.post("/predict/spend-forecast")
def forecast(req: ForecastReq):
    # Simple baseline: average weekly spend (negative amounts = spend)
    weekly_totals = defaultdict(float)
    for t in req.transactions:
        if t.amount < 0:
            weekly_totals[t.date.isocalendar().week] += -t.amount
    avg_weekly = (sum(weekly_totals.values()) / len(weekly_totals)) if weekly_totals else 0.0
    return {
        "granularity": "weekly",
        "points": [{
            "period_start": str(date.today()),
            "forecast": round(avg_weekly, 2),
            "lower": round(avg_weekly * 0.8, 2),
            "upper": round(avg_weekly * 1.2, 2)
        }],
        "explanations": ["Naive weekly average baseline"],
        "schema_version": 1
    }

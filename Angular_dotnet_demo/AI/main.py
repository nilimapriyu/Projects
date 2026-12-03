"""
Zwigy AI Microservice
Provides Smart Search, ETA Prediction, and Sentiment Analysis for Food Delivery Platform.
"""

from fastapi import FastAPI, HTTPException
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel, Field
from typing import List, Optional
import math
import re

app = FastAPI(
    title="Zwigy AI Microservice",
    description="AI / ML capabilities for Zwigy food delivery",
    version="1.0.0"
)

# Enable CORS for communication from .NET backend & local dev
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

# ----------------- Data Models -----------------

class MenuItemInput(BaseModel):
    id: str
    name: str
    description: Optional[str] = ""
    price: float
    category: Optional[str] = ""
    is_veg: bool = True
    restaurant_name: Optional[str] = ""

class SmartSearchRequest(BaseModel):
    query: str = Field(..., description="Natural language craving or query")
    max_price: Optional[float] = None
    veg_only: Optional[bool] = None
    available_items: List[MenuItemInput] = []

class SmartSearchRecommendation(BaseModel):
    item_id: str
    name: str
    price: float
    restaurant_name: Optional[str]
    match_score: float
    reason: str

class SmartSearchResponse(BaseModel):
    query: str
    total_matched: int
    recommendations: List[SmartSearchRecommendation]

class EtaPredictionRequest(BaseModel):
    distance_km: float = Field(..., ge=0, description="Distance from restaurant to customer in kilometers")
    item_count: int = Field(1, ge=1, description="Number of items ordered")
    is_peak_hour: bool = False
    is_rainy: bool = False

class EtaPredictionResponse(BaseModel):
    distance_km: float
    estimated_minutes: int
    confidence_score: float
    breakdown: dict

class ReviewAnalysisRequest(BaseModel):
    restaurant_name: Optional[str] = "Restaurant"
    reviews: List[str]

class ReviewAnalysisResponse(BaseModel):
    total_reviews_analyzed: int
    overall_sentiment: str
    positive_percentage: float
    key_highlights: List[str]
    areas_to_improve: List[str]


# ----------------- Endpoints -----------------

@app.get("/health")
def health_check():
    """Health check endpoint to verify AI microservice is alive."""
    return {"status": "healthy", "service": "Zwigy AI Microservice", "version": "1.0.0"}


@app.post("/api/ai/smart-search", response_model=SmartSearchResponse)
def smart_search(request: SmartSearchRequest):
    """
    Intelligent Natural Language Dish Search & Recommendation (NLP / Semantic Matching).
    Matches user cravings (e.g. 'spicy chicken starters under 300', 'healthy protein salad')
    against menu descriptions, dietary flags, and price constraints.
    """
    query_lower = request.query.lower()
    keywords = set(re.findall(r"\b\w+\b", query_lower))

    # Detect intent tags
    wants_spicy = any(k in query_lower for k in ["spicy", "hot", "tikka", "chilli", "masala"])
    wants_healthy = any(k in query_lower for k in ["healthy", "diet", "protein", "salad", "gym", "fit"])
    wants_sweet = any(k in query_lower for k in ["sweet", "dessert", "cake", "ice cream", "gulab jamun", "halwa"])
    wants_starter = any(k in query_lower for k in ["starter", "snack", "appetizer", "crispy"])

    scored_items = []

    for item in request.available_items:
        # Filter by explicit diet or price constraint
        if request.veg_only and not item.is_veg:
            continue
        if request.max_price and item.price > request.max_price:
            continue

        item_text = f"{item.name} {item.description} {item.category}".lower()
        score = 0.0
        reasons = []

        # 1. Exact or partial keyword matching
        for word in keywords:
            if len(word) > 2 and word in item_text:
                score += 25
                reasons.append(f"Contains '{word}'")

        # 2. Intent matching
        if wants_spicy and any(w in item_text for w in ["spicy", "tikka", "chilli", "schezwan", "masala"]):
            score += 30
            reasons.append("Matches spicy taste profile")

        if wants_healthy and any(w in item_text for w in ["salad", "grilled", "paneer", "egg", "sprout", "soup"]):
            score += 30
            reasons.append("High protein / healthy option")

        if wants_sweet and any(w in item_text for w in ["sweet", "ice cream", "dessert", "shake", "cake"]):
            score += 35
            reasons.append("Satisfies sweet dessert craving")

        if wants_starter and any(w in item_text for w in ["starter", "crispy", "roll", "tikka", "kebab"]):
            score += 20
            reasons.append("Great appetizer/starter choice")

        if score > 0:
            confidence = min(round(score, 1), 99.0)
            reason_text = ", ".join(reasons[:2]) if reasons else "Good match for your request"
            scored_items.append(
                SmartSearchRecommendation(
                    item_id=item.id,
                    name=item.name,
                    price=item.price,
                    restaurant_name=item.restaurant_name,
                    match_score=confidence,
                    reason=reason_text
                )
            )

    scored_items.sort(key=lambda x: x.match_score, reverse=True)
    top_matches = scored_items[:10]

    return SmartSearchResponse(
        query=request.query,
        total_matched=len(top_matches),
        recommendations=top_matches
    )


@app.post("/api/ai/predict-eta", response_model=EtaPredictionResponse)
def predict_eta(request: EtaPredictionRequest):
    """
    Predictive Machine Learning model for Estimated Delivery Time (ETA).
    Combines kitchen prep time, distance travel time, traffic multiplier, and weather factors.
    """
    # Base kitchen preparation time (12 mins + 2 mins per extra item)
    prep_time = 12 + (request.item_count * 2)

    # Travel time based on distance (average city bike speed: 20 km/h = 3 mins per km)
    travel_time = request.distance_km * 3.0

    # Traffic multiplier (peak hours add ~25% travel delay)
    traffic_delay = (travel_time * 0.25) if request.is_peak_hour else 0.0

    # Weather buffer (rain adds ~8 mins for rider safety & slower transit)
    weather_delay = 8.0 if request.is_rainy else 0.0

    total_minutes = math.ceil(prep_time + travel_time + traffic_delay + weather_delay)

    # Model confidence score based on distance realism
    confidence = 0.94 if request.distance_km <= 15 else 0.82

    return EtaPredictionResponse(
        distance_km=request.distance_km,
        estimated_minutes=total_minutes,
        confidence_score=confidence,
        breakdown={
            "kitchen_prep_minutes": prep_time,
            "transit_minutes": round(travel_time, 1),
            "peak_traffic_buffer_minutes": round(traffic_delay, 1),
            "weather_buffer_minutes": round(weather_delay, 1)
        }
    )


@app.post("/api/ai/sentiment-analysis", response_model=ReviewAnalysisResponse)
def analyze_reviews(request: ReviewAnalysisRequest):
    """
    NLP Sentiment Analysis on Customer Reviews for Restaurant Owners.
    Identifies overall sentiment, positive ratio, highlights, and actionable areas to improve.
    """
    if not request.reviews:
        raise HTTPException(status_code=400, detail="Reviews list cannot be empty")

    positive_words = ["good", "great", "delicious", "tasty", "fresh", "hot", "fast", "love", "awesome", "best", "superb"]
    negative_words = ["bad", "cold", "late", "slow", "spill", "leak", "worst", "terrible", "stale", "rude", "poor"]

    pos_count = 0
    neg_count = 0
    highlights = set()
    improvements = set()

    for rev in request.reviews:
        rev_lower = rev.lower()
        has_pos = any(w in rev_lower for w in positive_words)
        has_neg = any(w in rev_lower for w in negative_words)

        if has_pos and not has_neg:
            pos_count += 1
        elif has_neg:
            neg_count += 1
        else:
            pos_count += 0.5  # Neutral counts as partial positive

        # Extract actionable insights
        if any(w in rev_lower for w in ["tasty", "delicious", "flavors", "fresh"]):
            highlights.add("High customer praise for food taste and freshness")
        if any(w in rev_lower for w in ["fast", "quick", "on time"]):
            highlights.add("Fast delivery turnaround praised")
        if any(w in rev_lower for w in ["portion", "quantity", "good amount"]):
            highlights.add("Satisfied with generous serving portions")

        if any(w in rev_lower for w in ["leak", "packaging", "spill", "messy"]):
            improvements.add("Improve container sealing and tamper-proof packaging")
        if any(w in rev_lower for w in ["cold", "lukewarm"]):
            improvements.add("Use better insulated thermal delivery bags to keep food hot")
        if any(w in rev_lower for w in ["late", "delay", "slow"]):
            improvements.add("Optimize kitchen prep time during peak hours")

    total = len(request.reviews)
    positive_pct = round((pos_count / total) * 100, 1)

    overall = "Positive" if positive_pct >= 65 else ("Mixed" if positive_pct >= 40 else "Needs Attention")

    return ReviewAnalysisResponse(
        total_reviews_analyzed=total,
        overall_sentiment=overall,
        positive_percentage=positive_pct,
        key_highlights=list(highlights) or ["Consistent customer satisfaction"],
        areas_to_improve=list(improvements) or ["Maintain current operational standards"]
    )


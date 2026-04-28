# 🚴 Route Difficulty Score

A data-driven cycling analytics application that integrates with the Strava API to evaluate ride difficulty relative to a rider’s historical performance.

---

## 📌 Overview

Route Difficulty Score (RDS) answers a simple but powerful question:

> **How hard was this ride compared to what I usually do?**

The system ingests cycling activities from Strava, computes terrain and effort metrics, builds a user-specific baseline, and generates a normalized difficulty score with percentile ranking.

This is a **cycling-only application** focused on outdoor rides.

---

## 🎯 Core Features (MVP)

- Strava OAuth authentication  
- Activity ingestion (last ~100–200 rides)  
- Metric computation:
  - Distance  
  - Elevation gain  
  - Elevation per mile  
- Difficulty scoring (terrain + load based)  
- Percentile comparison vs user history  
- Dashboard and ride detail view  

---

## 🚀 Tech Stack

### Backend
- .NET 8 Web API  
- Entity Framework Core  
- SQL Server or PostgreSQL  
- Hangfire for background jobs  

### Frontend
- Angular (latest, standalone components)  
- Angular Material  
- Signals-based state management  

### Integrations
- Strava API  

---

## 🏗️ Architecture

### High-Level Flow

User → Strava Auth → Sync Activities → Compute Metrics → Score → Display

---

### Services

- StravaService – Handles Strava API communication  
- ActivityIngestionService – Imports and updates activities  
- RouteAnalysisService – Computes ride metrics  
- UserBaselineService – Builds historical performance model  
- DifficultyScoringService – Calculates difficulty score  

---

## 📊 Data Model (Core Entities)

### User
Stores Strava identity and authentication tokens.

### CyclingActivity
Represents a Strava ride including:
- Distance  
- Elevation  
- Time  
- Power (optional)  
- Heart rate (optional)  

### ActivityStreams
Stores raw stream data:
- GPS coordinates  
- Elevation  
- Distance  
- Power  
- Heart rate  

### ActivityMetrics
Derived metrics used for scoring:
- Elevation per mile  
- Grade distribution  
- Climbing vs descending ratios  

### DifficultyScore
Computed result:
- Overall score  
- Component scores  
- Percentile vs history  
- Classification (Easy → Extreme)  

### UserCyclingBaseline
Aggregated historical norms:
- Median distance  
- Median elevation  
- Median power (if available)  
- Difficulty distribution  

---

## 🧮 Difficulty Scoring (MVP)

The initial scoring model is intentionally simple.

Difficulty Score = Elevation Intensity + Ride Load

### Elevation Intensity

Elevation per mile = elevation_gain / distance

### Load Component

Longer rides increase difficulty regardless of terrain.

### Percentile Calculation

Percentile = (# of rides with lower score) / total rides

---

## 🧠 Design Philosophy

- Start simple and iterate  
- Focus on user-relative insights  
- Keep scoring explainable  
- Avoid premature complexity  

---

## 🧵 Background Jobs

Handled using Hangfire:

- Activity sync from Strava  
- Metric computation  
- Difficulty scoring  
- Baseline recalculation  

---

## 🔌 API Endpoints (Planned)

### Auth
GET /api/auth/strava/login  
GET /api/auth/strava/callback  

### Activities
GET /api/activities  
POST /api/activities/sync  

### Analysis
GET /api/activities/{id}/difficulty  

---

## 🖥️ Frontend (Planned Views)

### Dashboard
- Summary stats  
- Recent rides with scores  

### Ride Detail
- Difficulty score  
- Breakdown (elevation, load)  
- Percentile comparison  

---

## ⚙️ Getting Started

### Prerequisites
- .NET 8 SDK  
- Node.js (LTS)  
- Angular CLI  
- SQL Server or PostgreSQL  

---

### Backend Setup

dotnet restore  
dotnet build  
dotnet run  

---

### Frontend Setup

cd client  
npm install  
ng serve  

---

### Environment Variables

STRAVA_CLIENT_ID=  
STRAVA_CLIENT_SECRET=  
CONNECTION_STRING=  

---

## 🧪 MVP Scope

The initial version will:

- Sync rides from Strava  
- Compute elevation-based metrics  
- Generate a difficulty score  
- Rank rides against user history  

---

## 🚫 Not Included (Yet)

- Weather integration  
- Surface type detection  
- Route planning  
- Machine learning models  
- Segment-level analysis  
- Social features  

---

## 🔮 Future Enhancements

- Weather-aware difficulty adjustments  
- Surface detection (gravel vs road)  
- Power-based effort modeling  
- Fatigue and training load tracking  
- Route planning with difficulty prediction  
- “Why was I slow?” analytics  

---

## 📏 Code Quality Standards

- Clean architecture principles  
- No business logic in controllers  
- Strong typing throughout  
- Unit tests for scoring logic  
- Keep services small and focused  

---

## 🧭 Roadmap

### Phase 1 (MVP)
- Strava integration  
- Activity ingestion  
- Basic scoring  
- Dashboard UI  

### Phase 2
- Grade distribution  
- Power-aware scoring  
- Baseline refinement  

### Phase 3
- Weather integration  
- Route prediction  
- Advanced analytics  

---

## 🧑‍💻 Contribution Guidelines

- Keep PRs small and focused  
- Follow naming conventions  
- Write tests for new logic  
- Avoid features outside MVP scope  

---

## 📄 License

TBD  

---

## 💡 Final Note

This project is designed to answer one question extremely well:

Was this ride easy for me, or was it actually hard?
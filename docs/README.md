# Daily Check-In Tracker: Local Run Guide

## Prerequisites

- .NET SDK 9.x
- Node.js 22.x and npm
- Angular CLI

## Backend (ASP.NET Core API)

1. Open a terminal at `backend/`.
2. Run:

```powershell
dotnet run --project src/DailyCheckinTracker.Api
```

3. API runs at `http://localhost:5154` by default (check terminal output for exact port).

## Frontend (Angular)

1. Open a second terminal at `frontend/`.
2. Run:

```powershell
npm start
```

3. Frontend runs at `http://localhost:4200`.

## Build and Test

### Backend

```powershell
cd backend
dotnet build DailyCheckinTracker.sln
dotnet test tests/DailyCheckinTracker.Api.Tests
```

### Frontend

```powershell
cd frontend
npm run build
```

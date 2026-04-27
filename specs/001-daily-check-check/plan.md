# Implementation Plan: Daily Check-In, Check-Out, and Work Hours Tracking

**Branch**: `001-daily-check-check` | **Date**: 2026-04-27 | **Spec**: `specs/001-daily-check-check/spec.md`
**Input**: Feature specification from `/specs/001-daily-check-check/spec.md`

## Summary

Build a beginner-friendly full-stack web app with an Angular frontend and a .NET Web API backend that lets a user enter a name, check in, check out, and view the calculated daily working hours. The implementation should favor simple request/response contracts, in-memory storage, and clear validation over abstraction-heavy architecture.

## Technical Context

**Language/Version**: C# with .NET SDK 9.0.307 for the backend, TypeScript with Angular CLI 21.2.8 for the frontend  
**Primary Dependencies**: ASP.NET Core Web API, Angular, Angular HttpClient  
**Storage**: In-memory attendance record storage on the backend for the initial version  
**Testing**: xUnit for backend tests, Angular default unit test setup for frontend, plus focused manual end-to-end verification  
**Target Platform**: Local development on Windows, browser-based frontend, self-hosted .NET API  
**Project Type**: Full-stack web application with separate frontend and backend folders  
**Performance Goals**: User actions should return fast enough for interactive local use, with typical request handling under 200 ms in development conditions  
**Constraints**: Keep implementation beginner-friendly, avoid authentication and database complexity, preserve explicit client-server contracts, and support one active daily session per user  
**Scale/Scope**: Demo-scale application for learning and local use, with a small number of users and records in memory

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **Beginner-Friendly First**: Pass. The plan uses a straightforward Angular client and a basic ASP.NET Web API with explicit DTOs and simple service logic.
- **Clear Feature Purpose**: Pass. All planned work maps directly to name entry, check-in, check-out, hours calculation, and validation.
- **Simple Architecture**: Pass. No database, auth, repository pattern, or speculative multi-user infrastructure is included.
- **Readable Client-Server Contracts**: Pass. The API will expose only the attendance actions and record retrieval needed for the feature.
- **Incremental Validation**: Pass. The work can be validated in slices: backend record flow, frontend interaction flow, then full client-server integration.

## Project Structure

### Documentation (this feature)

```text
specs/001-daily-check-check/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
└── tasks.md
```

### Source Code (repository root)

```text
backend/
├── src/
│   ├── DailyCheckinTracker.Api/
│   │   ├── Controllers/
│   │   ├── Models/
│   │   ├── Services/
│   │   └── Program.cs
└── tests/
    └── DailyCheckinTracker.Api.Tests/

frontend/
├── src/
│   ├── app/
│   │   ├── components/
│   │   ├── models/
│   │   ├── services/
│   │   └── app.component.*
└── tests/
```

**Structure Decision**: Use the existing `backend/` and `frontend/` folders as two simple application roots. The backend owns attendance state and calculation rules. The frontend owns a single-page check-in workflow that calls the API through one Angular service.

## Phase 0 Research

- Confirm the simplest scaffold commands for creating an ASP.NET Core Web API in `backend/src` and an Angular app in `frontend`.
- Confirm the minimum API surface needed for this feature: check in, check out, and fetch records.
- Confirm how Angular CLI 21 structures standalone applications so the UI plan matches the generated layout.

## Phase 1 Design

### Data Model

- **AttendanceRecord**
  - `userName`: trimmed display name used as the identifier for the demo flow
  - `workDate`: local calendar date for the record
  - `checkInTime`: timestamp captured at check-in
  - `checkOutTime`: optional timestamp captured at check-out
  - `status`: `Active` or `Completed`
  - `durationMinutes`: optional calculated duration for completed sessions

- **CheckInRequest**
  - `userName`

- **CheckOutRequest**
  - `userName`

- **AttendanceRecordResponse**
  - `userName`
  - `workDate`
  - `checkInTime`
  - `checkOutTime`
  - `durationMinutes`
  - `status`

### API Contract Direction

- `POST /api/attendance/check-in`
  - Accepts `CheckInRequest`
  - Returns the active `AttendanceRecordResponse`
- `POST /api/attendance/check-out`
  - Accepts `CheckOutRequest`
  - Returns the completed `AttendanceRecordResponse`
- `GET /api/attendance`
  - Returns the current list of attendance records for display in the UI

### UI Direction

- One main screen with:
  - name input field
  - Check In button
  - Check Out button
  - validation/error message area
  - simple record list or summary panel showing today's sessions and calculated hours
- Keep styling minimal and readable, with no advanced component library required

## Implementation Strategy

1. Scaffold the backend API project and frontend Angular app in their existing folders.
2. Implement backend models, validation, in-memory storage service, and attendance controller.
3. Add backend tests for core rules: blank name rejection, check-in creation, check-out completion, duplicate active session prevention, and hours calculation.
4. Implement Angular models and a single attendance service that calls the backend API.
5. Build the main Angular UI for name entry, check-in, check-out, and record display.
6. Add frontend validation for blank names and clear error display for backend validation failures.
7. Run focused backend tests and a manual full-flow verification across frontend and backend.

## Validation Plan

- Backend unit/integration checks for attendance state transitions and duration calculation.
- Frontend verification that buttons trigger the correct API calls and surface validation errors clearly.
- Manual happy-path test: enter name, check in, check out, confirm displayed duration.
- Manual negative-path tests: blank name, check-out before check-in, duplicate active check-in.

## Complexity Tracking

No constitution violations are expected for this feature. The design intentionally avoids extra layers, external services, and persistence complexity.

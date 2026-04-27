# Tasks: Daily Check-In, Check-Out, and Work Hours Tracking

**Input**: Design documents from `/specs/001-daily-check-check/`
**Prerequisites**: plan.md (required), spec.md (required for user stories)

**Tests**: Include backend tests and frontend checks for critical behavior from the spec.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Initialize backend and frontend projects in existing folders.

- [ ] T001 Create backend solution and Web API project in `backend/src/DailyCheckinTracker.Api/`
- [ ] T002 Create backend test project in `backend/tests/DailyCheckinTracker.Api.Tests/` and add it to the solution
- [ ] T003 Create Angular app in `frontend/` using Angular CLI defaults
- [ ] T004 [P] Configure backend CORS in `backend/src/DailyCheckinTracker.Api/Program.cs` for local Angular dev URL
- [ ] T005 [P] Add README setup notes in `docs/` for running backend and frontend locally

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Build core domain and API wiring required by all user stories.

**CRITICAL**: No user story work starts before this phase is complete.

- [ ] T006 Create attendance domain models in `backend/src/DailyCheckinTracker.Api/Models/`
- [ ] T007 Create request/response DTOs in `backend/src/DailyCheckinTracker.Api/Models/`
- [ ] T008 Implement in-memory attendance service interface and implementation in `backend/src/DailyCheckinTracker.Api/Services/`
- [ ] T009 [P] Register attendance service in dependency injection in `backend/src/DailyCheckinTracker.Api/Program.cs`
- [ ] T010 [P] Create attendance controller skeleton and routes in `backend/src/DailyCheckinTracker.Api/Controllers/AttendanceController.cs`
- [ ] T011 [P] Create Angular attendance models in `frontend/src/app/models/attendance.models.ts`
- [ ] T012 [P] Create Angular attendance API service in `frontend/src/app/services/attendance.service.ts`

**Checkpoint**: Foundation ready for independent user story delivery.

---

## Phase 3: User Story 1 - Record a check-in and check-out (Priority: P1) MVP

**Goal**: User can enter name, check in, and check out with timestamps recorded.

**Independent Test**: Enter a name, check in, then check out; verify completed record is returned and shown.

### Tests for User Story 1

- [ ] T013 [P] [US1] Add backend tests for valid check-in and check-out flow in `backend/tests/DailyCheckinTracker.Api.Tests/AttendanceServiceTests.cs`
- [ ] T014 [P] [US1] Add backend controller tests for `POST /api/attendance/check-in` and `POST /api/attendance/check-out` in `backend/tests/DailyCheckinTracker.Api.Tests/AttendanceControllerTests.cs`

### Implementation for User Story 1

- [ ] T015 [US1] Implement check-in logic in `backend/src/DailyCheckinTracker.Api/Services/InMemoryAttendanceService.cs`
- [ ] T016 [US1] Implement check-out logic in `backend/src/DailyCheckinTracker.Api/Services/InMemoryAttendanceService.cs`
- [ ] T017 [US1] Implement check-in endpoint in `backend/src/DailyCheckinTracker.Api/Controllers/AttendanceController.cs`
- [ ] T018 [US1] Implement check-out endpoint in `backend/src/DailyCheckinTracker.Api/Controllers/AttendanceController.cs`
- [ ] T019 [US1] Build name input and check-in/check-out actions in `frontend/src/app/app.component.ts`
- [ ] T020 [US1] Build main form UI and button states in `frontend/src/app/app.component.html`
- [ ] T021 [US1] Add basic styling for clarity in `frontend/src/app/app.component.css`

**Checkpoint**: US1 is functional and demoable as an MVP.

---

## Phase 4: User Story 2 - Show daily working hours (Priority: P2)

**Goal**: User sees computed daily duration after check-out.

**Independent Test**: Complete one session and verify duration display matches expected elapsed time.

### Tests for User Story 2

- [ ] T022 [P] [US2] Add backend tests for duration calculation in `backend/tests/DailyCheckinTracker.Api.Tests/AttendanceServiceTests.cs`
- [ ] T023 [P] [US2] Add frontend component test for duration rendering in `frontend/src/app/app.component.spec.ts`

### Implementation for User Story 2

- [ ] T024 [US2] Add duration computation to completed records in `backend/src/DailyCheckinTracker.Api/Services/InMemoryAttendanceService.cs`
- [ ] T025 [US2] Implement records listing endpoint `GET /api/attendance` in `backend/src/DailyCheckinTracker.Api/Controllers/AttendanceController.cs`
- [ ] T026 [US2] Add record-list retrieval method in `frontend/src/app/services/attendance.service.ts`
- [ ] T027 [US2] Render attendance records and duration in `frontend/src/app/app.component.html`
- [ ] T028 [US2] Bind records state and refresh logic in `frontend/src/app/app.component.ts`

**Checkpoint**: US1 and US2 both work independently.

---

## Phase 5: User Story 3 - Prevent invalid actions (Priority: P3)

**Goal**: Invalid actions are blocked with clear feedback.

**Independent Test**: Try blank name, check-out before check-in, and duplicate active check-in; verify clear messages and no inconsistent data.

### Tests for User Story 3

- [ ] T029 [P] [US3] Add backend tests for invalid action scenarios in `backend/tests/DailyCheckinTracker.Api.Tests/AttendanceServiceTests.cs`
- [ ] T030 [P] [US3] Add frontend component tests for validation/error messaging in `frontend/src/app/app.component.spec.ts`

### Implementation for User Story 3

- [ ] T031 [US3] Add server-side validation for blank name and invalid state transitions in `backend/src/DailyCheckinTracker.Api/Services/InMemoryAttendanceService.cs`
- [ ] T032 [US3] Return clear error responses in `backend/src/DailyCheckinTracker.Api/Controllers/AttendanceController.cs`
- [ ] T033 [US3] Add client-side blank-name validation and message handling in `frontend/src/app/app.component.ts`
- [ ] T034 [US3] Add validation and error message presentation in `frontend/src/app/app.component.html`

**Checkpoint**: All user stories are independently functional.

---

## Phase 6: Polish & Cross-Cutting

**Purpose**: Final quality pass across stories.

- [ ] T035 [P] Add quick manual test steps to `specs/001-daily-check-check/quickstart.md`
- [ ] T036 [P] Verify backend and frontend start commands in `docs/`
- [ ] T037 Run backend tests from `backend/tests/` and fix any regressions
- [ ] T038 Run frontend tests/build from `frontend/` and fix any regressions
- [ ] T039 Final cleanup and readability pass across touched files

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1 (Setup)**: Start immediately
- **Phase 2 (Foundational)**: Depends on Phase 1; blocks story implementation
- **Phase 3-5 (User Stories)**: Depend on Phase 2 completion
- **Phase 6 (Polish)**: Depends on completion of selected stories

### User Story Dependencies

- **US1 (P1)**: Can start once foundational work is complete
- **US2 (P2)**: Depends on US1 service/controller basics, but remains independently testable
- **US3 (P3)**: Builds on US1 validation paths and US2 display paths, remains independently testable

### Parallel Opportunities

- T004 and T005 can run in parallel after project scaffolding starts
- T009-T012 can run in parallel once core model/service shell exists
- Test tasks marked [P] can run in parallel with other [P] tasks in the same phase
- Frontend and backend implementation tasks in the same story can run in parallel where file conflicts do not exist

---

## Implementation Strategy

### MVP First (US1)

1. Complete Phase 1 and Phase 2
2. Complete Phase 3 (US1)
3. Validate check-in and check-out flow end-to-end

### Incremental Delivery

1. Add US1 and validate
2. Add US2 and validate duration display
3. Add US3 and validate guardrails
4. Execute polish phase before merge

### Notes

- Keep implementation beginner-friendly and explicit.
- Prefer simple files and clear names over abstraction-heavy patterns.
- Commit after each logical milestone (foundational, US1, US2, US3, polish).

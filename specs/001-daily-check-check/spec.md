# Feature Specification: Daily Check-In, Check-Out, and Work Hours Tracking

**Feature Branch**: `001-daily-check-check`  
**Created**: 2026-04-27  
**Status**: Draft  
**Input**: User description: "Add a simple full-stack daily check-in tracker with user name entry, check in, check out, and daily work hours calculation."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Record a check-in and check-out for one person (Priority: P1)

As a learner using the app, I want to enter my name, check in, and check out so that I can record a complete work session for the day.

**Why this priority**: This is the app's core workflow. Without it, the project does not satisfy its main purpose.

**Independent Test**: Can be fully tested by entering a name, checking in, checking out, and confirming that one completed daily record is shown.

**Acceptance Scenarios**:

1. **Given** the app is open and no active session exists for the entered name, **When** the user enters a name and selects Check In, **Then** the system records the current check-in time and marks that session as active.
2. **Given** an active session exists for the entered name, **When** the user selects Check Out, **Then** the system records the check-out time and marks the session as completed.
3. **Given** a completed session exists, **When** the user views the day's record, **Then** the system shows the entered name, check-in time, and check-out time.

---

### User Story 2 - See daily working hours after check-out (Priority: P2)

As a learner using the app, I want the system to calculate my daily working hours so that I can verify how long I worked.

**Why this priority**: The calculation is a required feature, but it depends on the core session recording flow already working.

**Independent Test**: Can be fully tested by creating a completed session and confirming the app shows the elapsed duration for that same session.

**Acceptance Scenarios**:

1. **Given** a session has both check-in and check-out times, **When** the record is displayed, **Then** the system shows the total worked duration for that day.
2. **Given** a user has only checked in, **When** the record is displayed, **Then** the system does not show a final duration as if the day were complete.

---

### User Story 3 - Prevent invalid actions in a simple way (Priority: P3)

As a learner using the app, I want clear validation for invalid actions so that the app stays easy to understand and does not create confusing records.

**Why this priority**: Basic validation keeps the demo usable and beginner-friendly without adding unnecessary complexity.

**Independent Test**: Can be tested by attempting to check in without a name, checking out before checking in, or trying to check in twice without ending the current session.

**Acceptance Scenarios**:

1. **Given** the name field is empty, **When** the user selects Check In or Check Out, **Then** the system prevents the action and shows a clear validation message.
2. **Given** there is no active session for the entered name, **When** the user selects Check Out, **Then** the system prevents the action and explains that check-in must happen first.
3. **Given** there is already an active session for the entered name, **When** the user selects Check In again, **Then** the system prevents creating a second active session for the same day.

### Edge Cases

- What happens when a user enters leading or trailing spaces in the name field?
- What happens when a user checks in close to midnight and checks out on the next date?
- How does the system handle an attempted check-out when the stored check-in time is missing or invalid?
- How does the system behave after an application restart when simple in-memory storage is used?

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The system MUST allow a user to enter a name before performing check-in or check-out actions.
- **FR-002**: The system MUST create a daily attendance record when a user checks in.
- **FR-003**: The system MUST store the check-in timestamp for the active daily record.
- **FR-004**: The system MUST allow a user with an active daily record to check out.
- **FR-005**: The system MUST store the check-out timestamp on the same daily record created at check-in.
- **FR-006**: The system MUST calculate daily working hours as the difference between check-in and check-out for a completed record.
- **FR-007**: The system MUST display the user's name, check-in time, check-out time, and calculated working hours for completed records.
- **FR-008**: The system MUST prevent check-in when the entered name is blank after trimming whitespace.
- **FR-009**: The system MUST prevent check-out when no active record exists for the entered name.
- **FR-010**: The system MUST prevent creation of more than one active session for the same user on the same day.
- **FR-011**: The system MUST keep the implementation simple and beginner-friendly, avoiding authentication, payroll logic, or advanced workflow rules.
- **FR-012**: The system MUST support a simple storage approach suitable for a demo application, such as in-memory state or lightweight local persistence.

### Key Entities *(include if feature involves data)*

- **Attendance Record**: Represents one user's work session for a day, including user name, work date, check-in time, check-out time, status, and calculated duration.
- **Active Session State**: Represents whether a named user currently has an open session that can be checked out.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A user can complete the full check-in and check-out flow for one day in under 1 minute without developer assistance.
- **SC-002**: The app correctly displays the recorded name, check-in time, and check-out time for 100% of completed demo sessions.
- **SC-003**: The app correctly calculates the working duration for 100% of completed demo sessions in manual verification tests.
- **SC-004**: Invalid actions defined in this spec produce a clear user-visible validation response instead of creating inconsistent records.

## Assumptions

- The first version targets a single learner or demo user flow and does not need authentication.
- A single completed work session per user per day is sufficient for this beginner project.
- Break tracking, overtime rules, payroll, and reporting beyond daily hours are out of scope.
- The backend can use in-memory storage initially, with the understanding that data may reset when the server restarts unless a simple persistence option is added later.

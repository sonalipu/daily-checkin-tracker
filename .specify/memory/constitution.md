# Daily Check-In Tracker Constitution

## Core Principles

### I. Beginner-Friendly First
The project MUST stay simple enough for a learner to read and understand end to end. New code should prefer straightforward control flow, explicit names, and minimal indirection over reusable abstractions that add learning overhead.

### II. Clear Feature Purpose
Every feature MUST support the app's stated purpose: learning full-stack development through a daily check-in tracker. If a change does not directly help with name entry, check-in, check-out, working-hours calculation, or basic client-server communication, it should be treated as out of scope.

### III. Simple Architecture
The default architecture is a basic Angular frontend calling a .NET Web API backend with simple storage. Advanced patterns, distributed components, and unnecessary layering MUST be avoided unless a concrete learning need justifies them.

### IV. Readable Client-Server Contracts
Data exchanged between frontend and backend MUST remain small, explicit, and easy to inspect. Request and response models should mirror the core attendance workflow and avoid premature generalization.

### V. Incremental Validation
Each feature MUST be small enough to verify locally with simple manual checks and focused automated tests where practical. Work should favor independently testable slices so that the app remains usable as each core capability is added.

## Project Constraints

- Backend technology is .NET Web API.
- Frontend technology is Angular.
- Storage should remain simple for the demo, using in-memory state or another lightweight option.
- Authentication, payroll, advanced UI frameworks, complex database design, and multi-user scaling are out of scope for the initial project.

## Development Workflow

- Start from the simplest version of a feature that demonstrates the intended learning outcome.
- Keep APIs and UI behaviors obvious before optimizing structure.
- Prefer plain language in specs, comments, and user-facing messages.
- Validate that each feature has a clear user benefit and does not add speculative complexity.

## Governance

This constitution guides planning, implementation, and review for the project. Any change that adds complexity beyond the beginner-focused scope must be justified in the feature spec before implementation. Out-of-scope features should be deferred rather than partially introduced.

**Version**: 1.0.0 | **Ratified**: 2026-04-27 | **Last Amended**: 2026-04-27

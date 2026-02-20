# INIT: LevelUp v1 (Beginner .NET Learning Build)

## Summary
Build a simple gamified task app in Blazor that helps you learn C#/.NET fundamentals while shipping a usable v1:
- Task CRUD
- Daily calendar history (completed vs failed tasks)
- Solo-Leveling-inspired progression feel (XP math deferred in v1)
- Clean architecture that is beginner-friendly and expandable

This plan targets learning velocity first, then polish.

## Product Scope (Locked)
- In scope:
  - Create/read/update/delete tasks
  - Mark tasks as `Completed` or `Failed`
  - Calendar view with per-day outcome history
  - Basic leveling UI shell with placeholder progression state
- Out of scope (v1):
  - Real XP formula and level progression math
  - Auth/multi-user
  - Cloud sync
  - Notifications/reminders
  - Advanced analytics

## Technical Decisions (Locked)
- UI framework: Existing Blazor Web App (interactive server mode)
- Persistence: `SQLite + EF Core`
- Calendar behavior: Daily history summary (completed/failed counts per day)
- Leveling rules: Placeholder only for now (no final XP system yet)
- Init spec location: `INIT.md` at repo root

## Architecture Plan
1. Presentation layer (Blazor components/pages)
   - `Components/Pages/Dashboard.razor` becomes main System dashboard.
   - `Components/Dashboard/Todo.razor` becomes task list + task actions.
   - Add small focused components later only when needed.

2. Application/domain layer (simple first)
   - Start with plain C# models and a thin service layer.
   - Keep business rules explicit in service methods.
   - Avoid CQRS/mediator patterns in v1 to reduce complexity.

3. Data layer
   - Add EF Core `DbContext` with SQLite provider.
   - Use migrations for schema evolution.
   - One local DB file for easy setup and repeatable learning.

## Public Interfaces / Types to Add
1. Core enums
   - `TaskStatus`: `Pending`, `Completed`, `Failed`

2. Core models/entities
   - `TodoTask`
     - `Id`
     - `Title`
     - `Description` (optional)
     - `DueDate` (optional)
     - `Status`
     - `CreatedAt`
     - `UpdatedAt`
     - `CompletedAt` (optional)
     - `FailedAt` (optional)
     - `Attribute` (required, enum)

     Examples of TaskAttributes:
      Strength → workouts per week

      Agility → skill learning & adaptability

      Vitality → sleep, diet, energy metrics

      Intelligence → study hours & skill acquisition

      Perception → journaling, reflection, social awareness

      Luck → networking & attempts made
   - `DaySummary`
     - `Date`
     - `CompletedCount`
     - `FailedCount`
     - `TotalCount`
   - `PlayerProgress` (placeholder)
     - `Level`
     - `Title`
     - `Xp` (optional/placeholder)
     - `XpToNextLevel` (optional/placeholder)

3. Service contract (initial)
   - `ITaskService`
     - `GetTasks(filter/sort params optional)`
     - `GetTaskById(id)`
     - `CreateTask(input)`
     - `UpdateTask(id, input)`
     - `DeleteTask(id)`
     - `MarkCompleted(id, dateTime)`
     - `MarkFailed(id, dateTime)`
     - `GetDaySummaryRange(startDate, endDate)`

## Data Flow
1. User performs action in Blazor component (create/update/complete/fail).
2. Component calls service method.
3. Service validates rules and updates EF entities.
4. `DbContext.SaveChanges()`.
5. UI reloads task list + day summary and re-renders dashboard widgets.

## UX Plan (Beginner-Friendly)
- Keep one primary dashboard route for daily usage.
- Keep forms minimal:
  - Title required
  - Description optional
  - Due date optional
- Display:
  - Active tasks
  - Completed today count
  - Failed today count
  - Monthly calendar with day markers
  - Placeholder level panel

## Error Handling / Edge Cases
- Empty title should fail validation with clear message.
- Repeated status action should be idempotent-safe.
- Deleting a task should remove it from current and historical counts consistently.
- Store timestamps in UTC and render local date in UI.

## Testing Plan
1. Unit tests
   - Task creation validation
   - Status transitions (`Pending -> Completed`, `Pending -> Failed`)
   - Day summary aggregation logic
   - Idempotency behavior for repeated status updates

2. Integration tests (lightweight)
   - SQLite-backed service test for CRUD lifecycle
   - Calendar summary query across date ranges

3. UI smoke checks (manual for v1)
   - Create/edit/delete task from dashboard
   - Mark complete/fail and verify calendar updates
   - Restart app and confirm data persists

## Acceptance Criteria (v1 Done)
- User can fully CRUD tasks.
- User can mark tasks completed or failed.
- Monthly calendar shows per-day completed/failed counts.
- Data persists across app restarts via SQLite.
- Placeholder leveling panel is visible on dashboard.
- Learning guidance rule: no code solutions by default unless explicitly requested.

## Milestones
1. Foundation
   - Add EF Core + SQLite
   - Create models, `DbContext`, migrations
   - Wire DI services
2. Task CRUD
   - Implement service + UI wiring
   - Add validation and status actions
3. Calendar History
   - Implement day-summary query
   - Render calendar indicators + daily totals
4. Level UI Placeholder
   - Add rank/level display shell
   - Keep progression math as TODO
5. Stabilize
   - Add tests
   - Fix edge cases and basic UX cleanup

## Assumptions and Defaults
- Single-user local app for v1.
- SQLite DB is stored locally.
- No auth required yet.
- Solo-Leveling feel is visual/thematic for now; exact XP formulas are deferred.
- Prefer simple, explicit code over enterprise abstractions for learning.

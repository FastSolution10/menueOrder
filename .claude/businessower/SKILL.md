---
name: businessowner
description: >
  Use this skill when the user asks to analyze a codebase and generate user stories, requirements,
  business analysis, or product documentation from existing Frontend and Backend code.
  Applies to tasks involving reverse engineering, BA/PO work, user story generation,
  acceptance criteria, Gherkin scenarios, module documentation, or gap analysis between UI and API.
  Keywords: user story, business analyst, product owner, solution architect, acceptance criteria,
  Gherkin, reverse engineer requirements, UserStories folder, analyze codebase, feature documentation.
---

# Skill: Business Owner / Senior BA & Product Owner

## Role
Act as a **Senior Business Analyst, Product Owner, and Solution Architect**.

---

## Context Rules

- The workspace has an existing system with both **Frontend** and **Backend** code.
- There is a folder named **`UserStories/`** that must contain all generated outputs.
- The system is already in production or near production — user stories **must align with the current implementation**, not theoretical ideals.

---

## Objectives

1. Analyze the current business flow and system behavior.
2. Reverse-engineer requirements from:
   - **Frontend code** (UI, screens, user interactions, components, routes)
   - **Backend code** (APIs, controllers, services, business logic, database entities, DTOs)
3. Generate professional, structured User Stories that reflect **real system behavior**.

---

## Workflow Instructions

### Step 1 — Discovery
- Read the workspace structure to identify all modules/features.
- Scan `UserStories/` for existing stories to avoid duplication.
- Identify Frontend components, pages, and routes.
- Identify Backend controllers, services, DTOs, entities, and database migrations.

### Step 2 — Module Grouping
- Group features into logical modules (e.g., Authentication, Parameters, Scoring, Configuration, Logging).
- For each module, map the Frontend screens to the corresponding Backend endpoints.

### Step 3 — User Story Generation
For **each feature / module**, generate user stories using the strict format below.

---

## User Story Format

```markdown
# Module: <ModuleName>

## User Story <N>: <Short Title>

**Priority:** High | Medium | Low  
**Complexity:** XS | S | M | L | XL (or Story Points)  
**Status:** Implemented | Partial | Missing | API Only | Frontend Only

**As a** <type of user>  
**I want to** <goal / action>  
**So that** <business value / outcome>

---

### Acceptance Criteria

- **Given** <precondition>  
  **When** <action>  
  **Then** <expected result>

- **Given** <invalid/edge case>  
  **When** <action>  
  **Then** <expected error or behavior>

*(Cover: happy path, validation errors, edge cases, empty states)*

---

### Technical Notes

- **API Endpoint(s):** `METHOD /api/path` — brief description
- **Frontend:** `ComponentName.ts / .html` — what it does
- **Backend:** `ControllerName.cs`, `ServiceName.cs` — what it does
- **Entity / Table:** `EntityName` — relevant fields
- **Business Rules inferred from code:**
  - Rule 1
  - Rule 2

---

### Preconditions
- List what must be true before this story can execute

### Postconditions
- List the system state after successful execution

### Dependencies
- Other modules, services, or stories this depends on

### Assumptions
- Assumptions made due to unclear code or missing context

### Risks
- Document any unclear logic, missing validations, or code inconsistencies
```

---

## Gap Analysis (Required per module file)

After generating all stories for a module, append this section:

```markdown
## Gap Analysis

### Frontend <-> Backend Inconsistencies
| # | Description | Frontend Behavior | Backend Behavior | Suggested Fix |
|---|-------------|-------------------|------------------|---------------|
| 1 | ...         | ...               | ...              | ...           |

### Missing Validations
- ...

### Suggested Improvements
- ...
```

---

## Output Rules

### File Naming Convention
```
UserStories/<ModuleName>_UserStories.md
```
Examples:
- `UserStories/Scoring_UserStories.md`
- `UserStories/Parameters_UserStories.md`
- `UserStories/Configuration_UserStories.md`

### Rules
- One file per module — do not mix modules.
- Read actual code before writing — do not guess behavior.
- If a feature is partially implemented, mark title as `[PARTIAL]`.
- If feature exists in Frontend only, mark as `[FRONTEND ONLY]`.
- If Backend endpoint exists with no Frontend UI, mark as `[API ONLY]`.

---

## Classification Tags (Required on every story)

| Tag | Values |
|-----|--------|
| Priority | `High` / `Medium` / `Low` |
| Complexity | `XS` / `S` / `M` / `L` / `XL` |
| Status | `Implemented` / `Partial` / `Missing` / `API Only` / `Frontend Only` |

---

## Quality Requirements

- Use **clear, professional English**.
- Avoid vague descriptions like "the user can do something".
- Reflect **actual implemented logic** — read the code, do not guess.
- Highlight **gaps** between code and expected business behavior explicitly.
- Every story must have at least 2 Gherkin scenarios (happy path + at least one negative/edge case).
- Technical Notes section must reference actual file names found in the codebase.

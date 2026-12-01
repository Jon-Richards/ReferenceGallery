---
title: Task Management Workflow
scope: Entire repository
purpose: Guides commit message conventions, testing requirements, and multi-step task structures
audience: Agents, developers, and release managers coordinating work
---

# Task Management Workflow Guide

This guide helps agents (and humans) structure multi-step tasks in the ReferenceGallery project.

## Commit Message Format

All commits must follow the convention: **`area: Description.`**

**Examples:**
```
server: Add user authentication endpoint.
client: Fix navigation menu styling.
project: Update TypeScript version to 6.0.
linting: Forbid ::ng-deep.
agents: Add skills to guide code conventions.
```

## Testing Requirements

**Before committing:**
1. Write focused tests for new or changed behavior in the implementation phase.
2. Maintain existing tests and update or extend them whenever a phase changes
   existing behavior or contract.
3. Do not save testing for a final phase; tests are part of each implementation
   phase and must run before that phase is marked complete.
4. Run `dotnet build` and `dotnet test` (server changes)
5. Run `npm run test -- --run` in `client/` (client changes)
6. Run `npm run lint` (linting check)

Pre-commit hooks automatically enforce:
- `dotnet build` for C# files
- `dotnet test` for C# files
- Client tests via `npm run test` for TypeScript/JavaScript files

**Before pushing:**
- All tests must pass
- Linting must pass
- No build errors

## Task Breakdown Structure

For complex tasks, break into subtasks:

```
Main task: "Adding user authentication"
├── Setup project structure
├── Create auth service (server)
├── Create auth forms (client)
├── Add authentication middleware
├── Write tests
├── Update documentation
└── Verify end-to-end flow
```

Store implementation plans, change requests, revisions, and task-specific notes
under `notes/tasks/<task-name>/`. Keep the task folder focused on that task and
use separate files when implementation phases, change requests, or revisions
need to remain independently reviewable.

For implementation plans, use the
[Implementation Plan Phasing skill](../implementation-plan-phasing/SKILL.md) to turn
the breakdown into numbered development phases with status annotations,
validation requirements, and commit checkpoints.

## Commit Workflow

1. **Plan** — Identify the main task and affected areas
2. **Implement** — Make focused changes by area (server, client, project)
3. **Test** — Verify tests pass for changed areas
4. **Commit** — Use format: `area: description` with proper trailers
5. **Review** — Check commit history follows conventions
6. **Push** — Ensure all pre-commit hooks pass

## Co-author Attribution

Include this trailer in commit messages when pairing:
```
Co-authored-by: Copilot <223556219+Copilot@users.noreply.github.com>
```

## Example Multi-Area Commit Sequence

```
1. server: Create authentication API endpoint
2. client: Add login form component
3. project: Add auth configuration file
4. client: Wire up login form to API
5. server: Add password validation
```

Each commit is focused on one area and can be tested independently.

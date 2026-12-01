---
title: Implementation Plan Phasing
scope: Task implementation plans and multi-step development work
purpose: Divides task implementation plans into focused development phases with status annotations and commit checkpoints
audience: Agents and developers creating task plans
---

# Implementation Plan Phasing

## Purpose

Use this skill when converting requirements or an implementation design into a
Markdown plan that another agent or developer will execute. Organize the work
into development phases rather than isolated instructions or a broad task list.

Place task documentation in `notes/tasks/<task-name>/`. The task folder may
contain the implementation plan plus change-request and revision notes. Name
the implementation plan `implementation-plan.md` unless the repository already
uses a more specific plan name.

## Plan Structure

Add an implementation section that explains these rules:

- Each numbered section is a development phase.
- A phase should produce one coherent, reviewable result.
- A phase status uses one of these annotations:
  - **Not started**
  - **In progress**
  - **Complete**
  - **Blocked** (include the blocker in the phase)
- Update the status as work progresses.

Use this format:

```markdown
### Phase 1: Add the configuration model

**Status: Not started**

**Commit checkpoint:** `server: Add fixed-account configuration.`

Implementation details...
```

Place validation and testing at the end of each relevant implementation phase.
Write or update focused tests alongside the implementation, maintain existing
tests, and run them before marking the phase complete. Do not defer testing to
a final phase merely because broad integration coverage is useful. A dedicated
test or final validation phase may supplement phase-level tests for broad
integration, end-to-end, deployment, or manual verification, but it must not be
the only testing performed.

## Phase Boundaries

Create a phase boundary when one of these changes:

- the affected architectural layer
- the public behavior or user-facing flow
- the data/configuration contract
- the removal or replacement of an existing subsystem
- the verification strategy
- the documentation or deployment requirements

Keep a phase self-contained enough to build and test before continuing.
Prefer fewer, meaningful phases over a phase for every small edit.

Good phase boundaries include:

1. Configuration and startup contracts
2. Core service or domain implementation
3. Authentication or authorization integration
4. User-facing components
5. Route protection or navigation
6. Removal of superseded code and account flows
7. Documentation
8. Focused test or integration coverage when a final cross-cutting verification
   phase is needed
9. Final build, test, and manual validation

Do not force phases to match files or commits. A phase may change several
closely coupled files, while one file may span more than one phase if it requires
separate implementation stages.

## Commit Checkpoints

End each phase with a specific commit checkpoint when the repository guidelines
require commits at logical increments.

- Write focused tests that cover the behavior introduced by the phase.
- Maintain existing tests and update any test that is invalidated by the phase.
- Keep testing in the implementation phase; do not postpone it to a later phase.
- Run the tests and relevant build/lint checks before marking the phase
  **Complete**.
- Do not commit a phase until its tests have been written and successfully run.
- If a phase changes behavior but cannot be covered by the available test
  setup, document the manual verification required and run it before committing.
- Provide a suggested commit message using `area: Description.`.
- Commit a completed phase when practical.
- Use multiple commits within a phase only when the work is still logically
  separable and each commit remains reviewable.
- Combine closely coupled phases in one commit only when reviewing or testing
  them separately would provide little value.
- Do not create empty commits for validation-only work.
- Follow the repository's [Task Management Workflow](../task-management-workflow/SKILL.md)
  for testing and co-author requirements.

Example:

```markdown
**Commit checkpoint:** `server: Replace Identity authentication with cookies.`
```

For a validation-only phase, state that only documentation or test fixes should
be committed; otherwise mark the phase complete after validation with no
empty commit.

## Status Progression

When executing a plan:

1. Change the selected phase to **In progress** before implementation.
2. Make the phase changes and write focused tests for the behavior introduced.
3. Run the focused tests and the smallest relevant build/lint checks before
   committing.
4. Update the status to **Blocked** if a blocker prevents completion, and
   document the exact unresolved dependency.
5. Update the status to **Complete** only after implementation, testing, and
   validation succeed.
6. Commit the completed work using the phase checkpoint or a clearer
   repository-standard message.

Do not mark a phase complete before the change is implemented and tested.
If validation discovers an issue, return the phase to **In progress** unless
the work is fully blocked.

## Required Phase Content

Every implementation phase should include:

- a numbered, descriptive heading
- an explicit status annotation
- a commit checkpoint
- the implementation scope
- affected files or components where known
- validation or acceptance criteria
- constraints or removed behavior where relevant

Include final acceptance criteria in a phase that can only be demonstrated
through an integration, browser, deployment, or end-to-end check.

## Avoid

- Checklist sections with no implementation order
- Phases that mix unrelated subsystems
- Status labels that describe intent instead of actual progress
- Commit checkpoints that suggest empty or speculative commits
- Implementation details so broad that a phase could take an indeterminate
  amount of work
- Marking a phase complete based only on code edits without verification

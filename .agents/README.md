# Copilot Agent Skills

This directory contains workflow guides and conventions for Copilot agents working on the ReferenceGallery project.

Each skill is self-contained in `.agents/skills/<skill-name>/SKILL.md`. The
directory name uses lowercase, hyphenated words and matches the skill's
purpose. This README is the discovery index for the skill catalog.

## Available Skills

### Code Conventions

| Skill | Scope | Purpose |
|-------|-------|---------|
| [Overall Code Conventions](./skills/overall-code-conventions/SKILL.md) | Entire repository | Complexity, SOLID principles, naming, documentation standards that apply across all code |
| [C#/.NET Conventions](./skills/csharp-dotnet-conventions/SKILL.md) | `server/` | Server-side code style, formatting, file size limits, and .NET-specific patterns |
| [TypeScript/Angular Conventions](./skills/typescript-angular-conventions/SKILL.md) | `client/` | Client-side code style, formatting, TypeScript configuration, and Angular patterns |

### Workflow Guides

| Skill | Scope | Purpose |
|-------|-------|---------|
| [Task Management Workflow](./skills/task-management-workflow/SKILL.md) | Entire repository | Commit message conventions, testing requirements, task breakdown structure, and multi-step workflows |
| [Implementation Plan Phasing](./skills/implementation-plan-phasing/SKILL.md) | Task plans | Divide implementation plans into focused, status-tracked development phases with commit checkpoints |
| [Agent Skill Authoring](./skills/agent-skill-authoring/SKILL.md) | `.agents/` | Create, index, cross-link, and validate repository agent skills |

## How Agents Use These Skills

1. **Before implementing** — Review the relevant skill(s) for the area you're working on
2. **During implementation** — Follow the conventions and patterns documented
3. **Before committing** — Verify your changes align with the skill guidelines
4. **In commit messages** — Apply the commit format from the Task Management Workflow skill

## For Developers

These skills document the **shared standards** for this project. When contributing:

- Follow the conventions for your area (TypeScript, C#, or general)
- Use the task management workflow for structuring commits
- Run tests before committing (pre-commit hooks enforce this)
- Review the relevant skill if you're unsure about conventions

## Adding New Skills

When creating a new skill:

1. Create `.agents/skills/<skill-name>/SKILL.md` using a lowercase, hyphenated
   directory name
2. Include YAML frontmatter (see template below)
3. Add the skill to the appropriate table above
4. Link to it from the root README's **Contributing Code** section
5. Keep the content focused and actionable

### Frontmatter Template

```yaml
---
title: Skill Title
scope: Area or layer this applies to
purpose: One-sentence description of what this guides
audience: who should use this (agents, developers, reviewers)
---
```

## See Also

- [Main README](../README.md) — Project overview and architecture
- [.pre-commit-config.yaml](../.pre-commit-config.yaml) — Automated checks before commit
- [Task Management Workflow](./skills/task-management-workflow/SKILL.md) — Detailed commit and testing workflow
- [Implementation Plan Phasing](./skills/implementation-plan-phasing/SKILL.md) — Planning implementation work as reviewable phases
- [Agent Skill Authoring](./skills/agent-skill-authoring/SKILL.md) — Adding repository agent skills

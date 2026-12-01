# Reference Gallery

A web based tool for managing artistic references.

## Motivation

This project is a relatively simple application for managing (categorizing,
adding, removing, and viewing) large amounts of artistic references.

> There are plenty of other options that solve this problem, this one is mine.

## Goals

- Provide a web application that enables a human user to manage large amounts
  of artistic references across multiple devices.  These may include but are not
  limited to:
  - Still images
  - Animated Gifs
  - Videos
- It must support both SFW ("safe or work") and NSFW ("not safe for work")
  content.  This means NSFW content must be gated behind appropriate guardrails.
- It must provide appropriate guardrails for work under copyright, e.g. assets
  under license to use as references but not under license for redistribution.
- Provide additional tooling that facilitates using references in a constructive
  manner, e.g. by providing color and composition breakdowns, support for timed
  exercises, etc.

## Architecture

> To aid in keeping a single source of truth, consult the README.md in the
> relevant directory for more detailed information.

### Client

The client side application is built in Angular 22, Tailwind, and a Vite based
build system.

### Server Side App

The server side application is built in .Net 10.

### Storage

SQLite was chosen as a persistent storage solution for its simplicity and
portability.

## Development

### Contributing Code

This project uses **Copilot Agent Skills** to guide code style and workflows. All contributors—human and AI—should follow these standards:

- **Code Conventions**: See [.agents/skills/](./.agents/skills/) for language-specific and project-wide conventions
  - [Overall Code Conventions](./.agents/skills/overall-code-conventions/SKILL.md) — applies to all code
  - [C#/.NET Conventions](./.agents/skills/csharp-dotnet-conventions/SKILL.md) — backend (`server/`)
  - [TypeScript/Angular Conventions](./.agents/skills/typescript-angular-conventions/SKILL.md) — frontend (`client/`)

- **Workflow Guide**: See [Task Management Workflow](./.agents/skills/task-management-workflow/SKILL.md) for:
  - Commit message format (`area: Description`)
  - Testing requirements before commit
  - How to structure multi-step tasks
  - [Implementation Plan Phasing](./.agents/skills/implementation-plan-phasing/SKILL.md) for dividing task plans into status-tracked phases with commit checkpoints
  - [Agent Skill Authoring](./.agents/skills/agent-skill-authoring/SKILL.md) for adding and indexing repository skills

The [.agents/README.md](./.agents/README.md) index lists every skill and its scope.

### Pre-commit Checks

The project uses pre-commit hooks to enforce standards automatically:
- `dotnet build` and `dotnet test` on C# changes
- `npm run test` on TypeScript/JavaScript changes
- Linting checks on file changes

See [.pre-commit-config.yaml](./.pre-commit-config.yaml) for details.

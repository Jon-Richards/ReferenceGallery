---
title: Agent Skill Authoring
scope: The repository's `.agents/` directory
purpose: Defines how to add, index, cross-link, and validate Copilot agent skills
audience: Agents and developers adding repository guidance
---

# Agent Skill Authoring

## Purpose

Use this skill when adding or materially restructuring an agent skill under
`.agents/`. Keep repository guidance focused, discoverable, consistent, and
actionable.

## Before Creating a Skill

1. Check `.agents/README.md` and existing skill directories for overlapping guidance.
2. Search task-management and convention references that may already cover the
   subject.
3. Define one clear purpose, audience, and scope.
4. Choose a descriptive lowercase, hyphenated skill directory name.
5. Do not duplicate a skill merely to cover a small variant or edge case.
   Extend the nearest skill unless the subject has a distinct workflow.

## Skill File Structure

Create each skill in `.agents/skills/<skill-name>/SKILL.md`. The directory name
must use lowercase, hyphenated words and match the skill's purpose.

Use YAML frontmatter exactly at the beginning of the file:

```yaml
---
title: Skill Title
scope: Area or layer this applies to
purpose: One-sentence description of what this guides
audience: Agents, developers, and reviewers who use this guidance
---
```

After the frontmatter:

1. Start with a `#` heading that matches or closely matches `title`.
2. Explain the purpose and when the skill applies.
3. Divide actionable guidance into clear `##` sections.
4. Use examples for commit formats, file layouts, commands, or status values.
5. End with constraints or avoid-list guidance when ambiguity is likely.

Keep the skill concise and operational. Prefer explicit rules and verification
criteria over broad background discussion.

## Naming

- Use `<topic>-<aspect>` directory names when the topic and aspect are distinct.
- Use names such as `testing-strategy`, `api-error-handling`, or
  `implementation-plan-phasing`.
- Use `SKILL.md` as the fixed filename inside the directory.
- Do not use generic names such as `misc`, `guide`, or `notes`.
- Do not add numbering unless the repository or workflow requires a fixed order.

## Register the Skill

A skill is not complete until contributors can discover it without already
knowing its filename.

Update both discovery surfaces:

1. Add a row to the appropriate table in `.agents/README.md`:

```markdown
| [Implementation Plan Phasing](./skills/implementation-plan-phasing/SKILL.md) | Task plans | Divide implementation plans into focused, status-tracked development phases with commit checkpoints |
```

2. Add or update the workflow/conventions summary in the root `README.md`
   under `## Development > ### Contributing Code`.

Add cross-links from a closely related existing skill when it helps agents find
the new guidance during normal workflow. Do not create circular lists that
repeat the entire skill catalog.

## Link Validation

Before finishing:

- Verify every relative Markdown link resolves.
- Verify the skill is listed in `.agents/README.md`.
- Verify the root `README.md` points to the skill or to `.agents/`, and that
  `.agents/` exposes it.
- Preview the skill section headings and table formatting.
- Check the filename and frontmatter title agree.

If the repository has automated Markdown or link checks, run the smallest
relevant check.

## Cross-Skill Integration

When a skill changes an existing repository workflow:

- Link from the existing workflow skill when agents would encounter it there.
- Avoid making the existing skill restate the new skill in full.
- Keep the frontmatter purpose distinct from the nearby skills' purposes.
- Update only discoverability and directly related workflow references.

## Status of Skill Work

Use the repository's normal commit workflow for documentation-only changes.
For a new skill and its discovery updates, one focused commit is usually
appropriate:

```text
agents: Add implementation plan phasing guidance.
```

If the skill introduces or changes executable conventions, update and test
any automation or lint configuration in the same logical increment when
practical.

## Avoid

- Adding a skill file without indexing it
- Registering the same skill in duplicate tables without a clear purpose
- Using absolute repository paths in relative Markdown links
- Repeating a convention across several skills instead of linking to its owner
- Publishing vague guidance with no scope, examples, or verification criteria
- Hiding the skill behind a filename an agent cannot infer from the task

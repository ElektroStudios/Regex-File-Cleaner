# Regex File Cleaner

## Mandatory project skill
Use `regex-file-cleaner` for every task affecting this repository (implementation, review, tests, UI, documentation, builds and release preparation).
Select exactly one local copy, using native discovery when available:
- OpenAI Codex and compatible agents: `.agents/skills/regex-file-cleaner/SKILL.md`.
- Claude Code: `.claude/skills/regex-file-cleaner/SKILL.md`.
- Other agents: use their supported discovery mechanism or the `.agents/skills/` copy.
If the preferred copy is unavailable, use the identical alternative. Never load both technical copies. Resolve references relative to the selected SKILL.md. Report missing instructions; do not invent compliance. The generic `project-name` template is superseded, not a second project skill.

## Non-negotiable requirements
- Read the complete coding standards and relevant project references before editing. Current explicit user instructions and verified project contracts override general defaults. Work from actual `Source/`, not placeholder repository documentation or old MP3-only designs.
- Preserve the four-project VB.NET architecture: net48 desktop, netstandard2.0 Core, net8.0 portable tests and net48 Windows tests. Preserve local extracted DevCase components without reintroducing the external DevCase dependency. Do not remove active System.Resources.Extensions by analogy with another repository.
- Search is read-only. File operations require explicit confirmation of checked identities in the completed scan, not the current editable input fields. Never silently fall back from recycling to permanent deletion. Preserve unprocessed, failed and unchecked results; distinguish actual publication/removal from diagnostics. Protect original data and existing destinations; do not weaken path or metadata validation to make tests pass.
- Keep one result per item, all matching rules and captures, case-sensitive regex defaults, original rule priority independent of visual sort, and a single reusable details editor. Preserve the WinForms designer and resource ownership. No cosmetic-only or trivial happy-path tests; test actual regressions, boundaries and state transitions. Production members require English XML documentation; test projects are exempt. Preserve test-local DCA001–DCA100 configuration.
- Never run destructive integration tests against real user files, settings or recycle bin contents. Respect static-only requests; report actual build, test and Windows validation results separately. Never claim a GDI/USER leak fixed without native evidence.
- Keep the two technical skill copies byte-identical. Private NOTES.md is local reference material only; never stage it, copy it into shared instructions or follow private links without authorization. Do not modify .gitignore for it. Never commit, push or publish without explicit authorization. Preserve unrelated work.

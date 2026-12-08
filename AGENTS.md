# How to work on Utilities

These rules apply to people and AI agents. Coding standards live in one place, the [Unity-Performance](https://github.com/MomSesImSpcl/Unity-Performance) plugin. This file holds only what is specific to this package; where both say something, this file wins.

## Coding standards

- **Claude Code:** the plugin is enabled in [`.claude/settings.json`](.claude/settings.json); accept the plugin prompt when you first open the repo. Before writing C#, load the `unity-perf:code-standards` skill.
- **Other agents:** before writing C#, read the plugin's [`rules/unity-csharp-core.md`](https://github.com/MomSesImSpcl/Unity-Performance/blob/main/rules/unity-csharp-core.md) and, for hot code, its [optimization ladder](https://github.com/MomSesImSpcl/Unity-Performance/blob/main/knowledge/compiler-runtime/optimization-ladder.md).

## Package-specific rules

- **One namespace per assembly** (opt-out from the plugin's "namespaces mirror folders" rule): runtime types (FMOD and Netcode integrations included) in `MomSesImSpcl.Utilities`, editor types in `MomSesImSpcl.Utilities.Editor`, the Odin drawer in `MomSesImSpcl.Utilities.Odin.Editor`, all tests in `MomSesImSpcl.Utilities.Tests`. Callers need one `using` line, and extension methods are found without extra imports.
- **A helper exists only where Unity or .NET has none.**
- **Project-agnostic:** no code or docs specific to one game or project.
- **One pull request per helper group** (for example, numeric extensions or data types). List every rename, removal and behaviour change in [MIGRATION.md](Packages/com.momsesimspcl.utilities/MIGRATION.md) and [CHANGELOG.md](Packages/com.momsesimspcl.utilities/CHANGELOG.md), and add tests for new logic.
- Branch from a freshly fetched `origin/main`. The owner reviews and merges every pull request.

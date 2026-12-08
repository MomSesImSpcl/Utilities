# How to work on Utilities

These rules apply to people and AI agents. Coding standards live in one place, the [Unity-Performance](https://github.com/MomSesImSpcl/Unity-Performance) plugin. This file holds only what is specific to this package; where both say something, this file wins.

## Coding standards

- **Claude Code:** the plugin is enabled in [`.claude/settings.json`](.claude/settings.json); accept the plugin prompt when you first open the repo. Before writing C#, load the `unity-perf:code-standards` skill.
- **Other agents:** before writing C#, read the plugin's [`rules/unity-csharp-core.md`](https://github.com/MomSesImSpcl/Unity-Performance/blob/main/rules/unity-csharp-core.md) and, for hot code, its [optimization ladder](https://github.com/MomSesImSpcl/Unity-Performance/blob/main/knowledge/compiler-runtime/optimization-ladder.md).

## Package-specific rules

- **One namespace per assembly** (opt-out from the plugin's "namespaces mirror folders" rule): runtime types (FMOD and Netcode integrations included) in `MomSesImSpcl.Utilities`, editor types in `MomSesImSpcl.Utilities.Editor`, the Odin drawer in `MomSesImSpcl.Utilities.Odin.Editor`, all tests in `MomSesImSpcl.Utilities.Tests`. Callers need one `using` line, and extension methods are found without extra imports.
- **A helper exists only where Unity or .NET has none.**
- **Project-agnostic:** no code or docs specific to one game or project.
- **One pull request per helper group** (for example, numeric extensions or data types), with tests for new logic. List every rename, removal and behaviour change in [MIGRATION.md](Packages/com.momsesimspcl.utilities/MIGRATION.md).
- **Pull request titles follow [Conventional Commits](https://www.conventionalcommits.org/)**: `feat: …` (new API, minor version), `fix: …` (bug fix, patch version), `feat!: …` or `fix!: …` (breaking change, major version), `docs:`, `test:`, `ci:` or `chore:` (no release). The squash-merged title becomes the [CHANGELOG.md](Packages/com.momsesimspcl.utilities/CHANGELOG.md) line, so write it for users. Do not edit the CHANGELOG or the version in `package.json` by hand.
- **Releases:** the Release workflow keeps one open release pull request. Merging it bumps the version, updates the CHANGELOG, tags `vX.Y.Z` and publishes the GitHub release. Its test check starts only by hand: `gh workflow run tests.yml --ref <release PR branch>`.
- **Tests run in CI** on every pull request (EditMode, Unity version from `ProjectSettings/ProjectVersion.txt`). Pull requests from forks get no Unity license, so their check fails; the owner runs the tests locally before merging. The check needs the repository secrets `UNITY_LICENSE` (the `.ulf` file of a Unity Personal license), `UNITY_EMAIL` and `UNITY_PASSWORD` (that Unity account, without social login or two-factor sign-in); a fork that wants its own CI sets its own.
- **`main` is protected** by a repository ruleset: changes only through a pull request, squash merge only, and the `EditMode tests` check must pass; nobody can bypass it. Auto-merge is on, so `gh pr merge --auto --squash` merges a pull request as soon as its check passes. Agents never change the ruleset, the required checks or these repository settings.
- Branch from a freshly fetched `origin/main`. The owner reviews and merges every pull request.

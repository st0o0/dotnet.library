# ProjectName

GitHub template for NuGet library packages (companion to dotnet.application). Rename `ProjectName` when instantiating.

## Documentation

Anvil (https://anvil.st0o0.net) is binding for all C# in this repository. It is a requirement, not background reading.

- Index of pages: https://anvil.st0o0.net/llms.txt (full text: https://anvil.st0o0.net/llms-full.txt)
- Look conventions and library docs up with the `snotra` MCP tools (`search_docs`, `read_page`, `list_pages`) before fetching URLs; the sources are listed in `.snotra.json`.
- Look up Akka.NET APIs and docs with the `akr` MCP tools (local tool, `dotnet tool restore`; registered in `.mcp.json`) before guessing a signature; relevant when the library touches Akka.NET.
- Read the matching Anvil page before writing or changing code in an area. If the `anvil` Claude Code plugin is installed it hands the page over on the first edit per topic; otherwise read it yourself.
- When delegating C# work to a subagent, state in the prompt that Anvil is binding.

Rules further down in this file override Anvil where they conflict.

## Hard rules

These rules are binding and repeat the most-violated parts of Anvil. They are not the whole of Anvil: read the matching page (snotra `read_page`) before working in an area.

### Always

- Every new enum starts with `Unknown = 0`; every member of a persistence enum has an explicit `int` value that is never changed, reused or reordered.
- Convert between enum types only with an exhaustive `switch` expression whose `_ => throw new ArgumentOutOfRangeException(...)` arm covers `Unknown`; never `(Target)(int)source`.
- Never use `string` for a value from a known finite set and never call `.ToString()` on an enum in a response.
- Never modify `.editorconfig` (no custom style or naming rules, no severity changes), add `<NoWarn>` or `#pragma warning disable`; fix the code. The build stays at 0 warnings; run `dotnet format` after editing `.cs` files.
- Add and remove packages only with `dotnet add package` / `dotnet remove package`, never by editing `.csproj` or `Directory.Packages.props` by hand.
- No `async void`, `.Result` or `.Wait()`; pass a `CancellationToken` through wherever the signature allows one; inject `TimeProvider`, never read `DateTime.Now` / `DateTime.UtcNow`.
- Tests assert the exact value (never only "not null" or "did not throw"), never use `Thread.Sleep` / `Task.Delay`, and pass `TestContext.Current.CancellationToken`.

Details: `/csharp/coding-standards/`, `/csharp/async-patterns/`, `/csharp/type-design/`, `/csharp/enum-conventions/`, `/testing/philosophy/`, `/testing/assertions/`, `/getting-started/project-scaffolding/`.

## Layout

- `src/ProjectName.slnx` — solution (`ProjectName`, `ProjectName.Tests`)
- `src/Directory.Build.props` — net10.0, nullable, `TreatWarningsAsErrors`, NuGet metadata
- `src/Directory.Packages.props` — Central Package Management
- `src/global.json` — SDK pin, Microsoft.Testing.Platform runner
- `.slopwatch/` and `.claude/settings.json` — Slopwatch baseline and edit hook

## Build & test

```bash
dotnet build src/ProjectName.slnx
cd src && dotnet test --solution ProjectName.slnx
```

## Public API

The public API of every packable project is pinned by `Microsoft.CodeAnalysis.PublicApiAnalyzers` (`PackageReference` with `PrivateAssets="all"` in the library `.csproj`; not part of the produced package). `PublicAPI.Shipped.txt` is the released baseline, `PublicAPI.Unshipped.txt` holds changes since the last release; both sit next to the `.csproj` and start with `#nullable enable`.

- A new public member fails the build with RS0016 until it is listed in `PublicAPI.Unshipped.txt`: use the IDE code fix or `dotnet format analyzers <project> --diagnostics RS0016`.
- Removing or changing a shipped member (RS0017) is a breaking change: move its line to `PublicAPI.Unshipped.txt` with the prefix `*REMOVED*`, add the new signature, and commit with `feat!` / `fix!`.
- At release, move the `PublicAPI.Unshipped.txt` entries (without the header) to `PublicAPI.Shipped.txt`, and drop the `*REMOVED*` lines together with the entries they remove.
- A further packable library project needs the same `PackageReference` (`dotnet add <project> package Microsoft.CodeAnalysis.PublicApiAnalyzers`, then set `PrivateAssets="all"`) and its own two files.
- After renaming `ProjectName` the entries must carry the new namespace: the rename replaces `ProjectName` in `PublicAPI.Shipped.txt` too. Replace with a word boundary (`sed -i "s/\bProjectName/MyLib/g"`): a blind replace also breaks `MSBuildProjectName` in `src/Directory.Build.props`. `dotnet format analyzers` cannot repair a stale baseline, it only adds the new names to Unshipped.

## Quality gates

### Slopwatch (LLM anti-cheat)

Every code change is validated by Slopwatch via Claude Code hook (`.claude/settings.json`; manual run: `dotnet tool restore`, then `dotnet slopwatch analyze -d . --fail-on warning`). Strict mode comes from the command line, not from a config file: the hook and CI fail on warnings as well as errors.

- Never disable tests (`Skip=`, `Ignore`, `#if false`)
- Never suppress warnings (`#pragma warning disable`, `SuppressMessage`, `<NoWarn>`)
- Never add empty catch blocks
- Never add `Task.Delay` / `Thread.Sleep` in tests
- Never bypass CPM with inline `Version` attributes

If Slopwatch flags something, fix the underlying issue. Do not update the baseline unless there is a documented, justified reason.

## Plugin Skills — library-specific

These skills are most relevant for NuGet library packages:

### API Design & Compatibility

- Public API surface design → `dotnet-skills:csharp-api-design`
- Nullable reference types → `dotnet-skills:csharp-nullable-reference-types`
- AOT/trimming compatibility → `dotnet-upgrade:dotnet-aot-compat`, `dotnet-skills:aot-trimming`

### NuGet & Publishing

- Central Package Management → `dotnet-nuget:convert-to-cpm`, `dotnet-skills:package-management`
- Trusted publishing (OIDC) → `dotnet-advanced:nuget-trusted-publishing`

### Testing

- Snapshot testing (Verify) → `dotnet-skills:snapshot-testing`
- TestContainers → `dotnet-skills:testcontainers`
- Property-based testing → `dotnet-skills:cscheck`
- Test quality → agent `dotnet-test:test-quality-auditor`

### Template Authoring

If creating a dotnet new template from this library:
- Author → `dotnet-template-engine:template-authoring`
- Validate → `dotnet-template-engine:template-validation`

## Project conventions

- Central Package Management — versions in `Directory.Packages.props`, never inline
- Library dependencies use minimum-version ranges (`[10.0.0,)`) so consumers are not forced to update
- `TreatWarningsAsErrors` is on — fix warnings, don't suppress them
- `.editorconfig` defines style — never modify it to silence warnings
- Packable projects generate XML docs — public APIs need doc comments
- Tests: xUnit v3 (Microsoft.Testing.Platform), Verify for snapshots
- Releases via release-please; Conventional Commits enforced by commitlint
- Single-line commit messages, no body
- The template has no Terp dependency; add `Terp` (with `dotnet add package`) and a Terp source in `.snotra.json` only when the library ships `ISetup<T>` or `IActorRegistration` types. Servus and Servus.Akka are retired: never add them

# ProjectName

GitHub template for NuGet library packages (companion to dotnet.application). Rename `ProjectName` when instantiating.

## Documentation

Anvil is the canonical reference for all conventions, patterns, and architectural decisions:
https://anvil.st0o0.net/llms-full.txt

Before making architectural choices, check the relevant Anvil docs section. When in doubt, Anvil wins.

## Layout

- `src/ProjectName.slnx` — solution (`ProjectName`, `ProjectName.Tests`)
- `src/Directory.Build.props` — net10.0, nullable, `TreatWarningsAsErrors`, NuGet metadata
- `src/Directory.Packages.props` — Central Package Management
- `src/global.json` — SDK pin, Microsoft.Testing.Platform runner

## Build & test

```bash
dotnet build src/ProjectName.slnx
cd src && dotnet test --solution ProjectName.slnx
```

## Quality gates

### Slopwatch (LLM anti-cheat)

Every code change should be validated by Slopwatch (`dotnet slopwatch analyze`). Strict mode: all rules are errors.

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

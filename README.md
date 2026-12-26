# LIGClaw

[한국어](README.ko.md) · **English**

> A local-first Windows AI assistant: a WPF desktop host plus a Node.js sidecar, connected through per-user, versioned JSON-RPC over Named Pipes.

![Status](https://img.shields.io/badge/status-beta%20v0.6.0-orange)
![.NET](https://img.shields.io/badge/.NET-10%20(WPF)-512BD4)
![Node.js](https://img.shields.io/badge/Node.js-24-339933)
![Platform](https://img.shields.io/badge/platform-Windows%2010%2F11-0078D4)

The integrated baseline is **v0.6.0**, a beta rather than a fully validated release: installation, login startup, upgrade and removal on clean Windows accounts with a trusted signing chain remain external release gates, and Windows 10 deployment awaits hardware validation. The [capability audit](docs/WINDOWS_AGENT_CAPABILITY_AUDIT.md) separates implemented, partial, planned and follow-up work.

## Features

- **Resident shell** — single-instance desktop app, tray icon, configurable quick-access shortcut (default `Ctrl + Alt + Space`), opt-in current-user login startup.
- **Conversation** — streaming replies, cancellation, recent history, Markdown; SQLite persistence is owned by Desktop.
- **Model profiles** — named OpenAI-compatible profiles with bounded fallback routing; API keys live in Windows Credential Manager and requests go only to the endpoint you configure.
- **Governed Windows tools** — policy, approval, bounded execution and audit in Desktop: diagnostics, registered apps, windows, scoped files and clipboard, explicit memory, reminders, agent jobs. Arbitrary shell execution and permanent deletion are not exposed as normal tools.
- **MCP** — Streamable HTTP and a bundled stdio sample, with exact-name tool allowlists and Desktop approval for each call.
- **Context and speech** — user-driven screen context, bounded browser/UI Automation, opt-in speech features (limits in the audit).

## Architecture

```mermaid
flowchart LR
  subgraph Desktop["LIGClaw.Desktop (WPF)"]
    UI[UI / tray] --> APP[Application<br/>use cases + ports]
    APP --> DOM[Domain policies]
    APP --> WIN[Windows adapters<br/>tools · SQLite · credentials]
  end
  APP <-- "JSON-RPC over Named Pipes<br/>(contracts/, 4 MiB payload cap)" --> SC["Sidecar (Node.js)<br/>agent runtime + MCP"]
  SC --> LLM[(User-configured model endpoint)]
  SC --> MCP[(MCP servers)]
```

Desktop is the final authority for external effects and persistence; the sidecar owns only the replaceable agent runtime. Contract version/hash mismatches are rejected.

```text
src/LIGClaw.Desktop       WPF composition, orchestration, lifecycle
src/LIGClaw.Application   use cases and ports
src/LIGClaw.Domain        domain policies
src/LIGClaw.Contracts     generated RPC contracts and framing
sidecar                   agent runtime and MCP adapters
contracts                 schema-first RPC and tool definitions
tests                     deterministic contract, policy and adapter tests
```

## Quick start

```powershell
./scripts/verify.ps1   # typecheck, tests, dependency audit, .NET format/build/test
./scripts/run.ps1      # builds the sidecar and opens Desktop
```

Closing the window keeps the app in the tray; use the tray menu to exit. `./scripts/smoke-sidecar.ps1` exercises the real process handshake, heartbeat, restart after a forced sidecar kill, and cleanup when no LIGClaw instance is running.

After changing `contracts/`, run `npm run generate --prefix sidecar` and commit both generated outputs.

## Requirements

- Windows 10 (1809, build 17763 minimum target) or Windows 11
- .NET SDK 10.0.103 or a later patch in that feature band (`global.json`)
- Node.js 24
- PowerShell 7 or Windows PowerShell 5.1

Conversation data: `%LOCALAPPDATA%\LIGClaw\Data\ligclaw.db`. API keys are stored separately in Windows Credential Manager.

## Documentation

[Handoff](docs/HANDOFF.md) · [Implementation plan](docs/IMPLEMENTATION_PLAN.md) · [Design system](docs/DESIGN_SYSTEM.md) · [Architecture decisions](docs/adr/) · [Release hardening plan](docs/C_STAGE_PLAN.md). The unused Dify provider was removed from the model SDK via reproducible local packages; see the [dependency decision](docs/adr/0037-remove-unused-dify-provider.md) and [vendor provenance](sidecar/vendor/README.md).

## License

No license file is present in this repository, so all rights are reserved by the owner by default. Vendored and third-party packages keep their own licenses (see `sidecar/vendor/README.md`).

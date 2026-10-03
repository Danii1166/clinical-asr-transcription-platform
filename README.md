# Clinical ASR Transcription Platform

ASP.NET Core 8 clean-architecture API with an Angular 19 clinical console. Orchestrates multi-provider speech-to-text jobs and produces clinical summaries with evidence offsets mapped back into the transcript.

## Solution layout

```
ClinicalAsr.sln
├── src/
│   ├── ClinicalAsr.Domain          # TranscriptJob, segments, summary, evidence, enums
│   ├── ClinicalAsr.Application     # Ports, use cases, provider selection strategy
│   ├── ClinicalAsr.Infrastructure  # Local ASR adapter, summary service, in-memory store
│   └── ClinicalAsr.Api             # HTTP API on http://localhost:5089
├── tests/ClinicalAsr.UnitTests
└── web/                            # Angular 19 SPA (ng serve :4200)
```

## Capabilities

- **Jobs**: create (filename + provider), list, get
- **Providers**: Deepgram, AssemblyAI, Azure Speech, Mock — selection strategy with configurable fallback
- **Summary**: chief complaint / HPI / assessment / plan with `EvidenceSpan` character offsets
- **Health**: `GET /health`
- **CORS**: Angular dev origins on localhost / 127.0.0.1
- **Problem Details** for 4xx/5xx

## Prerequisites

- .NET SDK 8
- Node.js 20+ (Angular CLI 19)

```bash
export DOTNET_ROOT=$HOME/.dotnet
export PATH=$HOME/.dotnet:$PATH
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export NG_CLI_ANALYTICS=false
```

## Run API

```bash
dotnet run --project src/ClinicalAsr.Api --launch-profile http
```

Swagger: http://localhost:5089/swagger

### Example

```bash
curl -s http://localhost:5089/health
curl -s -X POST http://localhost:5089/api/jobs   -H 'Content-Type: application/json'   -d '{"fileName":"clinic-visit.wav","provider":"Mock"}'
```

## Run Angular UI

```bash
cd web
npm start
```

Open http://localhost:4200 — `environment.apiBaseUrl` is `http://localhost:5089`.

## Build & test

```bash
dotnet build ClinicalAsr.sln
dotnet test ClinicalAsr.sln
cd web && npm run build
```

## Design notes

- Domain entities own job lifecycle transitions (`MarkRunning` / `MarkCompleted` / `MarkFailed`).
- Application use cases (`StartTranscription`, `GetJob`, `ListJobs`, `GenerateSummary`) stay free of ASP.NET and UI concerns.
- Infrastructure includes a local `MockTranscriptionProvider` and `HeuristicSummaryService` for offline runs; vendor clients register as unavailable until credentials are configured.
- Angular console: job rail, timed transcript viewer, summary panel that highlights evidence spans in the source segments.

## Testing

- **xUnit** — `dotnet test` (see `tests/`)
- **Jasmine + Karma** — `cd web && npm run test:ci`

Details: [TESTING.md](./TESTING.md)

## Docker

```bash
docker compose up --build
```

- API: `Dockerfile` (ASP.NET Core 8)
- Web: `Dockerfile.web` (Angular build + nginx)

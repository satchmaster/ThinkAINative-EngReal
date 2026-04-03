# Think AI Native Demo

A minimal monorepo demonstrating a **.NET 8 API**, a **React + TypeScript** web client, and a **WPF** desktop shell. The goal is a clean, compile-ready foundation—not production features.

## Sprints

### Sprint 1 — Foundation

Solution layout, health endpoint, placeholder login UI, and basic WPF window.

### Sprint 2 — Core features

- **Backend:** In-memory demo auth (`InMemoryAuthService`). `POST /api/auth/login` accepts username and password and returns a **fake token** plus basic user info (no database, no real security). CORS enabled for the Vite dev origin.
- **Web:** `Login` page uses local state, calls the login API (via dev proxy to the API), and shows **success or error** from the response.
- **WPF:** Username and password fields with **validation** — empty values show a **warning** `MessageBox` before proceeding.

### Sprint 3 — Integrations & cross-cutting

- **Backend:** `LoggingService` writes timestamped lines to the **console**; injected into **Health** and **Auth** controllers. `HealthCheckService` holds the health payload so controllers stay thin.
- **Web:** `src/api.ts` centralizes **login** and **health** calls, maps errors to a small **`ApiError`** type, and the **Login** page uses it for clearer success/failure handling.
- **WPF:** **Check API health** calls `GET /api/health` on `http://localhost:5000` and shows the JSON in a `MessageBox`, with a simple **error** dialog if the request fails.

## Structure

| Path | Description |
|------|-------------|
| `backend/Api` | ASP.NET Core Web API (.NET 8). `GET /api/health`, `POST /api/auth/login`. |
| `web` | Vite + React + TypeScript SPA. `api.ts` + single `Login` page (no router). |
| `wpf/DemoApp` | WPF app: sign-in validation + **Check API health** (HTTP to the API). |
| `ThinkAINative.sln` | Visual Studio / `dotnet` solution for the .NET projects. |

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/) (for the web app)

## Run the API

```bash
cd backend/Api
dotnet run
```

Health check: `GET http://localhost:5000/api/health` (port may vary; see console output).

Demo login: `POST http://localhost:5000/api/auth/login` with JSON `{ "username": "any", "password": "any" }` — non-empty values return a fake token.

## Run the web app

```bash
cd web
npm install
npm run dev
```

With `npm run dev`, `/api/*` is proxied to the API on port **5000**, so start the API first (or you will see a connection error on login).

## Run the WPF app

Open `ThinkAINative.sln` in Visual Studio and start **DemoApp**, or:

```bash
dotnet run --project wpf/DemoApp/DemoApp.csproj
```

(WPF requires Windows.)

**WPF health button:** start the API on port **5000** first; otherwise the health check shows an error dialog.

## Next steps (out of scope for this demo)

Real authentication, shared API contracts, CI/CD, and deeper integration between clients and the API can be added incrementally.

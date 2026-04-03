# Think AI Native Demo

A minimal monorepo demonstrating a **.NET 8 API**, a **React + TypeScript** web client, and a **WPF** desktop shell. The goal is a clean, compile-ready foundation—not production features.

## Structure

| Path | Description |
|------|-------------|
| `backend/Api` | ASP.NET Core Web API (.NET 8). Controllers + `GET /api/health`. |
| `web` | Vite + React + TypeScript SPA. Single `Login` page (no router). |
| `wpf/DemoApp` | WPF desktop app (`net8.0-windows`) with a simple main window. |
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

## Run the web app

```bash
cd web
npm install
npm run dev
```

## Run the WPF app

Open `ThinkAINative.sln` in Visual Studio and start **DemoApp**, or:

```bash
dotnet run --project wpf/DemoApp/DemoApp.csproj
```

(WPF requires Windows.)

## Next steps (out of scope for this demo)

Authentication, shared contracts, CI/CD, and deeper integration between clients and the API can be added incrementally.

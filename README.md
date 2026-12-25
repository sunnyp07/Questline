# Questline

A quest log for real life. Turn everyday tasks into quests, finish them to earn XP, and level up to 100.

It also has an MCP server, so you can tell Claude "I just got back from the gym" and it finds the quest, completes it, and awards the XP.

![Dashboard](docs/dashboard.png)

## Features

- Create, edit, complete, and delete quests with custom XP rewards
- Leveling with a rising XP curve and a level cap
- Dashboard with level progress, active quests, and recent completions
- Accounts with register, login, and sign out, where each user only sees their own quests
- An MCP server that lets Claude read and update your quest log

## Using it with Claude

![Completing a quest with Claude](docs/claude-demo.gif)

| Tool | What it does |
|---|---|
| `get_player` | Gets your level and XP |
| `list_quests` | Lists your quests |
| `create_quest` | Adds a new quest |
| `complete_quest` | Completes a quest and awards its XP |

## Tech stack

| Part | Built with |
|---|---|
| Frontend | Angular 21, TypeScript, signals |
| API | ASP.NET Core (.NET 10), ASP.NET Core Identity |
| Database | PostgreSQL, Entity Framework Core |
| AI integration | Model Context Protocol C# SDK |
| Tests | MSTest |
| DevOps | Docker Compose, GitHub Actions |

## How it works

```mermaid
flowchart LR
    A[Angular app] -->|HTTP + login cookie| B[ASP.NET Core API]
    C[Claude] -->|MCP over stdio| D[MCP server]
    B --> E[QuestService]
    D --> E
    E --> F[(PostgreSQL)]
```

The API and the MCP server share the same `QuestService`, so the rules are the same whether a quest is completed in the browser or by Claude.

### Design decisions

- **Cookie login instead of tokens in `localStorage`.** The cookie is `HttpOnly`, so scripts on the page can't read it. A proxy keeps the app and API on one origin, using Angular's dev server in development and nginx in Docker.
- **XP is the source of truth.** Total XP decides the level. Both change through a single method, `AddExperience`, so they can't drift apart.
- **Quests are always looked up by quest ID and user ID.** Asking for someone else's quest returns a 404, the same as one that doesn't exist.
- **The MCP server runs locally over stdio.** It isn't exposed to the network, and it acts as the one account set in its configuration.

## Running it locally

### With Docker

You only need [Docker](https://www.docker.com/products/docker-desktop/). From the project root:

```powershell
docker compose up --build
```

Open http://localhost:8080 and create an account.

### Without Docker

You need the .NET 10 SDK, Node.js, and PostgreSQL.

**1. Set up the database**

```powershell
cd QuestlineBackend/Questline
dotnet user-secrets set "ConnectionStrings:QuestlineDb" "Host=localhost;Database=questline;Username=postgres;Password=YOUR_PASSWORD"
dotnet tool install --global dotnet-ef
dotnet ef database update
```

**2. Start the API**

```powershell
dotnet run --launch-profile https
```

**3. Start the frontend** in a second terminal, from the project root

```powershell
cd QuestlineFrontend
npm install
npm start
```

Open http://localhost:4200 and create an account.

### Connecting Claude

You need the .NET 10 SDK and the Claude desktop app. Publish the MCP server from the project root:

```powershell
cd QuestlineBackend
dotnet publish Questline.Mcp -c Release -o C:\QuestlineMcp
```

Add it to `claude_desktop_config.json`, using the account you created in the app:

```json
{
  "mcpServers": {
    "questline": {
      "command": "C:\\QuestlineMcp\\Questline.Mcp.exe",
      "env": {
        "QUESTLINE_USERNAME": "your-username",
        "ConnectionStrings__QuestlineDb": "Host=localhost;Port=5433;Database=questline;Username=postgres;Password=local-dev-only"
      }
    }
  }
}
```

Then fully quit and reopen Claude. This connects to the Docker database. If you're running without Docker, remove the `ConnectionStrings__QuestlineDb` line and the comma before it, and the server will use your user secrets instead.

## Tests

```powershell
cd QuestlineBackend
dotnet test Questline.Tests
```

The tests cover the leveling math and the quest rules, including that completing a quest twice only awards XP once and that users can't complete each other's quests. GitHub Actions runs them on every push to `main`.

## Roadmap

- Azure deployment
- Generate quests with AI from inside the app

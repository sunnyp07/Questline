# Goblin Mode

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

- **Cookie login instead of tokens in `localStorage`.** The cookie is `HttpOnly`, so scripts on the page can't read it. In development, Angular's proxy keeps the app and API on one origin.
- **XP is the source of truth.** Total XP decides the level. Both change through a single method, `AddExperience`, so they can't drift apart.
- **Quests are always looked up by quest ID and user ID.** Asking for someone else's quest returns a 404, the same as one that doesn't exist.
- **The MCP server runs locally over stdio.** It isn't exposed to the network, and it acts as the one account set in its configuration.

## Running it locally

You need the .NET 10 SDK, Node.js, and PostgreSQL.

**1. Set up the database**

```powershell
cd GoblinModeBackend/GoblinMode
dotnet user-secrets set "ConnectionStrings:GoblinModeDb" "Host=localhost;Database=goblin_mode;Username=postgres;Password=YOUR_PASSWORD"
dotnet tool install --global dotnet-ef
dotnet ef database update
```

**2. Start the API**

```powershell
dotnet run --launch-profile https
```

**3. Start the frontend** in a second terminal, from the project root

```powershell
cd GoblinModeFrontend
npm install
npm start
```

Open http://localhost:4200 and create an account.

### Connecting Claude

Publish the MCP server:

```powershell
cd GoblinModeBackend
dotnet publish GoblinMode.Mcp -c Release -o C:\GoblinMcp
```

Add it to `claude_desktop_config.json` in the Claude desktop app (Settings > Developer > Edit Config), then restart Claude:

```json
{
  "mcpServers": {
    "goblin-mode": {
      "command": "C:\\GoblinMcp\\GoblinMode.Mcp.exe",
      "env": {
        "GOBLIN_USERNAME": "your-username"
      }
    }
  }
}
```

## Tests

```powershell
cd GoblinModeBackend
dotnet test GoblinMode.Tests
```

The tests cover the leveling math and the quest rules, including that completing a quest twice only awards XP once and that users can't complete each other's quests.

## Roadmap

- GitHub Actions to build and test every push
- Azure deployment

### With Docker

```powershell
docker compose up --build
```

Open http://localhost:8080 and create an account.

### Without Docker
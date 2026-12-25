using GoblinMode.Data;
using GoblinMode.Extensions;
using GoblinMode.Mcp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});

// Claude reads this program's normal output, so logs have to go to stderr
builder.Logging.AddConsole(options =>
    options.LogToStandardErrorThreshold = LogLevel.Trace);

// Uses the same connection string secret as the API
builder.Configuration.AddUserSecrets<AppDbContext>();

builder.Configuration.AddEnvironmentVariables();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("GoblinModeDb")));

builder.Services.AddApplicationServices();

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<QuestTools>();

await builder.Build().RunAsync();
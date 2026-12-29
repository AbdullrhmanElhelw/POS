using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace POS.Web.Configuration;

public enum TerminalMode
{
    Server = 1,
    Client = 2
}

public sealed class ServerConnectionOptions
{
    public TerminalMode Mode { get; set; } = TerminalMode.Server;
    public string ServerAddress { get; set; } = @".\SQLEXPRESS";
    public string DatabaseName { get; set; } = "GeneralPOS";
    public bool UseWindowsAuth { get; set; } = true;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool UseLocalReceiptPrinter { get; set; }
    public POS.Domain.Settings.PrinterMode ReceiptPrinterMode { get; set; } = POS.Domain.Settings.PrinterMode.Browser;
    public string ReceiptPrinterTarget { get; set; } = string.Empty;
}

public sealed class ServerStartupState
{
    public bool DatabaseStartupFailed { get; set; }
    public string? StartupError { get; set; }
}

public sealed class ServerConnectionService(IWebHostEnvironment env, IConfiguration configuration)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private string ConfigPath => Path.Combine(env.ContentRootPath, "server-config.json");

    public ServerConnectionOptions LoadCurrent()
    {
        var section = configuration.GetSection("ServerConnection").Get<ServerConnectionOptions>();
        if (section is not null)
        {
            return section;
        }

        var connStr = configuration.GetConnectionString("PosDb");
        if (!string.IsNullOrWhiteSpace(connStr))
        {
            try
            {
                var builder = new SqlConnectionStringBuilder(connStr);
                return new ServerConnectionOptions
                {
                    Mode = IsLocalAddress(builder.DataSource) ? TerminalMode.Server : TerminalMode.Client,
                    ServerAddress = string.IsNullOrWhiteSpace(builder.DataSource) ? @".\SQLEXPRESS" : builder.DataSource,
                    DatabaseName = string.IsNullOrWhiteSpace(builder.InitialCatalog) ? "GeneralPOS" : builder.InitialCatalog,
                    UseWindowsAuth = builder.IntegratedSecurity,
                    Username = builder.UserID ?? string.Empty,
                    Password = builder.Password ?? string.Empty,
                };
            }
            catch
            {
                // Fallback to defaults if custom connection string cannot be parsed.
            }
        }

        return new ServerConnectionOptions();
    }

    public string BuildConnectionString(ServerConnectionOptions options, int connectTimeoutSeconds = 15)
    {
        var server = string.IsNullOrWhiteSpace(options.ServerAddress) ? @".\SQLEXPRESS" : options.ServerAddress.Trim();
        var db = string.IsNullOrWhiteSpace(options.DatabaseName) ? "GeneralPOS" : options.DatabaseName.Trim();

        var builder = new SqlConnectionStringBuilder
        {
            DataSource = server,
            InitialCatalog = db,
            IntegratedSecurity = options.UseWindowsAuth,
            TrustServerCertificate = true,
            MultipleActiveResultSets = true,
            ConnectTimeout = connectTimeoutSeconds,
        };

        if (!options.UseWindowsAuth)
        {
            builder.UserID = options.Username.Trim();
            builder.Password = options.Password;
        }

        return builder.ConnectionString;
    }

    public async Task<(bool Success, string? Error)> TestConnectionAsync(ServerConnectionOptions options, CancellationToken ct = default)
    {
        try
        {
            var connStr = BuildConnectionString(options, connectTimeoutSeconds: 5);
            await using var conn = new SqlConnection(connStr);
            await conn.OpenAsync(ct);
            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    public async Task SaveAsync(ServerConnectionOptions options, CancellationToken ct = default)
    {
        var payload = new
        {
            ConnectionStrings = new
            {
                PosDb = BuildConnectionString(options)
            },
            ServerConnection = options
        };

        var json = JsonSerializer.Serialize(payload, JsonOptions);
        await File.WriteAllTextAsync(ConfigPath, json, ct);
    }

    private static bool IsLocalAddress(string? dataSource)
    {
        if (string.IsNullOrWhiteSpace(dataSource))
        {
            return true;
        }

        return dataSource.StartsWith(".", StringComparison.Ordinal)
            || dataSource.StartsWith("(local", StringComparison.OrdinalIgnoreCase)
            || dataSource.StartsWith("localhost", StringComparison.OrdinalIgnoreCase)
            || dataSource.StartsWith("127.0.0.1", StringComparison.Ordinal);
    }
}

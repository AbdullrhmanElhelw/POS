using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Win32;

namespace POS.Web.Licensing;

public sealed record LicenseStatus(
    bool IsValid,
    string? CustomerName,
    DateOnly? ExpiresAt,
    string? ErrorKey);

public sealed class ProductLicenseService
{
    private const string PublicKeyBase64 =
        "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAESXtFAz70RyHIPJDww0mkS5oQrf3f3kfX2eVquUWtCLw03xboE3/lQ7B3XznfhpIxEfpHPB2MvbByRkznQXo0KA==";

    private const string KeyPrefix = "GPOS1.";
    private readonly string _licenseFilePath;
    private readonly object _sync = new();
    private LicensePayload? _cachedPayload;
    private bool _loaded;

    public bool IsEnforced { get; }
    public string MachineId { get; }

    public ProductLicenseService(IWebHostEnvironment environment, IConfiguration configuration)
    {
        IsEnforced = configuration.GetValue("Licensing:Enforce", true);
        _licenseFilePath = Path.Combine(environment.ContentRootPath, "App_Data", "license.key");
        MachineId = ComputeMachineId();
    }

    public LicenseStatus GetStatus()
    {
        if (!IsEnforced)
        {
            return new LicenseStatus(true, "Development", null, null);
        }

        lock (_sync)
        {
            if (!_loaded)
            {
                _loaded = true;
                if (File.Exists(_licenseFilePath))
                {
                    var raw = File.ReadAllText(_licenseFilePath).Trim();
                    if (TryParseAndVerify(raw, out var payload, out _))
                    {
                        _cachedPayload = payload;
                    }
                }
            }

            if (_cachedPayload is null)
            {
                return new LicenseStatus(false, null, null, "License.Required");
            }

            if (IsExpired(_cachedPayload, out var expiresAt))
            {
                return new LicenseStatus(false, _cachedPayload.Customer, expiresAt, "License.Expired");
            }

            return new LicenseStatus(true, _cachedPayload.Customer, expiresAt, null);
        }
    }

    public LicenseStatus Activate(string? rawKey)
    {
        var key = rawKey?.Trim() ?? string.Empty;
        if (!TryParseAndVerify(key, out var payload, out var errorKey))
        {
            return new LicenseStatus(false, null, null, errorKey);
        }

        if (IsExpired(payload!, out var expiresAt))
        {
            return new LicenseStatus(false, payload!.Customer, expiresAt, "License.Expired");
        }

        lock (_sync)
        {
            var directory = Path.GetDirectoryName(_licenseFilePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(_licenseFilePath, key);
            _cachedPayload = payload;
            _loaded = true;
        }

        return new LicenseStatus(true, payload!.Customer, expiresAt, null);
    }

    private bool TryParseAndVerify(string key, out LicensePayload? payload, out string errorKey)
    {
        payload = null;
        errorKey = "License.Invalid";

        if (string.IsNullOrWhiteSpace(key) || !key.StartsWith(KeyPrefix, StringComparison.Ordinal))
        {
            return false;
        }

        var parts = key.Split('.');
        if (parts.Length != 3)
        {
            return false;
        }

        byte[] payloadBytes;
        byte[] signatureBytes;
        try
        {
            payloadBytes = DecodeBase64Url(parts[1]);
            signatureBytes = DecodeBase64Url(parts[2]);
        }
        catch (FormatException)
        {
            return false;
        }

        var signedData = Encoding.ASCII.GetBytes($"{parts[0]}.{parts[1]}");
        using var ecdsa = ECDsa.Create();
        ecdsa.ImportSubjectPublicKeyInfo(Convert.FromBase64String(PublicKeyBase64), out _);

        if (!ecdsa.VerifyData(signedData, signatureBytes, HashAlgorithmName.SHA256, DSASignatureFormat.IeeeP1363FixedFieldConcatenation))
        {
            return false;
        }

        try
        {
            payload = JsonSerializer.Deserialize<LicensePayload>(payloadBytes);
        }
        catch (JsonException)
        {
            return false;
        }

        if (payload is null)
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(payload.MachineId) &&
            !string.Equals(payload.MachineId, "*", StringComparison.Ordinal) &&
            !string.Equals(payload.MachineId, MachineId, StringComparison.OrdinalIgnoreCase))
        {
            errorKey = "License.WrongMachine";
            return false;
        }

        errorKey = string.Empty;
        return true;
    }

    private static bool IsExpired(LicensePayload payload, out DateOnly? expiresAt)
    {
        expiresAt = null;
        if (string.IsNullOrWhiteSpace(payload.Expires))
        {
            return false;
        }

        if (!DateOnly.TryParseExact(payload.Expires, "yyyy-MM-dd", out var parsed))
        {
            return true;
        }

        expiresAt = parsed;
        return DateOnly.FromDateTime(DateTime.UtcNow) > parsed;
    }

    private static byte[] DecodeBase64Url(string input)
    {
        var padded = input.Replace('-', '+').Replace('_', '/');
        switch (padded.Length % 4)
        {
            case 2: padded += "=="; break;
            case 3: padded += "="; break;
        }

        return Convert.FromBase64String(padded);
    }

    private static string ComputeMachineId()
    {
        var raw = TryReadWindowsMachineGuid() ?? $"{Environment.MachineName}|{Environment.ProcessorCount}|{Environment.OSVersion}";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes($"GPOS-HW:{raw}"));
        var hex = Convert.ToHexString(hash)[..12];
        return $"{hex[..4]}-{hex[4..8]}-{hex[8..12]}";
    }

    private static string? TryReadWindowsMachineGuid()
    {
        if (!OperatingSystem.IsWindows())
        {
            return null;
        }

        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Cryptography");
            return key?.GetValue("MachineGuid")?.ToString();
        }
        catch
        {
            return null;
        }
    }

    private sealed class LicensePayload
    {
        [JsonPropertyName("c")]
        public string? Customer { get; set; }

        [JsonPropertyName("m")]
        public string? MachineId { get; set; }

        [JsonPropertyName("e")]
        public string? Expires { get; set; }
    }
}

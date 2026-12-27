using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

var privateKeyPath = Path.Combine(AppContext.BaseDirectory, "license-private.key");
string? customer = null;
string? machineId = null;
int? days = null;

for (var i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--key" when i + 1 < args.Length:
            privateKeyPath = args[++i];
            break;
        case "--customer" when i + 1 < args.Length:
            customer = args[++i];
            break;
        case "--machine" when i + 1 < args.Length:
            machineId = args[++i];
            break;
        case "--days" when i + 1 < args.Length && int.TryParse(args[++i], out var d):
            days = d;
            break;
    }
}

if (!File.Exists(privateKeyPath))
{
    Console.Error.WriteLine($"Private key file not found: {privateKeyPath}");
    return 1;
}

var payload = new LicensePayload
{
    Customer = string.IsNullOrWhiteSpace(customer) ? "Licensed Shop" : customer.Trim(),
    MachineId = string.IsNullOrWhiteSpace(machineId) ? "*" : machineId.Trim().ToUpperInvariant(),
    Expires = days is > 0 ? DateOnly.FromDateTime(DateTime.UtcNow.AddDays(days.Value)).ToString("yyyy-MM-dd") : null,
};

var jsonBytes = JsonSerializer.SerializeToUtf8Bytes(payload, new JsonSerializerOptions
{
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
});

var payloadPart = EncodeBase64Url(jsonBytes);
var unsigned = $"GPOS1.{payloadPart}";

using var ecdsa = ECDsa.Create();
ecdsa.ImportPkcs8PrivateKey(Convert.FromBase64String(File.ReadAllText(privateKeyPath).Trim()), out _);

var signature = ecdsa.SignData(
    Encoding.ASCII.GetBytes(unsigned),
    HashAlgorithmName.SHA256,
    DSASignatureFormat.IeeeP1363FixedFieldConcatenation);

Console.WriteLine($"{unsigned}.{EncodeBase64Url(signature)}");
return 0;

static string EncodeBase64Url(byte[] bytes) =>
    Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

file sealed class LicensePayload
{
    [JsonPropertyName("c")]
    public string? Customer { get; set; }

    [JsonPropertyName("m")]
    public string? MachineId { get; set; }

    [JsonPropertyName("e")]
    public string? Expires { get; set; }
}

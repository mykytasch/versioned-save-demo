using System;
using System.IO;
using System.Text.Json;

var legacy = Load("""{"version":1,"player":"Ada"}""");
var current = Load("""{"version":2,"player":"Ada","checkpoint":3}""");
if (legacy != new Save(2, "Ada", 0) || current != new Save(2, "Ada", 3))
    throw new Exception("Save migration assertion failed.");

try
{
    Load("""{"version":3,"player":"Ada"}""");
    throw new Exception("Unknown version was accepted.");
}
catch (InvalidDataException)
{
    Console.WriteLine("All three assertions passed.");
}

static Save Load(string json)
{
    using var document = JsonDocument.Parse(json);
    var root = document.RootElement;
    if (root.ValueKind != JsonValueKind.Object ||
        !root.TryGetProperty("version", out var version) ||
        version.ValueKind != JsonValueKind.Number ||
        !version.TryGetInt32(out int number) ||
        !root.TryGetProperty("player", out var player) ||
        player.ValueKind != JsonValueKind.String ||
        string.IsNullOrWhiteSpace(player.GetString()))
        throw new InvalidDataException("Invalid save header.");

    var name = player.GetString()!;
    return number switch
    {
        1 => new Save(2, name, 0),
        2 when root.TryGetProperty("checkpoint", out var checkpoint) &&
               checkpoint.ValueKind == JsonValueKind.Number &&
               checkpoint.TryGetInt32(out int position) && position >= 0
            => new Save(2, name, position),
        _ => throw new InvalidDataException("Unsupported or invalid save version.")
    };
}

record Save(int Version, string Player, int Checkpoint);

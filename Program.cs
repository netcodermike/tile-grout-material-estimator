using System.Text.Json;

try
{
    if (args.Length != 1) throw new ArgumentException("Pass one JSON input file");
    using var data = JsonDocument.Parse(File.ReadAllText(args[0]));
    CheckFields(data.RootElement);
    Console.WriteLine(JsonSerializer.Serialize(Analyze(data.RootElement)));
    return 0;
}
catch (Exception error) when (error is IOException or JsonException or FormatException
                               or ArgumentException or InvalidOperationException
                               or KeyNotFoundException or OverflowException)
{
    Console.Error.WriteLine(error.Message);
    return 2;
}

static void CheckFields(JsonElement node)
{
    if (node.ValueKind == JsonValueKind.Array)
    {
        foreach (var item in node.EnumerateArray()) CheckFields(item);
    }
    else if (node.ValueKind == JsonValueKind.Object)
    {
        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var field in node.EnumerateObject())
        {
            if (!keys.Add(field.Name)) throw new ArgumentException($"Duplicate field: {field.Name}");
            CheckFields(field.Value);
        }
    }
}

static object Analyze(JsonElement data)
{
    decimal Get(string field) => data.GetProperty(field).GetDecimal();
    decimal area = Get("area_m2"), joint = Get("joint_mm"), depth = Get("depth_mm");
    decimal density = Get("density_kg_l"), waste = Get("waste_percent"), bag = Get("bag_kg");
    decimal[] sides = data.GetProperty("tile_mm").EnumerateArray().Select(x => x.GetDecimal()).ToArray();
    if (sides.Length != 2 || sides.Any(side => side <= 0) || area < 0 || joint < 0 || depth < 0 ||
        waste < 0 || density <= 0 || bag <= 0)
        throw new ArgumentException("Use positive tile dimensions, density and bag size and nonnegative quantities");
    decimal fraction = 1 - (sides[0] / (sides[0] + joint)) * (sides[1] / (sides[1] + joint));
    decimal liters = area * depth * fraction * (1 + waste/100);
    decimal kilograms = liters * density;
    decimal bags = Math.Ceiling(kilograms / bag);
    return new { leftover_kg = Math.Round(bags * bag - kilograms, 2), liters = Math.Round(liters, 2), kilograms = Math.Round(kilograms, 2), bags };
}

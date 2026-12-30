using CfgDeck;

const string sample = """
"config"
{
    "sensitivity" "1.25"
    "name" "Demo"
    "volume" "0.5"
}
""";

static void Verify(bool value, string message)
{
    if (!value) throw new InvalidDataException(message);
}

if (args is ["--test"])
{
    Verify(KV.Get(sample, "VOLUME") == "0.5", "Case-insensitive lookup");
    var cleaned = KV.Clean(sample);
    Verify(!cleaned.Contains("Demo"), "Remove the name");
    Verify(KV.Get(cleaned, "sensitivity") == "1.25", "Preserve settings");
    Verify(KV.Get(KV.Set(cleaned, "volume", "0.1"), "volume") == "0.1", "Replace a setting");
    Verify(KV.Get(KV.Set(cleaned, "fps_max", "144"), "fps_max") == "144", "Insert a setting");
    Verify(KV.Clean(cleaned) == cleaned, "Repeated filtering is stable");
    Console.WriteLine("All six checks passed.");
    return;
}

if (args.Length != 0)
{
    Console.Error.WriteLine("Run with no arguments for the example or --test for checks.");
    Environment.ExitCode = 2;
    return;
}

Console.WriteLine(KV.Set(KV.Clean(sample), "volume", "0.3"));

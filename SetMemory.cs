namespace IconCli;

/// <summary>
/// Remembers the last applied set and the extract options each set was built with, so
/// both can be repeated without typing them again.
/// </summary>
internal sealed class SetMemory(string iconsRoot)
{
    private const string OptionsFileName = "extract-options.txt";

    private readonly string _lastSetPath = Path.Combine(iconsRoot, "_last-set.txt");

    public string? LastSet => File.Exists(_lastSetPath) ? File.ReadAllText(_lastSetPath).Trim() : null;

    public void RememberSet(string setName) => File.WriteAllText(_lastSetPath, setName);

    public string[] ExtractOptions(string setName)
    {
        var path = OptionsPath(setName);
        return File.Exists(path) ? File.ReadAllLines(path) : [];
    }

    /// <summary>
    /// Stores the look of a set from the arguments of an extract run. A run that only adds
    /// icons to a set with a stored look leaves that look alone.
    /// </summary>
    public void RememberExtract(string setName, string[] args)
    {
        var options = new List<string>();
        var force = false;

        for (var i = 2; i < args.Length; i++)
        {
            switch (args[i].ToLowerInvariant())
            {
                case "--only":
                    return;
                case "--force":
                    force = true;
                    break;
                case "--refresh":
                    break;
                default:
                    options.Add(args[i]);
                    break;
            }
        }

        var path = OptionsPath(setName);
        if (!Directory.Exists(Path.GetDirectoryName(path)) || (File.Exists(path) && !force)) return;

        File.WriteAllLines(path, options);
    }

    private string OptionsPath(string setName) => Path.Combine(iconsRoot, setName, OptionsFileName);
}

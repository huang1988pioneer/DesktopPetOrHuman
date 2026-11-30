using System.Text.Json;

namespace DesktopPetOrHuman;

internal sealed class AppSettings(string filePath)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public AppSettings() : this(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "DesktopPetOrHuman",
        "settings.json")) { }

    public SettingsSnapshot Load()
    {
        try
        {
            if (!File.Exists(filePath))
            {
                return new SettingsSnapshot();
            }

            return JsonSerializer.Deserialize<SettingsSnapshot>(File.ReadAllText(filePath), JsonOptions)
                ?? new SettingsSnapshot();
        }
        catch (Exception)
        {
            return new SettingsSnapshot();
        }
    }

    public void SaveLastCharacterKey(string key)
    {
        var settings = Load();
        settings.LastCharacterKey = key;
        Save(settings);
    }

    public void SaveLastSize(double windowWidth, double windowHeight, double petSize)
    {
        var settings = Load();
        settings.WindowWidth = windowWidth;
        settings.WindowHeight = windowHeight;
        settings.PetSize = petSize;
        Save(settings);
    }

    private void Save(SettingsSnapshot settings)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            File.WriteAllText(filePath, JsonSerializer.Serialize(settings, JsonOptions));
        }
        catch (Exception)
        {
            // Settings are best-effort; a failed write should not close the pet.
        }
    }

    internal sealed class SettingsSnapshot
    {
        public string? LastCharacterKey { get; set; }
        public double? WindowWidth { get; set; }
        public double? WindowHeight { get; set; }
        public double? PetSize { get; set; }
    }
}

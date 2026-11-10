using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace DesktopPetOrHuman;

internal static class CharacterArtwork
{
    public static Bitmap Load(string key)
    {
        var uri = new Uri($"avares://DesktopPetOrHuman/Assets/Pets/{key}.png");
        using var stream = AssetLoader.Open(uri);
        return new Bitmap(stream);
    }
}

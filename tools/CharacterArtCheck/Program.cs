using System.Reflection;
using System.Security.Cryptography;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using DesktopPetOrHuman;
using SkiaSharp;

// Exercise the same embedded assets, loader, Image control, and renderer as the
// desktop app. No windows are shown and no saved user preferences are written.
var output = Path.GetFullPath(args.Length > 0 ? args[0] : "artifacts/character-review");
Directory.CreateDirectory(output);
AppBuilder.Configure<App>()
    .UseSkia()
    .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
    .WithInterFont()
    .SetupWithoutStarting();

var settingsFile = Path.Combine(Path.GetTempPath(), $"desktop-pet-check-{Guid.NewGuid():N}.json");
var settings = new AppSettings(settingsFile);
var pet = new MainWindow(settings);
const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
object Read(string field) => typeof(MainWindow).GetField(field, Private)!.GetValue(pet)!;
void Call(string method, params object[] values) => typeof(MainWindow).GetMethod(method, Private)!.Invoke(pet, values);
void Check(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

var characters = (Array)typeof(MainWindow)
    .GetField("Characters", BindingFlags.Static | BindingFlags.NonPublic)!.GetValue(null)!;
Check(characters.Length == 10, $"Expected 10 characters; got {characters.Length}");
var assets = new List<(string Name, IImage Image)>();
var hashes = new HashSet<string>();
var expectedKeys = new HashSet<string>
{
    "fengxiong", "tuge", "miaobubu", "miaobaibai", "yamei", "yumei",
    "gpt-niang", "claude-niang", "whale-niang", "gugugaga"
};
var getArtwork = typeof(MainWindow).GetMethod("GetArtwork", Private)!;
var image = pet.PetArt;
foreach (var character in characters)
{
    var type = character!.GetType();
    var key = (string)type.GetProperty("Key")!.GetValue(character)!;
    var name = (string)type.GetProperty("DisplayName")!.GetValue(character)!;
    Check(expectedKeys.Remove(key), $"{key}: unexpected or duplicate character");
    var artwork = (IImage)getArtwork.Invoke(pet, [character])!;
    Check(ReferenceEquals(artwork, getArtwork.Invoke(pet, [character])), $"{key}: cached artwork was replaced");
    assets.Add((name, artwork));

    using var stream = AssetLoader.Open(new Uri($"avares://DesktopPetOrHuman/Assets/Pets/{key}.png"));
    using var png = new MemoryStream();
    stream.CopyTo(png);
    var bytes = png.ToArray();
    Check(hashes.Add(Convert.ToHexString(SHA256.HashData(bytes))), $"{key}: duplicate artwork");
    using var pixels = SKBitmap.Decode(bytes);
    Check(pixels is not null && pixels.Width >= 285 && pixels.Height >= 285, $"{key}: image missing or too small");
    var visible = 0;
    for (var y = 0; y < pixels!.Height; y++)
    for (var x = 0; x < pixels.Width; x++)
    {
        if (pixels.GetPixel(x, y).Alpha >= 16) visible++;
    }
    Check(visible > pixels.Width * pixels.Height * .10, $"{key}: artwork is mostly blank");
    Check(visible < pixels.Width * pixels.Height * .80, $"{key}: artwork is missing transparent margins");

    foreach (var size in new[] { 115, 157.5, 200, 242.5, 285 })
    foreach (var scale in new[] { 1, 2 })
    {
        var preview = new Image { Source = artwork, Stretch = Stretch.Uniform };
        RenderOptions.SetBitmapInterpolationMode(preview, BitmapInterpolationMode.HighQuality);
        using var rendered = Render(preview, size, size, scale);
        using var outputPng = new MemoryStream();
        rendered.Save(outputPng, PngBitmapEncoderOptions.Default);
        using var result = SKBitmap.Decode(outputPng.ToArray());
        Check(result is not null, $"{key}: render could not be decoded");
        var opaquePixels = 0;
        for (var y = 0; y < result!.Height; y++)
        for (var x = 0; x < result.Width; x++)
        {
            if (result.GetPixel(x, y).Alpha >= 16) opaquePixels++;
        }
        Check(opaquePixels > result.Width * result.Height * .05,
            $"{key}: artwork did not render at {size}/{scale}x ({opaquePixels} visible pixels)");
    }
}
Check(expectedKeys.Count == 0, "Missing character");

for (var step = 0; step < 5; step++)
{
    typeof(MainWindow).GetField("_sizeStep", Private)!.SetValue(pet, step);
    Call("ApplySizeStep");
    Check(image.Width == 115 + step * 42.5 && image.Height == image.Width, "Resize step changed");
}
Call("SetSleeping", true);
Check(pet.Sleeping && pet.SleepBadge.IsVisible, "Sleep state missing");
Call("Cheer");
Check(!pet.Sleeping && !pet.SleepBadge.IsVisible, "Interaction did not wake pet");
Call("Cheer");
Call("AnimateIdle");
Check(image.RenderTransform is TransformGroup transform && transform.Children.Count == 3, "Animation transforms missing");
((DispatcherTimer)Read("_idleTimer")).Stop();
((DispatcherTimer)Read("_bubbleTimer")).Stop();

SaveLineup();
try
{
    CheckJournal();
}
finally
{
    File.Delete(settingsFile);
}
Console.WriteLine($"PASS: {characters.Length} characters, {assets.Count * 10} renders, artwork, journal controls and saved preferences.");
Console.WriteLine($"Preview image: {output}");

void CheckJournal()
{
    pet.Show();
    using (var frame = pet.CaptureRenderedFrame()) frame!.Save(Path.Combine(output, "desktop-pet.png"), PngBitmapEncoderOptions.Default);
    ClickControl(pet, pet.JournalLauncher);
    var journal = pet.OwnedWindows.OfType<CompanionJournal>().Single();
    using (var frame = journal.CaptureRenderedFrame()) frame!.Save(Path.Combine(output, "companion-journal.png"), PngBitmapEncoderOptions.Default);
    Check(journal.Gallery.Children.Count == 10 && journal.Sizes.Children.Count == 5, "Incomplete journal controls");
    for (var i = 0; i < MainWindow.Characters.Length; i++)
    {
        var choice = (RadioButton)journal.Gallery.Children[i];
        ClickControl(journal, choice);
        var character = MainWindow.Characters[i];
        Check(choice.IsChecked == true && pet.PetName.Text == character.DisplayName
            && journal.ProfileName.Text == pet.PetName.Text && journal.SelectedArt.Source == image.Source
            && settings.Load().LastCharacterKey == character.Key, $"Journal selection failed for {character.Key}");
    }
    for (var i = 0; i < 5; i++)
    {
        var choice = (RadioButton)journal.Sizes.Children[i];
        ClickControl(journal, choice);
        Check(choice.IsChecked == true && image.Width == 115 + i * 42.5 && settings.Load().PetSize == image.Width,
            $"Journal size selection failed at {i}");
    }
    ClickControl(journal, journal.SleepButton);
    Check(pet.SleepBadge.IsVisible && journal.ProfileStatus.Text == "睡眠中" && journal.SleepLabel.Text == "喚醒",
        "Sleep controls out of sync");
    ClickControl(journal, journal.InteractButton);
    Check(!pet.Sleeping && journal.ProfileStatus.Text == "陪伴中", "Journal interaction did not wake the pet");
    ClickControl(journal, journal.PinControl);
    Check(!pet.Topmost && !journal.Topmost, "Pin state out of sync");
    journal.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
    Check(!journal.IsVisible && pet.IsVisible, "Escape did not dismiss just the journal");
    ClickControl(pet, image, MouseButton.Right);
    var reopened = pet.OwnedWindows.OfType<CompanionJournal>().Single();
    Check(reopened.ProfileName.Text == pet.PetName.Text && reopened.PinControl.IsChecked == false,
        "Reopened journal lost the current state");
    reopened.Close();
}

void ClickControl(Window window, Control control, MouseButton button = MouseButton.Left)
{
    var center = control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window);
    Check(center.HasValue && control.Bounds.Width > 0 && control.Bounds.Height > 0, "Control is outside the visual tree");
    window.MouseMove(center!.Value);
    window.MouseDown(center.Value, button);
    window.MouseUp(center.Value, button);
    Dispatcher.UIThread.RunJobs();
}

RenderTargetBitmap Render(Control control, double width, double height, int scale = 1)
{
    control.Width = width;
    control.Height = height;
    control.Measure(new Size(width, height));
    control.Arrange(new Rect(0, 0, width, height));
    var bitmap = new RenderTargetBitmap(new PixelSize((int)Math.Ceiling(width * scale), (int)Math.Ceiling(height * scale)), new Vector(96 * scale, 96 * scale));
    bitmap.Render(control);
    return bitmap;
}

void SaveLineup()
{
    var panel = new Canvas { Background = SolidColorBrush.Parse("#f5f0e6") };
    for (var i = 0; i < characters.Length; i++)
    {
        var asset = assets[i];
        var x = 16 + i % 5 * 190;
        var y = 12 + i / 5 * 218;
        var art = new Image { Source = asset.Image, Width = 190, Height = 190 };
        RenderOptions.SetBitmapInterpolationMode(art, BitmapInterpolationMode.HighQuality);
        Canvas.SetLeft(art, x);
        Canvas.SetTop(art, y);
        panel.Children.Add(art);
        var label = new TextBlock { Text = asset.Name, Width = 190, FontSize = 15, TextAlignment = TextAlignment.Center, Foreground = SolidColorBrush.Parse("#493e46") };
        Canvas.SetLeft(label, x);
        Canvas.SetTop(label, y + 189);
        panel.Children.Add(label);
    }
    using var result = Render(panel, 982, 448);
    result.Save(Path.Combine(output, "characters-lineup.png"), PngBitmapEncoderOptions.Default);
}

using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;

namespace DesktopPetOrHuman;

public sealed partial class CompanionJournal : Window
{
    private static readonly string[] SizeLabels = ["極小", "小", "標準", "大", "極大"];
    private static readonly string[] PortraitColors =
        ["#E8E1D1", "#E3E6DA", "#F4DECE", "#DCE7E3", "#EDDCD9", "#E0E6ED", "#E7E2ED", "#F4E2CC", "#DCE9EB", "#E9E5D9"];
    private MainWindow Pet => (MainWindow)Owner!;

    public CompanionJournal()
    {
        InitializeComponent();
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        var choiceTheme = (ControlTheme)this.FindResource("JournalChoice")!;
        foreach (var character in MainWindow.Characters)
        {
            var index = Gallery.Children.Count;
            var portrait = new Border
            {
                Height = 55,
                Background = Brush.Parse(PortraitColors[index % PortraitColors.Length]),
                Child = new Border
                {
                    Background = new ImageBrush(Pet.GetArtwork(character))
                    {
                        SourceRect = new RelativeRect(.19, 0, .62, .34, RelativeUnit.Relative),
                        Stretch = Stretch.UniformToFill,
                        AlignmentY = AlignmentY.Top
                    }
                }
            };
            var card = new RadioButton
            {
                Theme = choiceTheme,
                GroupName = "Characters",
                Classes = { "portrait" },
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch,
                Margin = new Thickness(3),
                Content = new StackPanel
                {
                    Children =
                    {
                        portrait,
                        new TextBlock
                        {
                            Text = character.DisplayName, FontSize = 12, FontWeight = FontWeight.SemiBold,
                            TextAlignment = TextAlignment.Center, Margin = new Thickness(1, 4)
                        }
                    }
                }
            };
            AutomationProperties.SetName(card, character.DisplayName);
            card.Click += (_, _) => Pet.SwitchCharacter(character);
            Gallery.Children.Add(card);
        }
        CharacterCount.Text = $"{Gallery.Children.Count} 位夥伴";

        for (var i = 0; i < SizeLabels.Length; i++)
        {
            var step = i;
            var button = new RadioButton
            {
                Theme = choiceTheme, GroupName = "Sizes", Classes = { "size" },
                HorizontalAlignment = HorizontalAlignment.Stretch,
                Height = 34, Margin = new Thickness(2, 0),
                Content = new TextBlock { Text = SizeLabels[i], FontSize = 13, TextAlignment = TextAlignment.Center }
            };
            AutomationProperties.SetName(button, $"桌寵大小，{SizeLabels[i]}");
            button.Click += (_, _) => Pet.SetSizeStep(step);
            Sizes.Children.Add(button);
        }
        Refresh();
    }

    internal void Refresh()
    {
        var character = Pet.CurrentCharacter;
        SelectedArt.Source = Pet.GetArtwork(character);
        ProfileName.Text = character.DisplayName;
        ProfileStatus.Text = Pet.Sleeping ? "睡眠中" : "陪伴中";
        SleepLabel.Text = Pet.Sleeping ? "喚醒" : "睡一下";
        ProfileQuote.Text = Pet.LatestMessage;
        ((RadioButton)Gallery.Children[Array.IndexOf(MainWindow.Characters, character)]).IsChecked = true;
        ((RadioButton)Sizes.Children[Pet.SizeStep]).IsChecked = true;
        PinControl.IsChecked = Pet.Topmost;
        Topmost = Pet.Topmost;
    }

    internal void PlaceNearPet(MainWindow pet)
    {
        var screen = pet.Screens.ScreenFromWindow(pet) ?? pet.Screens.Primary;
        if (screen is null) return;

        var area = screen.WorkingArea;
        var scale = screen.Scaling;
        Width = Math.Min(Width, area.Width / scale);
        Height = Math.Min(Height, area.Height / scale);
        if (Width < 650)
        {
            Pages.ColumnDefinitions = new ColumnDefinitions("*");
            Grid.SetColumn(Collection, 0);
            Grid.SetRow(Collection, 1);
            Collection.Margin = new Thickness(0, 18, 0, 0);
            Gallery.Columns = Width < 430 ? 3 : 5;
        }
        var width = (int)Math.Ceiling(Width * scale);
        var height = (int)Math.Ceiling(Height * scale);
        var gap = (int)Math.Ceiling(8 * scale);
        var x = pet.Position.X - width - gap;
        if (x < area.X) x = pet.Position.X + (int)Math.Ceiling(pet.Width * scale) + gap;
        var y = pet.Position.Y + (int)Math.Ceiling(pet.Height * scale) - height;
        Position = new PixelPoint(
            Math.Clamp(x, area.X, Math.Max(area.X, area.Right - width)),
            Math.Clamp(y, area.Y, Math.Max(area.Y, area.Bottom - height)));
    }

    private void DragHeader(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) BeginMoveDrag(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key != Key.Escape) return;
        e.Handled = true;
        Close();
    }

    private void Dismiss(object? sender, RoutedEventArgs e) => Close();
    private void Interact(object? sender, RoutedEventArgs e) => Pet.Cheer();
    private void ToggleSleep(object? sender, RoutedEventArgs e) => Pet.SetSleeping(!Pet.Sleeping);
    private void ResetPosition(object? sender, RoutedEventArgs e) => Pet.MoveToLowerRight();
    private void Quit(object? sender, RoutedEventArgs e) => Pet.Close();

    private void TogglePin(object? sender, RoutedEventArgs e)
    {
        if (Owner is not MainWindow pet) return;
        pet.Topmost = PinControl.IsChecked == true;
        Topmost = pet.Topmost;
    }
}

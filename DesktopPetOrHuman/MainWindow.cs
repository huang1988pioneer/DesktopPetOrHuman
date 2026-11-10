using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;

namespace DesktopPetOrHuman;

public sealed class MainWindow : Window
{
    private const double MinWindowWidth = 150;
    private const double MinWindowHeight = 204;
    private const double MaxWindowWidth = 360;
    private const double MaxWindowHeight = 420;
    private const double MinPetSize = 115;
    private const double MaxPetSize = 285;
    private const int SizeStepCount = 5;

    private readonly Image _petImage;
    private readonly Border _bubble;
    private readonly TextBlock _bubbleText;
    private readonly Border _sleepBadge;
    private readonly DispatcherTimer _idleTimer;
    private readonly DispatcherTimer _bubbleTimer;
    private readonly AppLaunchWatcher _appWatcher = new();
    private static readonly CharacterDefinition[] Characters =
    [
        new("鋒兄", "fengxiong", "鋒兄來了，今天一起慢慢來", "哈哈，被你逗樂了", "先瞇一下…", "別太晚睡", "記得喝水"),
        new("塗哥", "tuge", "塗哥報到！", "嘿嘿，再來一下！", "塗哥先歇一下…", "明天再衝！", "今天也要有精神"),
        new("喵布布", "miaobubu", "布布來啦！", "嘿嘿，再摸一下！", "布布先趴一下…", "布布明天再來玩", "有零食嗎？"),
        new("喵白白", "miaobaibai", "喵～白白來陪你了", "喵嗚！好開心", "白白想睡了…", "晚安喵", "白白在這裡喔"),
        new("牙妹", "yamei", "牙妹來陪你啦！", "呵呵，好開心", "蓋好被子，晚安", "牙妹先回家囉", "累了就休息一下"),
        new("魚妹", "yumei", "魚妹來報到囉", "今天也一起加油！", "讓我閉一下眼…", "明天見", "今天過得還好嗎？"),
        new("GPT 娘", "gpt-niang", "GPT 娘在這裡", "龍尾都搖起來了！", "讓龍角也休息一下…", "晚安，明天見", "想到什麼有趣的點子了嗎？"),
        new("Claude 娘", "claude-niang", "Claude 娘來陪你", "花都開了！", "先休息一下…", "明天見", "慢慢來，一件一件做"),
        new("鯨魚娘", "whale-niang", "撲通～鯨魚娘來啦", "鯨尾都搖起來了！", "漂著睡一下…", "我先游回海裡囉", "想聽海浪嗎？"),
        new("咕咕嘎嘎", "gugugaga", "咕咕嘎嘎，企鵝報到！", "嘎嘎！好開心", "企鵝要站著睡了…", "咕咕，晚安", "今天也要滑行！")
    ];
    private readonly Dictionary<string, Bitmap> _artworkCache = new();
    private readonly TranslateTransform _hop = new();
    private readonly ScaleTransform _breathing = new(1, 1);
    private readonly RotateTransform _tilt = new(0);
    private CharacterDefinition _currentCharacter;
    private DateTime _cheerUntil;
    private bool _sleeping;
    private MenuItem? _sleepMenuItem;
    private MenuItem? _biggerMenuItem;
    private MenuItem? _smallerMenuItem;
    private int _sizeStep;
    private int _idleTick;
    private bool _isDragging;
    private bool _farewellStarted;
    private bool _farewellDone;

    public MainWindow()
    {
        var settings = AppSettings.Load();
        _currentCharacter = ResolveStartupCharacter(settings.LastCharacterKey);
        _sizeStep = RestoreSizeStep(settings.PetSize);

        CanResize = false;
        ShowInTaskbar = false;
        Topmost = true;
        Background = Brushes.Transparent;
        TransparencyLevelHint = [WindowTransparencyLevel.Transparent];
        ExtendClientAreaToDecorationsHint = true;
        WindowDecorations = WindowDecorations.None;
        Title = "桌寵";

        _petImage = new Image
        {
            Source = GetArtwork(_currentCharacter),
            Stretch = Stretch.Uniform,
            RenderTransformOrigin = RelativePoint.Center,
            RenderTransform = new TransformGroup
            {
                Children =
                {
                    _breathing,
                    _tilt,
                    _hop
                }
            }
        };
        RenderOptions.SetBitmapInterpolationMode(_petImage, BitmapInterpolationMode.HighQuality);
        ApplySizeStep();

        _bubbleText = new TextBlock
        {
            Text = _currentCharacter.Greeting,
            FontSize = 14,
            Foreground = Brushes.White,
            TextAlignment = TextAlignment.Center,
            TextWrapping = TextWrapping.Wrap
        };

        _bubble = new Border
        {
            IsVisible = false,
            Background = new SolidColorBrush(Color.FromArgb(220, 20, 26, 38)),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(10, 6),
            MaxWidth = 220,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
            Child = _bubbleText
        };

        var root = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition(new GridLength(64)),
                new RowDefinition(GridLength.Star)
            }
        };

        root.Children.Add(_bubble);
        Grid.SetRow(_petImage, 1);
        root.Children.Add(_petImage);
        _sleepBadge = new Border
        {
            IsVisible = false,
            IsHitTestVisible = false,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top,
            Background = new SolidColorBrush(Color.FromArgb(225, 30, 45, 68)),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(9, 3),
            Child = new TextBlock { Text = "Zzz", Foreground = Brushes.White, FontSize = 12 }
        };
        Grid.SetRow(_sleepBadge, 1);
        root.Children.Add(_sleepBadge);

        Content = root;
        ContextMenu = BuildMenu();

        _idleTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(90) };
        _idleTimer.Tick += (_, _) => AnimateIdle();
        _idleTimer.Start();

        _bubbleTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2.4) };
        _bubbleTimer.Tick += (_, _) => HideBubble();

        PointerPressed += OnPointerPressed;
        PointerReleased += (_, _) => _isDragging = false;
        DoubleTapped += (_, _) => Cheer();
        Opened += (_, _) =>
        {
            MoveToLowerRight();
            ShowBubble(_currentCharacter.Greeting, 3.2);
            _appWatcher.Start();
        };
        Closed += (_, _) =>
        {
            _idleTimer.Stop();
            _bubbleTimer.Stop();
            _appWatcher.Dispose();
            foreach (var artwork in _artworkCache.Values)
            {
                artwork.Dispose();
            }
        };
        Closing += OnWindowClosing;

        _appWatcher.AppChanged += OnAppChanged;
    }

    private ContextMenu BuildMenu()
    {
        var stayOnTop = new MenuItem { Header = "取消置頂" };
        stayOnTop.Click += (_, _) =>
        {
            Topmost = !Topmost;
            stayOnTop.Header = Topmost ? "取消置頂" : "保持置頂";
        };

        _biggerMenuItem = new MenuItem { Header = "變大" };
        _biggerMenuItem.Click += (_, _) => ResizePet(1);

        _smallerMenuItem = new MenuItem { Header = "變小" };
        _smallerMenuItem.Click += (_, _) => ResizePet(-1);

        _sleepMenuItem = new MenuItem { Header = "睡一下" };
        _sleepMenuItem.Click += (_, _) => SetSleeping(!_sleeping);

        var characters = new MenuItem { Header = "切換角色" };
        characters.ItemsSource = Characters.Select(character =>
        {
            var item = new MenuItem { Header = character.DisplayName };
            item.Click += (_, _) => SwitchCharacter(character);
            return item;
        }).ToArray();

        var reset = new MenuItem { Header = "回到右下角" };
        reset.Click += (_, _) => MoveToLowerRight();

        var quit = new MenuItem { Header = "離開" };
        quit.Click += (_, _) => Close();

        var menu = new ContextMenu
        {
            ItemsSource = new object[]
            {
                stayOnTop,
                _biggerMenuItem,
                _smallerMenuItem,
                _sleepMenuItem,
                characters,
                reset,
                new Separator(),
                quit
            }
        };

        UpdateResizeMenuState();
        return menu;
    }

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        var point = e.GetCurrentPoint(this);
        if (point.Properties.IsLeftButtonPressed)
        {
            _isDragging = true;
            BeginMoveDrag(e);
        }
    }

    private void AnimateIdle()
    {
        _idleTick++;
        var phase = _idleTick / (_sleeping ? 15.0 : 9.0);
        var scale = 1 + Math.Sin(phase) * 0.014;
        var cheerRemaining = (_cheerUntil - DateTime.UtcNow).TotalSeconds;

        _breathing.ScaleX = scale;
        _breathing.ScaleY = _sleeping ? .96 / scale : 1 / scale;
        _tilt.Angle = _sleeping ? -7 : Math.Sin(_idleTick / 15.0) * (_isDragging ? 4.0 : 1.8);
        _hop.Y = cheerRemaining > 0 ? -14 * Math.Abs(Math.Sin(cheerRemaining * 8)) : 0;

        if (!_sleeping && !_farewellStarted && _idleTick % 240 == 0 && !_bubble.IsVisible)
        {
            ShowBubble(_currentCharacter.Idle);
        }
    }

    private void Cheer()
    {
        if (_sleeping)
        {
            SetSleeping(false);
            return;
        }

        _cheerUntil = DateTime.UtcNow.AddSeconds(1.15);
        ShowBubble(_currentCharacter.Cheer);
    }

    private void SetSleeping(bool sleeping)
    {
        _sleeping = sleeping;
        _sleepBadge.IsVisible = sleeping;
        _cheerUntil = default;
        if (_sleepMenuItem is not null)
        {
            _sleepMenuItem.Header = sleeping ? "喚醒" : "睡一下";
        }
        ShowBubble(sleeping ? _currentCharacter.Sleep : _currentCharacter.Greeting);
    }

    private void OnAppChanged(AppWatchEvent watchEvent)
    {
        if (!_sleeping && !_farewellStarted)
        {
            ShowBubble(AppDialogue.For(_currentCharacter.Key, watchEvent), 3.4);
        }
    }

    private void OnWindowClosing(object? sender, WindowClosingEventArgs e)
    {
        if (_farewellDone)
        {
            return;
        }

        e.Cancel = true;
        if (_farewellStarted)
        {
            return;
        }

        _farewellStarted = true;
        _appWatcher.Dispose();
        ShowBubble(_currentCharacter.Farewell, 2.4);

        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.8) };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            _farewellDone = true;
            Close();
        };
        timer.Start();
    }

    private void ShowBubble(string message, double seconds = 2.4)
    {
        _bubbleText.Text = message;
        _bubble.IsVisible = true;
        _bubbleTimer.Stop();
        _bubbleTimer.Interval = TimeSpan.FromSeconds(seconds);
        _bubbleTimer.Start();
    }

    private void HideBubble()
    {
        _bubbleTimer.Stop();
        _bubble.IsVisible = false;
    }

    private void ResizePet(int stepDelta)
    {
        _sizeStep = Math.Clamp(_sizeStep + stepDelta, 0, SizeStepCount - 1);
        ApplySizeStep();
        KeepInsideScreen();
        UpdateResizeMenuState();
        AppSettings.SaveLastSize(Width, Height, _petImage.Width);
    }

    private void ApplySizeStep()
    {
        var progress = (double)_sizeStep / (SizeStepCount - 1);
        Width = Lerp(MinWindowWidth, MaxWindowWidth, progress);
        Height = Lerp(MinWindowHeight, MaxWindowHeight, progress);
        _petImage.Width = Lerp(MinPetSize, MaxPetSize, progress);
        _petImage.Height = Lerp(MinPetSize, MaxPetSize, progress);
    }

    private static double Lerp(double start, double end, double progress)
    {
        return start + (end - start) * progress;
    }

    private void UpdateResizeMenuState()
    {
        if (_biggerMenuItem is null || _smallerMenuItem is null)
        {
            return;
        }

        _biggerMenuItem.IsEnabled = _sizeStep < SizeStepCount - 1;
        _smallerMenuItem.IsEnabled = _sizeStep > 0;
    }

    private void MoveToLowerRight()
    {
        var screen = Screens.ScreenFromWindow(this) ?? Screens.Primary;
        if (screen is null)
        {
            return;
        }

        var workArea = screen.WorkingArea;
        Position = new PixelPoint(
            workArea.Right - WindowPixelWidth - 24,
            workArea.Bottom - WindowPixelHeight - 24);
    }

    private void KeepInsideScreen()
    {
        var screen = Screens.ScreenFromWindow(this) ?? Screens.Primary;
        if (screen is null)
        {
            return;
        }

        var workArea = screen.WorkingArea;
        Position = new PixelPoint(
            Math.Clamp(Position.X, workArea.X, Math.Max(workArea.X, workArea.Right - WindowPixelWidth)),
            Math.Clamp(Position.Y, workArea.Y, Math.Max(workArea.Y, workArea.Bottom - WindowPixelHeight)));
    }

    private int WindowPixelWidth => Math.Max(1, (int)Math.Ceiling(Bounds.Width * RenderScaling));

    private int WindowPixelHeight => Math.Max(1, (int)Math.Ceiling(Bounds.Height * RenderScaling));

    private static int RestoreSizeStep(double? savedPetSize)
    {
        if (savedPetSize is not double value || double.IsNaN(value) || double.IsInfinity(value))
        {
            return SizeStepCount - 1;
        }

        var clamped = Math.Clamp(value, MinPetSize, MaxPetSize);
        var bestStep = SizeStepCount - 1;
        var bestDistance = double.MaxValue;
        for (var i = 0; i < SizeStepCount; i++)
        {
            var petSize = Lerp(MinPetSize, MaxPetSize, (double)i / (SizeStepCount - 1));
            var distance = Math.Abs(petSize - clamped);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestStep = i;
            }
        }

        return bestStep;
    }

    private CharacterDefinition ResolveStartupCharacter(string? savedKey)
    {
        if (!string.IsNullOrWhiteSpace(savedKey))
        {
            foreach (var character in Characters)
            {
                if (string.Equals(character.Key, savedKey, StringComparison.OrdinalIgnoreCase))
                {
                    return character;
                }
            }
        }

        return Characters[0];
    }

    private void SwitchCharacter(CharacterDefinition character)
    {
        _petImage.Source = GetArtwork(character);
        _currentCharacter = character;
        SetSleeping(false);
        AppSettings.SaveLastCharacterKey(character.Key);
    }

    private IImage GetArtwork(CharacterDefinition character)
    {
        if (!_artworkCache.TryGetValue(character.Key, out var artwork))
        {
            artwork = CharacterArtwork.Load(character.Key);
            _artworkCache.Add(character.Key, artwork);
        }

        return artwork;
    }

    private readonly record struct CharacterDefinition(
        string DisplayName,
        string Key,
        string Greeting,
        string Cheer,
        string Sleep,
        string Farewell,
        string Idle);
}

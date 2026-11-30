using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace DesktopPetOrHuman;

public sealed partial class MainWindow : Window
{
    private const double MinWindowWidth = 150;
    private const double MinWindowHeight = 224;
    private const double MaxWindowWidth = 360;
    private const double MaxWindowHeight = 420;
    private const double MinPetSize = 115;
    private const double MaxPetSize = 285;
    private const int SizeStepCount = 5;

    private readonly AppSettings _settings;
    private readonly DispatcherTimer _idleTimer;
    private readonly DispatcherTimer _bubbleTimer;
    private readonly AppLaunchWatcher _appWatcher = new();
    internal static readonly CharacterDefinition[] Characters =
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
    private CompanionJournal? _journal;
    private Point? _pressOrigin;
    private PointerPressedEventArgs? _dragPress;
    private int _sizeStep;
    private int _idleTick;
    private bool _isDragging;
    private bool _farewellStarted;
    private bool _farewellDone;

    public MainWindow() : this(new AppSettings()) { }

    internal MainWindow(AppSettings preferences)
    {
        _settings = preferences;
        var settings = _settings.Load();
        _currentCharacter = ResolveStartupCharacter(settings.LastCharacterKey);
        _sizeStep = RestoreSizeStep(settings.PetSize);

        InitializeComponent();
        PetArt.Source = GetArtwork(_currentCharacter);
        PetArt.RenderTransform = new TransformGroup { Children = { _breathing, _tilt, _hop } };
        RenderOptions.SetBitmapInterpolationMode(PetArt, BitmapInterpolationMode.HighQuality);
        SpeechText.Text = _currentCharacter.Greeting;
        PetName.Text = _currentCharacter.DisplayName;
        ApplySizeStep();

        ContextRequested += (_, e) =>
        {
            OpenJournal();
            e.Handled = true;
        };

        _idleTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(90) };
        _idleTimer.Tick += (_, _) => AnimateIdle();
        _idleTimer.Start();

        _bubbleTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2.4) };
        _bubbleTimer.Tick += (_, _) => HideBubble();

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

    internal CharacterDefinition CurrentCharacter => _currentCharacter;
    internal bool Sleeping => _sleeping;
    internal int SizeStep => _sizeStep;
    internal string LatestMessage => SpeechText.Text ?? _currentCharacter.Greeting;

    private void OpenJournalClicked(object? sender, RoutedEventArgs e) => OpenJournal();

    private void OpenJournal()
    {
        if (_farewellStarted) return;
        if (_journal is not null)
        {
            _journal.Activate();
            return;
        }
        _journal = new CompanionJournal();
        _journal.Closed += (_, _) => _journal = null;
        _journal.PlaceNearPet(this);
        _journal.Show(this);
    }

    private void PetPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        _pressOrigin = e.GetPosition(this);
        _dragPress = e;
    }

    private void PetMoved(object? sender, PointerEventArgs e)
    {
        if (_pressOrigin is not { } origin || _dragPress is not { } press ||
            !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        var delta = e.GetPosition(this) - origin;
        if (Math.Abs(delta.X) < 4 && Math.Abs(delta.Y) < 4) return;

        _pressOrigin = null;
        _dragPress = null;
        _isDragging = true;
        BeginMoveDrag(press);
    }

    private void EndDrag()
    {
        _dragPress = null;
        _pressOrigin = null;
        _isDragging = false;
    }

    private void PetReleased(object? sender, PointerReleasedEventArgs e) => EndDrag();
    private void PetCaptureLost(object? sender, PointerCaptureLostEventArgs e) => EndDrag();
    private void PetDoubleTapped(object? sender, TappedEventArgs e) => Cheer();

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

        if (!_sleeping && !_farewellStarted && _idleTick % 240 == 0 && !SpeechBubble.IsVisible)
        {
            ShowBubble(_currentCharacter.Idle);
        }
    }

    internal void Cheer()
    {
        if (_sleeping)
        {
            SetSleeping(false);
            return;
        }

        _cheerUntil = DateTime.UtcNow.AddSeconds(1.15);
        ShowBubble(_currentCharacter.Cheer);
    }

    internal void SetSleeping(bool sleeping)
    {
        _sleeping = sleeping;
        SleepBadge.IsVisible = sleeping;
        _cheerUntil = default;
        PetStatusDot.Fill = sleeping ? Brush.Parse("#AB8955") : (IBrush?)this.FindResource("Forest");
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
        _journal?.Close();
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
        SpeechText.Text = message;
        _journal?.Refresh();
        SpeechBubble.IsVisible = true;
        _bubbleTimer.Stop();
        _bubbleTimer.Interval = TimeSpan.FromSeconds(seconds);
        _bubbleTimer.Start();
    }

    private void HideBubble()
    {
        _bubbleTimer.Stop();
        SpeechBubble.IsVisible = false;
    }

    internal void SetSizeStep(int step)
    {
        _sizeStep = Math.Clamp(step, 0, SizeStepCount - 1);
        ApplySizeStep();
        KeepInsideScreen();
        _journal?.Refresh();
        _settings.SaveLastSize(Width, Height, PetArt.Width);
    }

    private void ApplySizeStep()
    {
        var progress = (double)_sizeStep / (SizeStepCount - 1);
        Width = Lerp(MinWindowWidth, MaxWindowWidth, progress);
        Height = Lerp(MinWindowHeight, MaxWindowHeight, progress);
        PetArt.Width = Lerp(MinPetSize, MaxPetSize, progress);
        PetArt.Height = Lerp(MinPetSize, MaxPetSize, progress);
    }

    private static double Lerp(double start, double end, double progress)
    {
        return start + (end - start) * progress;
    }

    internal void MoveToLowerRight()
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

    private int WindowPixelWidth => Math.Max(1, (int)Math.Ceiling(Width * RenderScaling));

    private int WindowPixelHeight => Math.Max(1, (int)Math.Ceiling(Height * RenderScaling));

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

    internal void SwitchCharacter(CharacterDefinition character)
    {
        PetArt.Source = GetArtwork(character);
        _currentCharacter = character;
        PetName.Text = character.DisplayName;
        SetSleeping(false);
        _settings.SaveLastCharacterKey(character.Key);
    }

    internal Bitmap GetArtwork(CharacterDefinition character)
    {
        if (!_artworkCache.TryGetValue(character.Key, out var artwork))
        {
            artwork = CharacterArtwork.Load(character.Key);
            _artworkCache.Add(character.Key, artwork);
        }

        return artwork;
    }

    internal readonly record struct CharacterDefinition(
        string DisplayName,
        string Key,
        string Greeting,
        string Cheer,
        string Sleep,
        string Farewell,
        string Idle);
}

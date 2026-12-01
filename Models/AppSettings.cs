using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace RoAura.Models;

public sealed class AppSettings : INotifyPropertyChanged
{
    private bool _showShortNames = true;
    private bool _showReadyText = true;
    private double _iconSize = 72;
    private double _iconOpacity = 1;
    private bool _packetCaptureEnabled = true;
    private bool _autoDetectConnection = true;
    private string _packetServerAddress = "";
    private int _packetServerPort = 1;
    private uint _packetPlayerAid;
    private string _packetCaptureStateText = "Пакеты: запуск…";
    private string _packetCaptureStateKind = "Searching";
    private double _notificationX = 900;
    private double _notificationY = 250;
    private double _notificationSize = 72;
    private double _notificationGap = 10;
    private string _language = "ru";
    private string _applicationTheme="Light",_gameOverlayTheme="Application";
    private string _settingsHotkey = "F8";
    private string _overlaysHotkey = "F9";
    private string _finishMoveHotkey = "Escape";
    private string _timersHotkey = "F10";
    private string _databaseHotkey = "F7";
    private string _hoverItemCatalogHotkey = "Ctrl+Shift+F";
    private string _hoverItemSellHotkey = "Ctrl+Shift+G";
    private string _hoverItemBuyHotkey = "Ctrl+Shift+H";
    private string _questBrowserHotkey = "F6";
    private string _questTrackerHotkey = "F5";
    private string _pauseSessionHotkey = "Pause";
    private string _startSessionHotkey = "None";
    private string _interfaceLayoutHotkey = "None";
    private string _addMvpTimerHotkey = "F4";
    private string _restartMvpTimer1Hotkey = "None";
    public string RestartMvpTimer1Hotkey { get => _restartMvpTimer1Hotkey; set => Set(ref _restartMvpTimer1Hotkey, NormalizeHotkey(value, "None")); }
    private string _restartMvpTimer2Hotkey = "None";
    public string RestartMvpTimer2Hotkey { get => _restartMvpTimer2Hotkey; set => Set(ref _restartMvpTimer2Hotkey, NormalizeHotkey(value, "None")); }
    private string _restartMvpTimer3Hotkey = "None";
    public string RestartMvpTimer3Hotkey { get => _restartMvpTimer3Hotkey; set => Set(ref _restartMvpTimer3Hotkey, NormalizeHotkey(value, "None")); }
    private string _restartMvpTimer4Hotkey = "None";
    public string RestartMvpTimer4Hotkey { get => _restartMvpTimer4Hotkey; set => Set(ref _restartMvpTimer4Hotkey, NormalizeHotkey(value, "None")); }
    private string _restartMvpTimer5Hotkey = "None";
    public string RestartMvpTimer5Hotkey { get => _restartMvpTimer5Hotkey; set => Set(ref _restartMvpTimer5Hotkey, NormalizeHotkey(value, "None")); }
    private string _restartMvpTimer6Hotkey = "None";
    public string RestartMvpTimer6Hotkey { get => _restartMvpTimer6Hotkey; set => Set(ref _restartMvpTimer6Hotkey, NormalizeHotkey(value, "None")); }
    private string _restartMvpTimer7Hotkey = "None";
    public string RestartMvpTimer7Hotkey { get => _restartMvpTimer7Hotkey; set => Set(ref _restartMvpTimer7Hotkey, NormalizeHotkey(value, "None")); }
    private string _restartMvpTimer8Hotkey = "None";
    public string RestartMvpTimer8Hotkey { get => _restartMvpTimer8Hotkey; set => Set(ref _restartMvpTimer8Hotkey, NormalizeHotkey(value, "None")); }
    private string _restartMvpTimer9Hotkey = "None";
    public string RestartMvpTimer9Hotkey { get => _restartMvpTimer9Hotkey; set => Set(ref _restartMvpTimer9Hotkey, NormalizeHotkey(value, "None")); }
    private string _restartMvpTimer10Hotkey = "None";
    public string RestartMvpTimer10Hotkey { get => _restartMvpTimer10Hotkey; set => Set(ref _restartMvpTimer10Hotkey, NormalizeHotkey(value, "None")); }
    private string _restartMvpTimer11Hotkey = "None";
    public string RestartMvpTimer11Hotkey { get => _restartMvpTimer11Hotkey; set => Set(ref _restartMvpTimer11Hotkey, NormalizeHotkey(value, "None")); }
    private string _restartMvpTimer12Hotkey = "None";
    public string RestartMvpTimer12Hotkey { get => _restartMvpTimer12Hotkey; set => Set(ref _restartMvpTimer12Hotkey, NormalizeHotkey(value, "None")); }
    public double? MvpAddWindowX { get; set; }
    public double? MvpAddWindowY { get; set; }
    private bool _sessionPaused;
    [JsonIgnore] public bool SessionPaused { get => _sessionPaused; set => Set(ref _sessionPaused, value); }
    public string PauseSessionHotkey { get => _pauseSessionHotkey; set => Set(ref _pauseSessionHotkey, NormalizeHotkey(value, "Pause")); }
    public string StartSessionHotkey { get => _startSessionHotkey; set => Set(ref _startSessionHotkey, NormalizeHotkey(value, "None")); }
    public string InterfaceLayoutHotkey { get => _interfaceLayoutHotkey; set => Set(ref _interfaceLayoutHotkey, NormalizeHotkey(value, "None")); }
    public string AddMvpTimerHotkey { get => _addMvpTimerHotkey; set => Set(ref _addMvpTimerHotkey, NormalizeHotkey(value, "F4")); }
    [JsonIgnore] public bool HotkeyConflicts => new[] { SettingsHotkey, OverlaysHotkey, FinishMoveHotkey, TimersHotkey, DatabaseHotkey,
        QuestBrowserHotkey, QuestTrackerHotkey, PauseSessionHotkey, StartSessionHotkey, AddMvpTimerHotkey, InterfaceLayoutHotkey }
        .Concat(Services.MvpTimerHotkeys.Keys(this)).Concat([HoverItemCatalogHotkey, HoverItemSellHotkey, HoverItemBuyHotkey]).Where(value => Services.HotkeyChord.TryParse(value,out _)).Select(Services.HotkeyChord.Canonical).GroupBy(value=>value).Any(group=>group.Count()>1);
    [JsonIgnore] public bool FarmingHotkeyConflict => Services.FarmingHotkeys.HasConflict(this);
    private double _marketBackgroundRefreshMinutes = 10;
    private int _marketWatchHistoryRetentionDays = 30;
    private bool _timersOverlayVisible = true;
    private double _timersX = 1180;
    private double _timersY = 180;
    private double _timersTextSize = 24;
    private double _timersGap = 6;
    private string _timersTextColor = "#FFFFFFFF";
    private bool _timersShowBackground = true;
    private string _timersBackgroundColor = "#FF11141B";
    private double _timersBackgroundOpacityPercent = 69;
    private bool _timersShowBorder = true;
    private string _timersBorderColor = "#B8C5CBD4";
    private double _timersBorderThickness = 1;
    private bool _rewardsEnabled = true;
    private bool _showJobExperience;
    private double _rateStatisticsRefreshSeconds = 5;
    private string _lootDatabaseVersion = GameDatabaseVersion.Rtm;
    private string _mvpDatabaseVersion = GameDatabaseVersion.Rtm;
    private string _serverProfile = GameServerProfile.Rtm;
    private int _goldGoblinOverchargeLevel;
    private bool _showLootZenyPrice;
    private bool _includeGoldGoblinInZenyPerHour;
    private volatile bool _trackSteal;

    public int SettingsVersion { get; set; }
    public bool OverlayCoordinatesRelativeToGame { get; set; }
    public string ServerProfile
    {
        get => _serverProfile;
        set
        {
            var normalized = GameServerProfile.Normalize(value);
            if (_serverProfile != normalized)
            {
                Set(ref _serverProfile, normalized);
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SupportsStealTracking)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SupportsMarket)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SupportsMarketWatch)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ActiveMarketWatchRules)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ActiveMvpTimers)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ActiveTimerTabView)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ActiveGoldGoblinPriceRules)));
            }
        }
    }

    [JsonIgnore] public bool SupportsStealTracking => ServerProfile == GameServerProfile.RagnarokPlus;
    [JsonIgnore] public bool SupportsMarket => GameServerProfile.SupportsMarket(ServerProfile);
    [JsonIgnore] public bool SupportsMarketWatch => GameServerProfile.SupportsMarketWatch(ServerProfile);

    private bool _enabled = true;
    public bool Enabled { get => _enabled; set => Set(ref _enabled, value); }
    public bool OnlyWhenGameIsActive { get; set; } = true;
    public bool ShowShortNames { get => _showShortNames; set => Set(ref _showShortNames, value); }
    public bool ShowReadyText { get => _showReadyText; set => Set(ref _showReadyText, value); }
    public double IconSize { get => _iconSize; set => Set(ref _iconSize, Math.Clamp(value, 40, 128)); }
    public double IconOpacity { get => _iconOpacity; set => Set(ref _iconOpacity, Math.Clamp(value, 0.2, 1)); }
    public bool PacketCaptureEnabled { get => _packetCaptureEnabled; set => Set(ref _packetCaptureEnabled, value); }
    public bool AutoDetectConnection { get => _autoDetectConnection; set => Set(ref _autoDetectConnection, value); }
    public string PacketServerAddress { get => _packetServerAddress; set => Set(ref _packetServerAddress, value?.Trim() ?? ""); }
    public int PacketServerPort { get => _packetServerPort; set => Set(ref _packetServerPort, Math.Clamp(value, 1, 65535)); }
    public uint PacketPlayerAid { get => _packetPlayerAid; set => Set(ref _packetPlayerAid, value); }
    public double NotificationX { get => _notificationX; set => Set(ref _notificationX, value); }
    public double NotificationY { get => _notificationY; set => Set(ref _notificationY, value); }
    public double NotificationSize { get => _notificationSize; set => Set(ref _notificationSize, Math.Clamp(value, 40, 180)); }
    public double NotificationGap { get => _notificationGap; set => Set(ref _notificationGap, Math.Clamp(value, 0, 40)); }
    public string ApplicationTheme {get=>_applicationTheme;set=>Set(ref _applicationTheme,Services.AppearanceService.NormalizeApplication(value));}
    public string GameOverlayTheme {get=>_gameOverlayTheme;set=>Set(ref _gameOverlayTheme,Services.AppearanceService.NormalizeOverlays(value));}
    private string _tableDensity = "Standard";
    private int _serverUtcOffsetMinutes;
    public int ServerUtcOffsetMinutes
    {
        get => _serverUtcOffsetMinutes;
        set => Set(ref _serverUtcOffsetMinutes, Math.Clamp(value, -720, 840) / 15 * 15);
    }

    public string TableDensity
    {
        get => _tableDensity;
        set => Set(ref _tableDensity, value is "Compact" or "Spacious" ? value : "Standard");
    }
    public string Language { get => _language; set => Set(ref _language, value is "en" ? "en" : "ru"); }
    public string SettingsHotkey { get => _settingsHotkey; set => Set(ref _settingsHotkey, NormalizeHotkey(value, "F8")); }
    public string OverlaysHotkey { get => _overlaysHotkey; set => Set(ref _overlaysHotkey, NormalizeHotkey(value, "F9")); }
    public string FinishMoveHotkey { get => _finishMoveHotkey; set => Set(ref _finishMoveHotkey, NormalizeHotkey(value, "Escape")); }
    public string TimersHotkey { get => _timersHotkey; set => Set(ref _timersHotkey, NormalizeHotkey(value, "F10")); }
    public string DatabaseHotkey { get => _databaseHotkey; set => Set(ref _databaseHotkey, NormalizeHotkey(value, "F7")); }
    public string HoverItemCatalogHotkey { get => _hoverItemCatalogHotkey; set => Set(ref _hoverItemCatalogHotkey, NormalizeHotkey(value, "None")); }
    public string HoverItemSellHotkey { get => _hoverItemSellHotkey; set => Set(ref _hoverItemSellHotkey, NormalizeHotkey(value, "None")); }
    public string HoverItemBuyHotkey { get => _hoverItemBuyHotkey; set => Set(ref _hoverItemBuyHotkey, NormalizeHotkey(value, "None")); }
    public string QuestBrowserHotkey { get => _questBrowserHotkey; set => Set(ref _questBrowserHotkey, NormalizeHotkey(value,"F6")); }
    public string QuestTrackerHotkey { get => _questTrackerHotkey; set => Set(ref _questTrackerHotkey, NormalizeHotkey(value,"F5")); }
    [JsonIgnore] public bool QuestHotkeyConflict { get { var enabled=Services.QuestHotkeys.Enabled(this); return !enabled.Browser || !enabled.Tracker; } }
    public int MarketWatchHistoryRetentionDays
    {
        get => _marketWatchHistoryRetentionDays;
        set => Set(ref _marketWatchHistoryRetentionDays, Math.Clamp(value, 1, 3650));
    }
    public double MarketBackgroundRefreshMinutes
    {
        get => _marketBackgroundRefreshMinutes;
        set => Set(ref _marketBackgroundRefreshMinutes, double.IsFinite(value) ? Math.Clamp(value, 1, 1440) : 10);
    }
    public bool TimersOverlayVisible { get => _timersOverlayVisible; set => Set(ref _timersOverlayVisible, value); }
    public double TimersX { get => _timersX; set => Set(ref _timersX, value); }
    public double TimersY { get => _timersY; set => Set(ref _timersY, value); }
    public double TimersTextSize { get => _timersTextSize; set => Set(ref _timersTextSize, Math.Clamp(value, 10, 72)); }
    private double _timerSecondsThresholdMinutes;
    public double TimerSecondsThresholdMinutes
    {
        get => _timerSecondsThresholdMinutes;
        set => Set(ref _timerSecondsThresholdMinutes, double.IsFinite(value) ? Math.Clamp(value, 0, 1440) : 0);
    }

    private string _timerRouteSummary = "";
    [JsonIgnore]
    public string TimerRouteSummary
    {
        get => _timerRouteSummary;
        internal set => Set(ref _timerRouteSummary, value);
    }

    public double TimersGap { get => _timersGap; set => Set(ref _timersGap, Math.Clamp(value, 0, 40)); }
    private string _timersWindowColor = "#FFFFCE60";
    private string _timersCompletedColor = "#FF9DE8A3";
    public string TimersWindowColor { get => _timersWindowColor; set => Set(ref _timersWindowColor, value); }
    public string TimersCompletedColor { get => _timersCompletedColor; set => Set(ref _timersCompletedColor, value); }
    public string TimersTextColor { get => _timersTextColor; set => Set(ref _timersTextColor, value); }
    public Dictionary<int, EquipmentGroupLayout> EquipmentGroupLayouts { get; set; } = [];
    private bool _timersShowIcon = true;
    public bool TimersShowIcon { get => _timersShowIcon; set => Set(ref _timersShowIcon, value); }
    private bool _timersShowName = true;
    public bool TimersShowName { get => _timersShowName; set => Set(ref _timersShowName, value); }
    private bool _timersShowMap = true;
    public bool TimersShowMap { get => _timersShowMap; set => Set(ref _timersShowMap, value); }
    private bool _timersPopupIcon;
    public bool TimersPopupIcon { get => _timersPopupIcon; set => Set(ref _timersPopupIcon, value); }
    private bool _timersPopupName;
    public bool TimersPopupName { get => _timersPopupName; set => Set(ref _timersPopupName, value); }
    private bool _timersPopupMap;
    public bool TimersPopupMap { get => _timersPopupMap; set => Set(ref _timersPopupMap, value); }

    public bool TimersShowBackground { get => _timersShowBackground; set => Set(ref _timersShowBackground, value); }
    public string TimersBackgroundColor { get => _timersBackgroundColor; set => Set(ref _timersBackgroundColor, value); }
    public double TimersBackgroundOpacityPercent { get => _timersBackgroundOpacityPercent; set => Set(ref _timersBackgroundOpacityPercent, Math.Clamp(value, 0, 100)); }
    public bool TimersShowBorder { get => _timersShowBorder; set => Set(ref _timersShowBorder, value); }
    public string TimersBorderColor { get => _timersBorderColor; set => Set(ref _timersBorderColor, value); }
    public double TimersBorderThickness { get => _timersBorderThickness; set => Set(ref _timersBorderThickness, Math.Clamp(value, 0, 10)); }
    public bool RewardsEnabled { get => _rewardsEnabled; set => Set(ref _rewardsEnabled, value); }
    public bool ShowJobExperience { get => _showJobExperience; set => Set(ref _showJobExperience, value); }
    public Dictionary<string, OverlayPanelPreference> OverlayPanels { get; set; } = [];
    public Dictionary<string, double[]> TableColumnWidths { get; set; } = [];

    public bool TrackSteal
    {
        get => _trackSteal;
        set
        {
            if (_trackSteal == value) return;
            _trackSteal = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TrackSteal)));
        }
    }

    public int GoldGoblinOverchargeLevel { get => _goldGoblinOverchargeLevel; set => Set(ref _goldGoblinOverchargeLevel, Math.Clamp(value, 0, 10)); }
    public bool ShowLootZenyPrice { get => _showLootZenyPrice; set => Set(ref _showLootZenyPrice, value); }
    public bool IncludeGoldGoblinInZenyPerHour { get => _includeGoldGoblinInZenyPerHour; set => Set(ref _includeGoldGoblinInZenyPerHour, value); }
    private bool _goldGoblinIgnoreZenyIncome;
    public bool GoldGoblinIgnoreZenyIncome { get => _goldGoblinIgnoreZenyIncome; set => Set(ref _goldGoblinIgnoreZenyIncome, value); }
    private bool _showExperienceBars;
    private bool _showJobExperienceBar = true;
    private double _experienceBarWidth = 520;
    private double _experienceBarHeight = 24;
    private double _experienceBarsX = 20;
    private double _experienceBarsY = 180;

    public bool ShowExperienceBars { get => _showExperienceBars; set => Set(ref _showExperienceBars, value); }
    public bool ShowJobExperienceBar { get => _showJobExperienceBar; set => Set(ref _showJobExperienceBar, value); }
    public double ExperienceBarWidth
    {
        get => _experienceBarWidth;
        set { if (double.IsFinite(value)) Set(ref _experienceBarWidth, Math.Clamp(value, 180, 2000)); }
    }
    public double ExperienceBarHeight
    {
        get => _experienceBarHeight;
        set { if (double.IsFinite(value)) Set(ref _experienceBarHeight, Math.Clamp(value, 12, 120)); }
    }
    public double ExperienceBarsX
    {
        get => _experienceBarsX;
        set { if (double.IsFinite(value)) Set(ref _experienceBarsX, Math.Max(0, value)); }
    }
    public double ExperienceBarsY
    {
        get => _experienceBarsY;
        set { if (double.IsFinite(value)) Set(ref _experienceBarsY, Math.Max(0, value)); }
    }

    public double RateStatisticsRefreshSeconds
    {
        get => _rateStatisticsRefreshSeconds;
        set => Set(ref _rateStatisticsRefreshSeconds, Math.Clamp(value, 1, 60));
    }
    public string LootDatabaseVersion
    {
        get => _lootDatabaseVersion;
        set => Set(ref _lootDatabaseVersion, GameDatabaseVersion.Normalize(value));
    }
    public string MvpDatabaseVersion
    {
        get => _mvpDatabaseVersion;
        set => Set(ref _mvpDatabaseVersion, GameDatabaseVersion.Normalize(value));
    }

    [JsonIgnore]
    public IReadOnlyList<string> GameDatabaseVersions { get; } =
        [GameDatabaseVersion.Rtm, GameDatabaseVersion.SpringRo, GameDatabaseVersion.Toc];

    [JsonIgnore]
    public string PacketCaptureStateText { get => _packetCaptureStateText; set => Set(ref _packetCaptureStateText, value); }
    [JsonIgnore]
    public string PacketCaptureStateKind { get => _packetCaptureStateKind; private set => Set(ref _packetCaptureStateKind, value); }

    public void UpdatePacketCaptureState(string state)
    {
        var normalized = state.ToLowerInvariant();
        var error = normalized.Contains("ошибка") || normalized.Contains("error") ||
                    normalized.Contains("не установлен") || normalized.Contains("not installed") ||
                    normalized.Contains("не нашёл") || normalized.Contains("found no") ||
                    normalized.Contains("не удалось") || normalized.Contains("could not") ||
                    normalized.Contains("разрядност") || normalized.Contains("architecture") ||
                    normalized.Contains("только в windows") || normalized.Contains("windows only") || normalized.Contains("only on windows");
        PacketCaptureStateKind = error
            ? "Error"
            : normalized is "пакеты: захват работает" or "packets: capture is active" ||
              normalized.StartsWith("пакеты: слушаю", StringComparison.Ordinal) ||
              normalized.StartsWith("packets: listening", StringComparison.Ordinal)
            ? "Ready"
            : normalized.Contains("подключ") || normalized.Contains("connecting") || normalized.Contains("запуск") || normalized.Contains("restarting")
                ? "Searching"
                : normalized.Contains("отключ") || normalized.Contains("disabled")
                    ? "Warning"
                    : "Error";
        if (PacketCaptureStateKind == "Ready")
            RefreshPacketCaptureStateLanguage();
        else
            PacketCaptureStateText = state;
    }

    public void RefreshPacketCaptureStateLanguage()
    {
        PacketCaptureStateText = PacketCaptureStateKind switch
        {
            "Ready" => Language == "en" ? "Packets: capture is active" : "Пакеты: захват работает",
            "Searching" => Language == "en" ? "Packets: connecting to Npcap…" : "Пакеты: подключение к Npcap…",
            "Warning" => Language == "en" ? "Packets: disabled" : "Пакеты: отключены",
            _ => Language == "en" ? "Packets: connection error" : "Пакеты: ошибка подключения"
        };
    }
    private List<string> _allowedProcesses = ["PRM", "Refuge", "ragexe", "RagexeRE"];
    public List<string> AllowedProcesses
    {
        get => _allowedProcesses;
        set
        {
            var incoming = value ?? [];
            if (_allowedProcesses.SequenceEqual(incoming, StringComparer.OrdinalIgnoreCase)) return;
            Set(ref _allowedProcesses, incoming);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AllowedProcessesText)));
        }
    }
    [JsonIgnore] public string AllowedProcessesText
    {
        get => string.Join(", ", AllowedProcesses);
        set => AllowedProcesses = (value ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }
    public HashSet<string> RemovedCharacterKeys { get; set; } = [];
    public ObservableCollection<CharacterProfile> Characters { get; set; } = [];
    public QuestOverlaySettings QuestOverlay { get; set; } = new();
    public ObservableCollection<NavigationPreference> NavigationSections { get; set; } = new(
        Enum.GetValues<AppFeature>().Where(f => f is not (AppFeature.Home or AppFeature.Settings))
            .Select(f => new NavigationPreference { Feature = f }));
    public void EnsureNavigationSections()
    {
        foreach (var feature in Enum.GetValues<AppFeature>().Where(f => f is not (AppFeature.Home or AppFeature.Settings)))
            if (!NavigationSections.Any(p => p.Feature == feature)) NavigationSections.Add(new NavigationPreference { Feature = feature });
    }
    public bool IsNavigationVisible(AppFeature feature) => feature is AppFeature.Home or AppFeature.Settings || NavigationSections.FirstOrDefault(p => p.Feature == feature)?.Visible != false;
    public ObservableCollection<SkillAura> Skills { get; set; } = [];
    public ObservableCollection<CooldownGroupSettings> CooldownGroups { get; set; } = [];

    public ObservableCollection<TrackedEffect> Effects { get; set; } = [];

    public ObservableCollection<ReminderItem> Reminders { get; set; } = [];
    public ObservableCollection<EquipmentTracker> Equipment { get; set; } = [];
    public ObservableCollection<MvpTimer> TocMvpTimers { get; set; } = [];
    public ObservableCollection<string> TimerTabs { get; set; } = ["MVP"];

    private int _activeTimerTab;
    public int ActiveTimerTab
    {
        get => Math.Clamp(_activeTimerTab, 0, Math.Max(0, Math.Min(3, TimerTabs?.Count ?? 0) - 1));
        set
        {
            var normalized = Math.Clamp(value, 0, 2);
            if (_activeTimerTab == normalized) return;
            Set(ref _activeTimerTab, normalized);
            _timerTabView?.Refresh();
        }
    }

    private System.Windows.Data.ListCollectionView? _timerTabView;
    [JsonIgnore]
    public System.Windows.Data.ListCollectionView ActiveTimerTabView
    {
        get
        {
            if (_timerTabView?.SourceCollection == ActiveMvpTimers) return _timerTabView;
            _timerTabView = new System.Windows.Data.ListCollectionView(ActiveMvpTimers)
            {
                Filter = item => item is MvpTimer timer && EffectiveTimerTab(timer) == ActiveTimerTab
            };
            _timerTabView.LiveFilteringProperties.Add(nameof(MvpTimer.TabIndex));
            _timerTabView.IsLiveFiltering = true;
            return _timerTabView;
        }
    }

    internal int EffectiveTimerTab(MvpTimer timer) => timer.TabIndex < Math.Min(3, TimerTabs?.Count ?? 0) ? timer.TabIndex : 0;

    [JsonIgnore] public ObservableCollection<MvpTimer> ActiveMvpTimers => ServerProfile == GameServerProfile.Toc ? TocMvpTimers : MvpTimers;
    public ObservableCollection<GoldGoblinPriceRule> TocGoldGoblinPriceRules { get; set; } = [];
    public ObservableCollection<GoldGoblinPriceRule> RagnarokPlusGoldGoblinPriceRules { get; set; } = [];
    [JsonIgnore] public ObservableCollection<GoldGoblinPriceRule> ActiveGoldGoblinPriceRules => ServerProfile switch
    {
        GameServerProfile.Toc => TocGoldGoblinPriceRules,
        GameServerProfile.RagnarokPlus => RagnarokPlusGoldGoblinPriceRules,
        _ => GoldGoblinPriceRules
    };
    public ObservableCollection<MvpTimer> MvpTimers { get; set; } = [];
    public ObservableCollection<BuffPanelGroup> BuffPanelGroups { get; set; } = [];
    public Dictionary<int, int> RagnarokPlusCraftStock { get; set; } = [];
    public Dictionary<string, List<DatabaseFavoriteList>> DatabaseFavoriteLists { get; set; } = [];
    public double StorageDetailWidth { get; set; } = 300;
    public int StorageCraftThreshold { get; set; } = 60;
    public int StorageOvercharge { get; set; }
    public HashSet<int> StoragePinnedItems { get; set; } = [];
    public ObservableCollection<LootList> LootLists { get; set; } = [];
    public LootListTrackerSettings LootListTracker { get; set; } = new();
    public double GoldGoblinEditorRatio { get; set; }
    public double GoldGoblinLootListEditorRatio { get; set; }
    public Dictionary<string, HashSet<int>> WantedLootByServer { get; set; } = [];

    public ObservableCollection<RewardChannelSettings> RewardChannels { get; set; } =
    [
        new() { Kind = RewardKind.Loot, GroupNumber = 1, Order = 1, TextColor = "#FFFFD45C" },
        new() { Kind = RewardKind.Zeny, GroupNumber = 1, Order = 2, TextColor = "#FFFFE16A" },
        new() { Kind = RewardKind.Experience, GroupNumber = 1, Order = 3, TextColor = "#FF6FD8FF" }
    ];
    public ObservableCollection<RewardGroupSettings> RewardGroups { get; set; } =
    [
        new() { GroupNumber = 1, X = 1050, Y = 280 }
    ];
    public ObservableCollection<RateIndicatorSettings> RateIndicators { get; set; } =
    [
        new() { Kind = RateIndicatorKind.XpPerHour, X = 1050, Y = 410, TextColor = "#FF6FD8FF" },
        new() { Kind = RateIndicatorKind.TimeToLevel, X = 1050, Y = 442, TextColor = "#FFFFFFFF" },
        new() { Kind = RateIndicatorKind.TimeToJobLevel, X = 1050, Y = 474, TextColor = "#FFC9A7FF" },
        new() { Kind = RateIndicatorKind.ZenyPerHour, X = 1050, Y = 506, TextColor = "#FFFFE16A" },
        new() { Kind = RateIndicatorKind.ZenyTotal, X = 1050, Y = 538, TextColor = "#FFFFD45C" },
        new() { Kind = RateIndicatorKind.SessionTime, X = 1050, Y = 570, TextColor = "#FFFFFFFF" },
        new() { Kind = RateIndicatorKind.TotalBaseExperience, Enabled = false, X = 1050, Y = 602, TextColor = "#FF6FD8FF" },
        new() { Kind = RateIndicatorKind.TotalJobExperience, Enabled = false, X = 1050, Y = 634, TextColor = "#FFC9A7FF" }
    ];
    public ObservableCollection<MarketWatchRule> MarketWatchRules { get; set; } = [];
    public ObservableCollection<MarketWatchRule> RagnarokPlusMarketWatchRules { get; set; } = [];
    [JsonIgnore] public ObservableCollection<MarketWatchRule> ActiveMarketWatchRules =>
        ServerProfile == GameServerProfile.RagnarokPlus ? RagnarokPlusMarketWatchRules : MarketWatchRules;
    public MarketWatchNotificationSettings MarketWatchNotifications { get; set; } = new();
    [JsonIgnore] public ObservableCollection<MarketWatchNotification> ActiveMarketNotifications { get; } = [];
    public ObservableCollection<GoldGoblinPriceRule> GoldGoblinPriceRules { get; set; } = [];

    [JsonIgnore]
    public IReadOnlyList<string> HotkeyChoices { get; } =
    [
        "F1", "F2", "F3", "F4", "F5", "F6", "F7", "F8", "F9", "F10", "F11", "F12",
        "Insert", "Delete", "Home", "End", "PageUp", "PageDown", "Pause", "Escape"
    ];

    [JsonIgnore]
    public ObservableCollection<EffectNotification> ActiveNotifications { get; } = [];

    public event PropertyChangedEventHandler? PropertyChanged;

    public void NotifySettingsApplied()
    {
        // Some persisted fields are auto-properties; refresh their bindings too.
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
    }

    public void SyncCooldownGroups()
    {
        var numbers = Skills.Select(skill => Math.Max(1, skill.GroupNumber)).Distinct().OrderBy(number => number).ToList();
        if (numbers.Count == 0) numbers.Add(1);
        foreach (var number in numbers)
        {
            if (CooldownGroups.Any(group => group.GroupNumber == number)) continue;
            CooldownGroups.Add(new CooldownGroupSettings
            {
                GroupNumber = number,
                Name = number == 1 ? "Основная панель" : $"Группа {number}"
            });
        }
        foreach (var group in CooldownGroups)
        {
            group.Skills.Clear();
            foreach (var skill in Skills.Where(skill => Math.Max(1, skill.GroupNumber) == group.GroupNumber))
                group.Skills.Add(skill);
        }
    }

    public void SyncBuffPanelGroups()
    {
        var members = Effects.Where(effect => effect.ShowOnBuffPanel && effect.GroupNumber > 0)
            .ToLookup(effect => effect.GroupNumber);

        foreach (var number in members.Select(group => group.Key).Order())
        {
            if (BuffPanelGroups.Any(group => group.GroupNumber == number)) continue;
            BuffPanelGroups.Add(new BuffPanelGroup
            {
                GroupNumber = number,
                X = 900,
                Y = 360 + BuffPanelGroups.Count * 58
            });
        }

        foreach (var group in BuffPanelGroups)
        {
            var ordered = members[group.GroupNumber].Where(effect => effect.Enabled)
                .OrderBy(effect => effect.BuffPanelOrder).ToArray();
            if (group.Effects.SequenceEqual(ordered)) continue;
            group.Effects.Clear();
            foreach (var effect in ordered) group.Effects.Add(effect);
        }
    }

    internal bool RemoveBuffPanel(BuffPanelGroup group)
    {
        if (!BuffPanelGroups.Contains(group)) return false;
        foreach (var effect in Effects.Where(effect => effect.GroupNumber == group.GroupNumber))
        {
            effect.ShowOnBuffPanel = false;
            effect.BuffPanelOrder = 0;
        }

        OverlayPanels.Remove($"buff:{group.GroupNumber}");
        return BuffPanelGroups.Remove(group);
    }

    internal bool MoveBuffPanelEffect(BuffPanelGroup group, TrackedEffect effect, int destination)
    {
        var source = group.Effects.IndexOf(effect);
        if (source < 0 || destination < 0 || destination >= group.Effects.Count || source == destination)
            return false;

        var ordered = Effects.Where(member => member.ShowOnBuffPanel && member.GroupNumber == group.GroupNumber)
            .OrderBy(member => member.BuffPanelOrder).ToList();
        var target = ordered.IndexOf(group.Effects[destination]);
        ordered.Remove(effect);
        ordered.Insert(target, effect);
        for (var index = 0; index < ordered.Count; index++)
            ordered[index].BuffPanelOrder = index - ordered.Count;
        group.Effects.Move(source, destination);
        return true;
    }

    public void SyncRewardGroups()
    {
        AddMissingRewardChannel(RewardKind.Loot, 1, "#FFFFD45C");
        AddMissingRewardChannel(RewardKind.Zeny, 2, "#FFFFE16A");
        AddMissingRewardChannel(RewardKind.Experience, 3, "#FF6FD8FF");

        var groupNumbers = RewardChannels.Where(channel => channel.Enabled)
            .Select(channel => channel.GroupNumber).Distinct().OrderBy(number => number).ToList();
        foreach (var number in groupNumbers)
        {
            if (RewardGroups.Any(group => group.GroupNumber == number)) continue;
            RewardGroups.Add(new RewardGroupSettings
            {
                GroupNumber = number,
                X = 1050,
                Y = 280 + RewardGroups.Count * 170
            });
        }
    }

    public void SyncRateIndicators()
    {
        AddMissingRateIndicator(RateIndicatorKind.XpPerHour, 410, "#FF6FD8FF");
        AddMissingRateIndicator(RateIndicatorKind.TimeToLevel, 442, "#FFFFFFFF");
        AddMissingRateIndicator(RateIndicatorKind.TimeToJobLevel, 474, "#FFC9A7FF");
        AddMissingRateIndicator(RateIndicatorKind.ZenyPerHour, 506, "#FFFFE16A");
        AddMissingRateIndicator(RateIndicatorKind.ZenyTotal, 538, "#FFFFD45C");
        AddMissingRateIndicator(RateIndicatorKind.SessionTime, 570, "#FFFFFFFF");
        AddMissingRateIndicator(RateIndicatorKind.TotalBaseExperience, 602, "#FF6FD8FF");
        AddMissingRateIndicator(RateIndicatorKind.TotalJobExperience, 634, "#FFC9A7FF");
    }

    public RewardChannelSettings? RewardChannel(RewardKind kind) =>
        RewardChannels.FirstOrDefault(channel => channel.Kind == kind && channel.Enabled);

    private void AddMissingRewardChannel(RewardKind kind, int order, string color)
    {
        if (RewardChannels.Any(channel => channel.Kind == kind)) return;
        RewardChannels.Add(new RewardChannelSettings
        {
            Kind = kind,
            GroupNumber = 1,
            Order = order,
            TextColor = color
        });
    }

    private void AddMissingRateIndicator(RateIndicatorKind kind, double y, string color)
    {
        if (RateIndicators.Any(indicator => indicator.Kind == kind)) return;
        RateIndicators.Add(new RateIndicatorSettings
        {
            Kind = kind,
            Enabled = kind is not (RateIndicatorKind.TotalBaseExperience or RateIndicatorKind.TotalJobExperience),
            X = 1050,
            Y = y,
            TextColor = color
        });
    }

    private static string NormalizeHotkey(string? value, string fallback) =>
        string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();

    private void Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        if (propertyName?.EndsWith("Hotkey", StringComparison.Ordinal) == true)
        {
            PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(QuestHotkeyConflict)));
            PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(FarmingHotkeyConflict)));
            PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(HotkeyConflicts)));
        }
    }
}

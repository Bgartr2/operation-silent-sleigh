using Godot;

namespace JammerInc.Game;

public partial class Main : Control
{
    private GameController _game = null!;
    private AudioManager _audio = null!;
    private TextureRect _titleBackdrop = null!;
    private Control _titleScreen = null!;
    private Control _dossierScreen = null!;
    private Control _sortieScreen = null!;
    private Control _debriefScreen = null!;

    private Label _sortieHeaderLabel = null!;
    private EwGuideCard _ewGuide = null!;
    private MdfEditorPanel _mdfEditor = null!;
    private SortiePlaybackPanel _sortiePlayback = null!;
    private DebriefBreakdownPanel _debriefBreakdown = null!;
    private Label _debriefSummaryLabel = null!;
    private Button _nextOrRetryButton = null!;
    private Control _easterEggHotspot = null!;
    private bool _easterEggActive;


    public override void _Ready()
    {
        _game = GetNode<GameController>("GameController");
        _titleBackdrop = GetNode<TextureRect>("TitleBackdrop");

        _audio = new AudioManager();
        AddChild(_audio);

        _titleScreen = GetNode<Control>("ScreenMargin/TitleScreen");
        _dossierScreen = GetNode<Control>("ScreenMargin/DossierMdfScreen");
        _sortieScreen = GetNode<Control>("ScreenMargin/SortieScreen");
        _debriefScreen = GetNode<Control>("ScreenMargin/DebriefScreen");

        _easterEggHotspot = GetNode<Control>("TitleEasterEggHotspot");
        _easterEggHotspot.GuiInput += OnEasterEggGuiInput;

        var headerRow = GetNode<Control>("ScreenMargin/DossierMdfScreen/HeaderRow");
        _sortieHeaderLabel = GetNode<Label>("ScreenMargin/DossierMdfScreen/HeaderRow/SortieHeaderLabel");
        _debriefSummaryLabel = GetNode<Label>("ScreenMargin/DebriefScreen/DebriefSummaryLabel");
        _nextOrRetryButton = GetNode<Button>("ScreenMargin/DebriefScreen/NextOrRetryButton");

        var launchButton = GetNode<Button>("ScreenMargin/DossierMdfScreen/LaunchButton");
        var finishSimButton = GetNode<Button>("ScreenMargin/SortieScreen/FinishSimButton");

        _ewGuide = new EwGuideCard();
        _dossierScreen.AddChild(_ewGuide);
        _dossierScreen.MoveChild(_ewGuide, headerRow.GetIndex() + 1);

        _mdfEditor = new MdfEditorPanel();
        _dossierScreen.AddChild(_mdfEditor);
        _dossierScreen.MoveChild(_mdfEditor, launchButton.GetIndex());

        _sortiePlayback = new SortiePlaybackPanel();
        _sortiePlayback.SetAudio(_audio);
        _sortieScreen.AddChild(_sortiePlayback);
        _sortieScreen.MoveChild(_sortiePlayback, finishSimButton.GetIndex());
        _sortiePlayback.PlaybackFinished += OnFinishSimPressed;

        _debriefBreakdown = new DebriefBreakdownPanel();
        var nextOrRetryIndex = _nextOrRetryButton.GetIndex();
        _debriefScreen.AddChild(_debriefBreakdown);
        _debriefScreen.MoveChild(_debriefBreakdown, nextOrRetryIndex);

        GetNode<Button>("ScreenMargin/TitleScreen/ButtonRow/StartButton").Pressed += OnStartPressed;
        GetNode<Button>("ScreenMargin/TitleScreen/ButtonRow/QuitButton").Pressed += OnQuitPressed;

        launchButton.Pressed += OnLaunchPressed;
        finishSimButton.Pressed += OnFinishSimPressed;

        _nextOrRetryButton.Pressed += OnNextOrRetryPressed;
        GetNode<Button>("ScreenMargin/DebriefScreen/BackToTitleButton").Pressed += OnBackToTitlePressed;

        _game.DossierReady += OnDossierReady;
        _game.SortieCompleted += OnSortieCompleted;

        ShowScreen(_titleScreen);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is not InputEventKey keyEvent || !keyEvent.Pressed || keyEvent.IsEcho())
            return;

        if (keyEvent.Keycode == Key.M)
        {
            _audio.ToggleMute();
            GetViewport().SetInputAsHandled();
            return;
        }

        bool isAccept = keyEvent.Keycode is Key.Enter or Key.KpEnter or Key.Space;

        if (_titleScreen.Visible && isAccept)
        {
            OnStartPressed();
            GetViewport().SetInputAsHandled();
        }
        else if (_dossierScreen.Visible && keyEvent.Keycode is Key.Enter or Key.KpEnter)
        {
            OnLaunchPressed();
            GetViewport().SetInputAsHandled();
        }
        else if (_debriefScreen.Visible)
        {
            if (isAccept)
            {
                OnNextOrRetryPressed();
                GetViewport().SetInputAsHandled();
            }
            else if (keyEvent.Keycode == Key.Escape)
            {
                OnBackToTitlePressed();
                GetViewport().SetInputAsHandled();
            }
        }
    }

    private void ShowScreen(Control activeScreen)
    {
        bool onTitle = activeScreen == _titleScreen;
        if (!onTitle)
            _easterEggActive = false;

        _titleBackdrop.Visible = onTitle;
        _easterEggHotspot.Visible = onTitle;
        _titleScreen.Visible = onTitle;
        _dossierScreen.Visible = activeScreen == _dossierScreen;
        _sortieScreen.Visible = activeScreen == _sortieScreen;
        _debriefScreen.Visible = activeScreen == _debriefScreen;



        if (onTitle)
            _audio.PlayLoop(_easterEggActive ? "easter_egg" : "lab");
        else if (activeScreen == _dossierScreen)
            _audio.PlayLoop("lab");
        else if (activeScreen == _sortieScreen)
            _audio.PlayLoop("sortie");
        else
            _audio.StopLoop();
    }

    private void OnEasterEggGuiInput(InputEvent @event)
    {
        if (!_titleScreen.Visible)
            return;

        if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
        {
            _easterEggActive = !_easterEggActive;
            _audio.PlaySfx("upload");
            _audio.PlayLoop(_easterEggActive ? "easter_egg" : "lab");
            GetViewport().SetInputAsHandled();
        }
    }

    private void OnStartPressed()
    {
        _audio.PlaySfx("upload");
        _game.StartNewCampaign();
    }

    private void OnQuitPressed()
    {
        GetTree().Quit();
    }

    private void OnBackToTitlePressed()
    {
        ShowScreen(_titleScreen);
    }

    private void OnDossierReady(int sortieNumber)
    {
        int threatCount = _game.CurrentDossier?.Threats.Count ?? 0;
        _sortieHeaderLabel.Text = $"Night {sortieNumber} Sortie — Threats: {threatCount}";

        if (_game.CurrentDossier is not null)
        {
            _mdfEditor.Bind(_game.CurrentDossier, _game.Slots);
        }

        ShowScreen(_dossierScreen);
    }

    private void OnLaunchPressed()
    {
        if (_game.TryLaunchSortie(out string status))
        {
            _audio.PlaySfx("upload");
            if (_game.CurrentDossier is not null && _game.LastResult is not null)
            {
                _sortiePlayback.StartPlayback(_game.CurrentDossier, _game.LastResult);
            }
            ShowScreen(_sortieScreen);
        }
        else
        {
            _mdfEditor.SetValidationStatus(status);
        }
    }

    private void OnFinishSimPressed()
    {
        _audio.PlaySfx("debrief");
        if (_game.CurrentDossier is not null && _game.LastResult is not null)
        {
            _debriefBreakdown.Bind(_game.CurrentDossier, _game.LastResult);
        }
        ShowScreen(_debriefScreen);
    }

    private void OnSortieCompleted(bool survived, int score)
    {
        _debriefSummaryLabel.Text = survived
            ? $"SORTIE SUCCESS! Score: {score}"
            : $"SLEIGH DOWN! Final Score: {score}";

        _nextOrRetryButton.Text = survived ? "Next Night" : "Restart Campaign";
    }

    private void OnNextOrRetryPressed()
    {
        _game.AdvanceOrRetry();
    }
}
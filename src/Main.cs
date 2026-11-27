using Godot;

namespace JammerInc.Game;

public partial class Main : Control
{
    private GameController _game = null!;
    private Control _titleScreen = null!;
    private Control _dossierScreen = null!;
    private Control _sortieScreen = null!;
    private Control _debriefScreen = null!;

    private Label _sortieHeaderLabel = null!;
    private Label _debriefSummaryLabel = null!;
    private Button _nextOrRetryButton = null!;

    public override void _Ready()
    {
        _game = GetNode<GameController>("GameController");

        _titleScreen = GetNode<Control>("ScreenMargin/TitleScreen");
        _dossierScreen = GetNode<Control>("ScreenMargin/DossierMdfScreen");
        _sortieScreen = GetNode<Control>("ScreenMargin/SortieScreen");
        _debriefScreen = GetNode<Control>("ScreenMargin/DebriefScreen");

        _sortieHeaderLabel = GetNode<Label>("ScreenMargin/DossierMdfScreen/SortieHeaderLabel");
        _debriefSummaryLabel = GetNode<Label>("ScreenMargin/DebriefScreen/DebriefSummaryLabel");
        _nextOrRetryButton = GetNode<Button>("ScreenMargin/DebriefScreen/NextOrRetryButton");

        // Wire up button signals
        GetNode<Button>("ScreenMargin/TitleScreen/ButtonRow/StartButton").Pressed += OnStartPressed;
        GetNode<Button>("ScreenMargin/TitleScreen/ButtonRow/QuitButton").Pressed += () => GetTree().Quit();

        GetNode<Button>("ScreenMargin/DossierMdfScreen/LaunchButton").Pressed += OnLaunchPressed;
        GetNode<Button>("ScreenMargin/SortieScreen/FinishSimButton").Pressed += OnFinishSimPressed;

        _nextOrRetryButton.Pressed += OnNextOrRetryPressed;
        GetNode<Button>("ScreenMargin/DebriefScreen/BackToTitleButton").Pressed += () => ShowScreen(_titleScreen);

        // Wire up GameController signals
        _game.DossierReady += OnDossierReady;
        _game.SortieCompleted += OnSortieCompleted;

        ShowScreen(_titleScreen);
    }

    private void ShowScreen(Control activeScreen)
    {
        _titleScreen.Visible = activeScreen == _titleScreen;
        _dossierScreen.Visible = activeScreen == _dossierScreen;
        _sortieScreen.Visible = activeScreen == _sortieScreen;
        _debriefScreen.Visible = activeScreen == _debriefScreen;
    }

    private void OnStartPressed()
    {
        _game.StartNewCampaign();
    }

    private void OnDossierReady(int sortieNumber)
    {
        _sortieHeaderLabel.Text = $"Night {sortieNumber} Sortie — Threats: {_game.CurrentDossier?.Threats.Count ?? 0}";
        ShowScreen(_dossierScreen);
    }

    private void OnLaunchPressed()
    {
        if (_game.TryLaunchSortie(out string status))
        {
            ShowScreen(_sortieScreen);
        }
        else
        {
            _sortieHeaderLabel.Text = status;
        }
    }

    private void OnFinishSimPressed()
    {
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
using System;
using System.Collections.Generic;
using Godot;

namespace JammerInc.Game;

public partial class SortiePlaybackPanel : VBoxContainer
{
    [Signal] public delegate void PlaybackFinishedEventHandler();

    private const double StepIntervalSeconds = 1.4;

    private Label _statusLabel = null!;
    private Label _currentEngagementLabel = null!;
    private RichTextLabel _logView = null!;
    private Button _skipButton = null!;
    private RadarStripCanvas _canvas = null!;

    private IReadOnlyList<ThreatEngagementReport> _engagements = [];
    private IReadOnlyList<ThreatEmitter> _threats = [];
    private int _dropZoneCount;
    private bool _sleighSurvived;

    private int _nextIndex;
    private double _elapsed;
    private bool _running;
    private AudioManager? _audio;

    private sealed partial class RadarStripCanvas : Control
    {
        public Texture2D? SleighTexture { get; set; }
        public Texture2D? RadarTexture { get; set; }
        public IReadOnlyList<ThreatEmitter> Threats { get; set; } = [];
        public int ActiveThreatIndex { get; set; } = -1;
        public int ResolvedCount { get; set; }
        public IReadOnlyList<ThreatEngagementReport> Engagements { get; set; } = [];
        public int DropZoneCount { get; set; }
        public float Progress { get; set; }
        public bool SleighSurvived { get; set; } = true;

        public override void _Draw()
        {
            var size = Size;
            if (size.X <= 10 || size.Y <= 10)
                return;

            DrawRect(new Rect2(Vector2.Zero, size), new Color(0.08f, 0.12f, 0.18f), filled: true);
            DrawRect(new Rect2(Vector2.Zero, size), new Color(0.22f, 0.35f, 0.48f), filled: false, width: 1.5f);

            float midY = size.Y * 0.55f;
            float leftX = 44f;
            float rightX = Math.Max(leftX + 40f, size.X - 44f);

            // Flight corridor line
            DrawLine(new Vector2(leftX, midY), new Vector2(rightX, midY), new Color(0.30f, 0.48f, 0.62f, 0.6f), 2f);

            // Drop zone markers along corridor
            for (int d = 0; d < DropZoneCount; d++)
            {
                float t = DropZoneCount == 1 ? 0.5f : (float)(d + 1) / (DropZoneCount + 1);
                float dx = Mathf.Lerp(leftX, rightX, t);
                DrawCircle(new Vector2(dx, midY + 28f), 6f, new Color(0.25f, 0.82f, 0.48f));
            }

            // Threat emitter nodes
            int count = Threats.Count;
            for (int i = 0; i < count; i++)
            {
                var threat = Threats[i];
                float t = count == 1 ? 0.5f : (float)i / Math.Max(1, count - 1);
                float tx = Mathf.Lerp(leftX + 28f, rightX - 28f, t);
                float ty = (i % 2 == 0) ? midY - 36f : midY + 38f;
                var center = new Vector2(tx, ty);

                Color tint = threat.IsDecoyOrLowPriority
                    ? new Color(0.65f, 0.70f, 0.78f)
                    : new Color(1.0f, 0.78f, 0.45f);

                if (i < ResolvedCount && i < Engagements.Count)
                {
                    tint = Engagements[i].Outcome switch
                    {
                        EngagementOutcome.JamEffective => new Color(0.35f, 0.95f, 0.65f),
                        EngagementOutcome.MarginalBurnThrough => new Color(1.0f, 0.88f, 0.35f),
                        _ => new Color(1.0f, 0.35f, 0.38f)
                    };
                }

                if (i == ActiveThreatIndex)
                {
                    DrawArc(center, 22f, 0f, Mathf.Tau, 28, new Color(0.95f, 0.90f, 0.35f), 2f);
                }

                if (RadarTexture is not null)
                {
                    float iconSize = (i == ActiveThreatIndex) ? 34f : 28f;
                    var rect = new Rect2(center - new Vector2(iconSize * 0.5f, iconSize * 0.5f), new Vector2(iconSize, iconSize));
                    DrawTextureRect(RadarTexture, rect, tile: false, modulate: tint);
                }
                else
                {
                    DrawCircle(center, (i == ActiveThreatIndex) ? 10f : 7f, tint);
                }
            }

            // Sleigh marker
            float sleighX = Mathf.Lerp(leftX, rightX, Mathf.Clamp(Progress, 0f, 1f));
            var sleighCenter = new Vector2(sleighX, midY);
            Color sleighTint = SleighSurvived ? Colors.White : new Color(1.0f, 0.35f, 0.35f);

            if (SleighTexture is not null)
            {
                const float sleighSize = 38f;
                var sleighRect = new Rect2(sleighCenter - new Vector2(sleighSize * 0.5f, sleighSize * 0.5f), new Vector2(sleighSize, sleighSize));
                DrawTextureRect(SleighTexture, sleighRect, tile: false, modulate: sleighTint);
            }
            else
            {
                DrawCircle(sleighCenter, 8f, sleighTint);
            }
        }
    }

    public override void _Ready()
    {
        AddThemeConstantOverride("separation", 8);

        _statusLabel = new Label { Text = "Sortie in progress..." };
        AddChild(_statusLabel);

        _canvas = new RadarStripCanvas
        {
            CustomMinimumSize = new Vector2(0, 145),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };

        if (ResourceLoader.Exists("res://assets/Icons/sleigh_jammer_icon.png"))
            _canvas.SleighTexture = GD.Load<Texture2D>("res://assets/Icons/sleigh_jammer_icon.png");

        if (ResourceLoader.Exists("res://assets/Icons/radar_emitter_icon.png"))
            _canvas.RadarTexture = GD.Load<Texture2D>("res://assets/Icons/radar_emitter_icon.png");

        AddChild(_canvas);

        _currentEngagementLabel = new Label { Text = "" };
        AddChild(_currentEngagementLabel);

        _logView = new RichTextLabel
        {
            CustomMinimumSize = new Vector2(0, 140),
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            ScrollFollowing = true
        };
        AddChild(_logView);

        _skipButton = new Button
        {
            Text = "Skip to Debrief",
            SizeFlagsHorizontal = Control.SizeFlags.ShrinkBegin
        };
        _skipButton.Pressed += OnSkipPressed;
        AddChild(_skipButton);
    }

    public void StartPlayback(MissionDossier dossier, SortieResult result)
    {
        _threats = dossier.Threats;
        _dropZoneCount = dossier.DropZones.Count;
        _engagements = result.Engagements;
        _sleighSurvived = result.SleighSurvived;

        _nextIndex = 0;
        _elapsed = StepIntervalSeconds;
        _running = true;

        _statusLabel.Text = $"Executing {dossier.Title} — {dossier.DropZones.Count} Drop Zones";
        _currentEngagementLabel.Text = "";
        _logView.Clear();

        _canvas.Threats = _threats;
        _canvas.Engagements = _engagements;
        _canvas.ResolvedCount = 0;
        _canvas.ActiveThreatIndex = -1;
        _canvas.DropZoneCount = _dropZoneCount;
        _canvas.Progress = 0f;
        _canvas.SleighSurvived = true;
        _canvas.QueueRedraw();
    }

    public override void _Process(double delta)
    {
        if (!_running)
            return;

        _elapsed += delta;
        int total = Math.Max(1, _engagements.Count);
        double stepProgress = Math.Clamp(_elapsed / StepIntervalSeconds, 0.0, 1.0);
        float overallProgress = (float)((_nextIndex + stepProgress) / total);
        _canvas.Progress = Math.Clamp(overallProgress, 0f, 1f);
        _canvas.QueueRedraw();

        if (_elapsed >= StepIntervalSeconds)
        {
            _elapsed = 0.0;
            StepNextEngagement();
        }
    }

    private void StepNextEngagement()
    {
        if (_nextIndex >= _engagements.Count)
        {
            FinishPlayback();
            return;
        }

        var report = _engagements[_nextIndex];
        _audio?.PlaySfx(report.Outcome == EngagementOutcome.JamEffective ? "jam_ok" : "hit");
        _canvas.ActiveThreatIndex = _nextIndex;
        _canvas.ResolvedCount = _nextIndex + 1;
        _canvas.SleighSurvived = _sleighSurvived || _nextIndex < _engagements.Count - 1;
        _canvas.Progress = (float)(_nextIndex + 1) / Math.Max(1, _engagements.Count);
        _canvas.QueueRedraw();

        string line = $"[{report.Outcome}] {report.ThreatName} ({report.SuccessChance:P0} est.) — {report.Summary}";
        _currentEngagementLabel.Text = line;
        _logView.AppendText(line + "\n");

        _nextIndex++;

        if (_nextIndex >= _engagements.Count)
        {
            _running = false;
            _statusLabel.Text = "Sortie complete. Opening debrief...";
            GetTree().CreateTimer(0.8).Timeout += FinishPlayback;
        }
    }

    private void OnSkipPressed()
    {
        FinishPlayback();
    }

    private void FinishPlayback()
    {
        if (!_running && _nextIndex == 0)
            return;

        _running = false;
        _nextIndex = 0;
        _canvas.ResolvedCount = _engagements.Count;
        _canvas.Progress = 1f;
        _canvas.SleighSurvived = _sleighSurvived;
        _canvas.QueueRedraw();
        EmitSignal(SignalName.PlaybackFinished);
    }


    public void SetAudio(AudioManager audio)
    {
        _audio = audio;
    }
}
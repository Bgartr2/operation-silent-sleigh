using Godot;

namespace JammerInc.Game;

public partial class DebriefBreakdownPanel : VBoxContainer
{
    private Label _metricsLabel = null!;
    private VBoxContainer _rowsBox = null!;

    public override void _Ready()
    {
        AddThemeConstantOverride("separation", 8);

        _metricsLabel = new Label { Text = "" };
        AddChild(_metricsLabel);

        _rowsBox = new VBoxContainer();
        _rowsBox.AddThemeConstantOverride("separation", 4);
        AddChild(_rowsBox);
    }

    public void Bind(MissionDossier dossier, SortieResult result)
    {
        _metricsLabel.Text =
            $"Presents Delivered: {result.PresentsDelivered} / {result.TotalDropZones}   |   " +
            $"MDF Memory: {result.MemoryUsedMb} / {dossier.MaxMemoryMb} MB   |   " +
            $"Pod Power: {result.PowerUsedWatts} / {dossier.MaxPowerWatts} W";

        foreach (Node child in _rowsBox.GetChildren())
        {
            child.QueueFree();
        }

        foreach (var report in result.Engagements)
        {
            var row = new Label
            {
                Text = $"• {report.ThreatName} — {report.Outcome} ({report.SuccessChance:P0} est.): {report.Summary}"
            };
            _rowsBox.AddChild(row);
        }
    }
}
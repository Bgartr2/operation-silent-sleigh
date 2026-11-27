using Godot;

namespace JammerInc.Game;

public partial class EwGuideCard : PanelContainer
{
    private Button _toggleButton = null!;
    private VBoxContainer _body = null!;

    public override void _Ready()
    {
        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        AddChild(margin);

        var root = new VBoxContainer();
        root.AddThemeConstantOverride("separation", 6);
        margin.AddChild(root);

        var headerRow = new HBoxContainer();
        root.AddChild(headerRow);

        var title = new Label
        {
            Text = "EW Jammer Field Guide (60-Sec Brief)",
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        headerRow.AddChild(title);

        _toggleButton = new Button { Text = "Hide" };
        _toggleButton.Pressed += OnTogglePressed;
        headerRow.AddChild(_toggleButton);

        _body = new VBoxContainer();
        _body.AddThemeConstantOverride("separation", 3);
        root.AddChild(_body);

        AddBullet("Match Band & Technique to Radar Mode: RGPO Deception excels vs. Tracking/ConicalScan; DRFM False Targets vs. EarlyWarning; Barrage Noise vs. FrequencyAgile & uncertain intel.");
        AddBullet("Spend Power & Memory Wisely: Higher wattage boosts jam odds and score bonus for unused MB, but exceeding Memory or Power caps blocks launch.");
        AddBullet("Triage Threats: Low-priority/decoys can often be ignored to save budget; 2 sleigh hits ends the sortie or reduces presents delivered.");
        AddBullet("Controls: Mouse/UI to configure slots & launch; Space/Enter to launch on Dossier or advance on Debrief; Esc to return to Title from Debrief.");
    }

    private void AddBullet(string text)
    {
        var label = new Label
        {
            Text = $"• {text}",
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        _body.AddChild(label);
    }

    private void OnTogglePressed()
    {
        _body.Visible = !_body.Visible;
        _toggleButton.Text = _body.Visible ? "Hide" : "Show";
    }
}
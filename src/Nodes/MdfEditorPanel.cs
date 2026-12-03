using System;
using System.Collections.Generic;
using System.Globalization;
using Godot;

namespace JammerInc.Game;

public partial class MdfEditorPanel : VBoxContainer
{
    private readonly List<SlotRowControls> _slotRows = [];

    private Texture2D? _radarIcon;
    private Texture2D? _sleighIcon;
    private Label _budgetLabel = null!;
    private Label _statusLabel = null!;
    private VBoxContainer _threatListBox = null!;
    private VBoxContainer _slotsBox = null!;

    private MissionDossier? _dossier;
    private IList<MdfSlotConfig>? _slots;
    private bool _isRebuilding;

    private sealed class SlotRowControls
    {
        public required MdfSlotConfig Config { get; init; }
        public required TextureRect ActiveBadge { get; init; }
        public required OptionButton TechniqueDropdown { get; init; }
        public required OptionButton BandDropdown { get; init; }
        public required OptionButton TargetDropdown { get; init; }
        public required HSlider PowerSlider { get; init; }
        public required Label PowerValueLabel { get; init; }
        public required Label CostLabel { get; init; }
    }

    public override void _Ready()
    {
        AddThemeConstantOverride("separation", 10);

        if (ResourceLoader.Exists("res://assets/Icons/radar_emitter_icon.png"))
            _radarIcon = GD.Load<Texture2D>("res://assets/Icons/radar_emitter_icon.png");

        if (ResourceLoader.Exists("res://assets/Icons/sleigh_jammer_icon.png"))
            _sleighIcon = GD.Load<Texture2D>("res://assets/Icons/sleigh_jammer_icon.png");

        var threatHeader = new Label { Text = "Intel Dossier — Detected Emitters & Drop Zones" };
        AddChild(threatHeader);

        _threatListBox = new VBoxContainer();
        _threatListBox.AddThemeConstantOverride("separation", 4);
        AddChild(_threatListBox);

        _budgetLabel = new Label { Text = "Budget: 0 / 0 MB | 0 / 0 W" };
        AddChild(_budgetLabel);

        _slotsBox = new VBoxContainer();
        _slotsBox.AddThemeConstantOverride("separation", 6);
        AddChild(_slotsBox);

        _statusLabel = new Label { Text = "" };
        AddChild(_statusLabel);
    }

    public void Bind(MissionDossier dossier, IList<MdfSlotConfig> slots)
    {
        _dossier = dossier;
        _slots = slots;
        _statusLabel.Text = "";
        RebuildThreats();
        RebuildSlots();
        RefreshBudgetReadout();
    }

    public void SetValidationStatus(string message)
    {
        _statusLabel.Text = message;
    }

    private void RebuildThreats()
    {
        ClearChildren(_threatListBox);
        if (_dossier is null)
            return;

        foreach (var threat in _dossier.Threats)
        {
            var row = new HBoxContainer();
            row.AddThemeConstantOverride("separation", 8);

            if (_radarIcon is not null)
            {
                var iconRect = new TextureRect
                {
                    Texture = _radarIcon,
                    CustomMinimumSize = new Vector2(24, 24),
                    ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                    StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                    Modulate = threat.IsDecoyOrLowPriority
                        ? new Color(0.65f, 0.70f, 0.78f)
                        : new Color(1.0f, 1.0f, 1.0f)
                };
                row.AddChild(iconRect);
            }

            string flags = threat.IsDecoyOrLowPriority
                ? " [LOW-PRIORITY / DECOY]"
                : threat.IsIntelUncertain
                    ? " [UNCERTAIN INTEL]"
                    : $" [LETHALITY {threat.Lethality}/5]";

            var label = new Label
            {
                Text = $"{threat.Id}: {threat.Name} — {threat.Band} ({threat.FrequencyGhz:0.00} GHz), Mode: {threat.Mode}{flags}"
            };
            row.AddChild(label);
            _threatListBox.AddChild(row);
        }

        var dropSummary = new Label
        {
            Text = $"Drop Zones: {_dossier.DropZones.Count} sleigh delivery targets"
        };
        _threatListBox.AddChild(dropSummary);
    }

    private void RebuildSlots()
    {
        ClearChildren(_slotsBox);
        _slotRows.Clear();

        if (_dossier is null || _slots is null)
            return;

        _isRebuilding = true;
        try
        {
            foreach (var slot in _slots)
            {
                var row = new HBoxContainer();
                row.AddThemeConstantOverride("separation", 8);

                var activeBadge = new TextureRect
                {
                    Texture = _sleighIcon,
                    CustomMinimumSize = new Vector2(24, 24),
                    ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                    StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                    Modulate = slot.IsActive ? Colors.White : new Color(1f, 1f, 1f, 0.25f)
                };
                row.AddChild(activeBadge);

                var slotLabel = new Label
                {
                    Text = $"Slot {slot.SlotIndex + 1}:",
                    CustomMinimumSize = new Vector2(64, 0)
                };
                row.AddChild(slotLabel);

                var techDropdown = new OptionButton();
                foreach (JammingTechnique tech in Enum.GetValues<JammingTechnique>())
                {
                    techDropdown.AddItem(tech.ToString());
                }
                techDropdown.Selected = (int)slot.Technique;
                techDropdown.ItemSelected += _ => OnSlotChanged();
                row.AddChild(techDropdown);

                var bandDropdown = new OptionButton();
                foreach (FrequencyBand band in Enum.GetValues<FrequencyBand>())
                {
                    bandDropdown.AddItem(band.ToString());
                }
                bandDropdown.Selected = (int)slot.Band;
                bandDropdown.ItemSelected += _ => OnSlotChanged();
                row.AddChild(bandDropdown);

                var targetDropdown = new OptionButton();
                targetDropdown.AddItem("Auto (Band Match)", 0);
                int selectedTargetIndex = 0;
                for (int i = 0; i < _dossier.Threats.Count; i++)
                {
                    var threat = _dossier.Threats[i];
                    int itemId = i + 1;
                    targetDropdown.AddItem($"{threat.Id} ({threat.Name})", itemId);
                    if (slot.TargetEmitterId == threat.Id)
                    {
                        selectedTargetIndex = i + 1;
                    }
                }
                targetDropdown.Selected = selectedTargetIndex;
                targetDropdown.ItemSelected += _ => OnSlotChanged();
                row.AddChild(targetDropdown);

                var powerSlider = new HSlider
                {
                    MinValue = 0,
                    MaxValue = 50,
                    Step = 5,
                    Value = slot.PowerWatts,
                    CustomMinimumSize = new Vector2(120, 0),
                    SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
                };
                powerSlider.ValueChanged += _ => OnSlotChanged();
                row.AddChild(powerSlider);

                var powerValueLabel = new Label
                {
                    Text = $"{slot.PowerWatts,2} W",
                    CustomMinimumSize = new Vector2(46, 0)
                };
                row.AddChild(powerValueLabel);

                var costLabel = new Label
                {
                    Text = $"({slot.MemoryMbCost} MB)"
                };
                row.AddChild(costLabel);

                _slotsBox.AddChild(row);
                _slotRows.Add(new SlotRowControls
                {
                    Config = slot,
                    ActiveBadge = activeBadge,
                    TechniqueDropdown = techDropdown,
                    BandDropdown = bandDropdown,
                    TargetDropdown = targetDropdown,
                    PowerSlider = powerSlider,
                    PowerValueLabel = powerValueLabel,
                    CostLabel = costLabel
                });
            }
        }
        finally
        {
            _isRebuilding = false;
        }
    }

    private void OnSlotChanged()
    {
        if (_isRebuilding || _dossier is null || _slots is null)
            return;

        foreach (var controls in _slotRows)
        {
            var slot = controls.Config;
            slot.Technique = (JammingTechnique)controls.TechniqueDropdown.Selected;
            slot.Band = (FrequencyBand)controls.BandDropdown.Selected;
            slot.PowerWatts = (int)Math.Round(controls.PowerSlider.Value);

            int targetIdx = controls.TargetDropdown.Selected - 1;
            slot.TargetEmitterId = (targetIdx >= 0 && targetIdx < _dossier.Threats.Count)
                ? _dossier.Threats[targetIdx].Id
                : null;

            controls.ActiveBadge.Modulate = slot.IsActive ? Colors.White : new Color(1f, 1f, 1f, 0.25f);
            controls.PowerValueLabel.Text = string.Format(CultureInfo.InvariantCulture, "{0,2} W", slot.PowerWatts);
            controls.CostLabel.Text = $"({slot.MemoryMbCost} MB)";
        }

        RefreshBudgetReadout();
    }

    private void RefreshBudgetReadout()
    {
        if (_dossier is null || _slots is null)
            return;

        int memUsed = 0;
        int powerUsed = 0;
        foreach (var slot in _slots)
        {
            memUsed += slot.MemoryMbCost;
            if (slot.IsActive)
                powerUsed += slot.PowerWatts;
        }

        _budgetLabel.Text = $"Budget: {memUsed} / {_dossier.MaxMemoryMb} MB | {powerUsed} / {_dossier.MaxPowerWatts} W";
    }

    private static void ClearChildren(Node parent)
    {
        foreach (Node child in parent.GetChildren())
        {
            child.QueueFree();
        }
    }
}
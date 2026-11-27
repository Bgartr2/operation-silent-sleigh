using System.Collections.Generic;
using Godot;

namespace JammerInc.Game;

public partial class GameController : Node
{
    [Signal] public delegate void DossierReadyEventHandler(int sortieNumber);
    [Signal] public delegate void SortieCompletedEventHandler(bool survived, int score);

    public MissionDossier? CurrentDossier { get; private set; }
    public List<MdfSlotConfig> Slots { get; } = [];
    public SortieResult? LastResult { get; private set; }

    private int _currentSortie = 1;

    public override void _Ready()
    {
        // Wait for Main to trigger StartNewCampaign() from the TitleScreen StartButton.
    }

    public void StartNewCampaign()
    {
        _currentSortie = 1;
        LoadSortie(_currentSortie);
    }

    public void LoadSortie(int sortieNumber)
    {
        _currentSortie = sortieNumber;
        CurrentDossier = MdfRules.GenerateDossier(sortieNumber, slotCount: 4);

        Slots.Clear();
        for (int i = 0; i < 4; i++)
        {
            Slots.Add(new MdfSlotConfig { SlotIndex = i });
        }

        EmitSignal(SignalName.DossierReady, _currentSortie);
    }

    public bool TryLaunchSortie(out string statusMessage)
    {
        if (CurrentDossier is null)
        {
            statusMessage = "No active dossier.";
            return false;
        }

        if (!MdfRules.ValidateBudget(CurrentDossier, Slots, out statusMessage))
            return false;

        LastResult = SortieResolver.Evaluate(CurrentDossier, Slots);
        EmitSignal(SignalName.SortieCompleted, LastResult.SleighSurvived, LastResult.Score);
        return true;
    }

    public void AdvanceOrRetry()
    {
        if (LastResult?.SleighSurvived == true)
            LoadSortie(_currentSortie + 1);
        else
            StartNewCampaign();
    }
}
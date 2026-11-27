using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace JammerInc.Game;

public static class MdfRules
{
    private static readonly (string Name, FrequencyBand Band, RadarMode Mode, double Ghz, int Lethality, bool Decoy)[] Catalog =
    [
        ("Cheongsong-ri Early Warning", FrequencyBand.VhfUhf, RadarMode.EarlyWarning, 0.45, 1, false),
        ("SA-2 Sleigh-Bane Tracker", FrequencyBand.SBand, RadarMode.Tracking, 2.95, 4, false),
        ("Pyongyang Conical Scrubber", FrequencyBand.CBand, RadarMode.ConicalScan, 5.40, 3, false),
        ("Wonsan Fire-Control Illuminator", FrequencyBand.XBand, RadarMode.Tracking, 9.35, 5, false),
        ("DMZ Agile Pulse Array", FrequencyBand.XBand, RadarMode.FrequencyAgile, 9.80, 4, false),
        ("Nampo Weather / Comms Dish", FrequencyBand.CBand, RadarMode.EarlyWarning, 5.10, 0, true)
    ];

    public static MissionDossier GenerateDossier(int sortieNumber, int slotCount = 4, int? seed = null)
    {
        var rng = seed.HasValue ? new Random(seed.Value) : Random.Shared;
        int threatCount = Math.Clamp(2 + sortieNumber, 3, 6);

        var threats = new List<ThreatEmitter>(threatCount);
        for (int i = 0; i < threatCount; i++)
        {
            var template = Catalog[rng.Next(Catalog.Length)];
            bool uncertain = sortieNumber >= 2 && rng.NextDouble() < 0.35;
            float x = 180f + (i * 150f) + rng.Next(-35, 36);
            float y = 140f + rng.Next(-60, 180);

            threats.Add(new ThreatEmitter
            {
                Id = $"THR-{sortieNumber}-{i + 1}",
                Name = template.Name,
                Band = template.Band,
                Mode = template.Mode,
                FrequencyGhz = Math.Round(template.Ghz + (rng.NextDouble() - 0.5) * 0.3, 2),
                IsIntelUncertain = uncertain,
                IsDecoyOrLowPriority = template.Decoy,
                Lethality = template.Decoy ? 0 : Math.Clamp(template.Lethality + (sortieNumber - 1) / 2, 1, 5),
                MapPosition = new Vector2(x, y),
                DetectionRadius = template.Decoy ? 110f : 155f + template.Lethality * 12f
            });
        }

        var dropZones = new List<Vector2>
        {
            new(240f, 320f),
            new(470f, 190f),
            new(700f, 340f)
        };

        return new MissionDossier
        {
            SortieNumber = sortieNumber,
            Title = $"Night {sortieNumber} Sortie",
            MaxMemoryMb = Math.Max(80, 120 - (sortieNumber - 1) * 10),
            MaxPowerWatts = Math.Max(70, 100 - (sortieNumber - 1) * 8),
            Threats = threats,
            DropZones = dropZones
        };
    }

    public static bool ValidateBudget(MissionDossier dossier, IEnumerable<MdfSlotConfig> slots, out string reason)
    {
        var slotList = slots.ToList();
        int totalMemory = slotList.Sum(s => s.MemoryMbCost);
        int totalPower = slotList.Sum(s => s.IsActive ? s.PowerWatts : 0);

        if (totalMemory > dossier.MaxMemoryMb)
        {
            reason = $"MDF memory exceeded ({totalMemory}/{dossier.MaxMemoryMb} MB). Trim slots or power.";
            return false;
        }

        if (totalPower > dossier.MaxPowerWatts)
        {
            reason = $"Pod power exceeded ({totalPower}/{dossier.MaxPowerWatts} W). Lower slot wattage.";
            return false;
        }

        reason = "MDF valid and ready for upload.";
        return true;
    }
}
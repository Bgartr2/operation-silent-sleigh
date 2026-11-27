using System;
using System.Collections.Generic;
using System.Linq;

namespace JammerInc.Game;

public static class SortieResolver
{
    public static SortieResult Evaluate(
        MissionDossier dossier,
        IReadOnlyList<MdfSlotConfig> slots,
        Random? rng = null)
    {
        rng ??= Random.Shared;
        var reports = new List<ThreatEngagementReport>(dossier.Threats.Count);
        int sleighHits = 0;

        foreach (var threat in dossier.Threats)
        {
            if (threat.IsDecoyOrLowPriority)
            {
                reports.Add(new ThreatEngagementReport(
                    threat.Id,
                    threat.Name,
                    EngagementOutcome.JamEffective,
                    1.0,
                    "Low-priority/non-threat emitter ignored—pod budget preserved."));
                continue;
            }

            MdfSlotConfig? matchingSlot = FindBestMatchingSlot(slots, threat);
            double chance = ComputeSuccessChance(threat, matchingSlot);
            double roll = rng.NextDouble();

            if (roll <= chance)
            {
                sleighHits += 0;
                reports.Add(new ThreatEngagementReport(
                    threat.Id,
                    threat.Name,
                    EngagementOutcome.JamEffective,
                    chance,
                    matchingSlot is null
                        ? "Evaded passively."
                        : $"{matchingSlot.Technique} at {matchingSlot.PowerWatts}W broke lock ({chance:P0} est.)."));
            }
            else if (roll <= chance + 0.22 && threat.Lethality <= 4)
            {
                reports.Add(new ThreatEngagementReport(
                    threat.Id,
                    threat.Name,
                    EngagementOutcome.MarginalBurnThrough,
                    chance,
                    "Partial burn-through—Santa pulled evasive maneuver and held course."));
            }
            else
            {
                sleighHits++;
                EngagementOutcome outcome = sleighHits >= 2
                    ? EngagementOutcome.HitByThreat
                    : EngagementOutcome.TrackMaintained;

                reports.Add(new ThreatEngagementReport(
                    threat.Id,
                    threat.Name,
                    outcome,
                    chance,
                    outcome == EngagementOutcome.HitByThreat
                        ? "Severe SAM/AAA hit—sleigh forced down and presents at risk!"
                        : "Radar maintained track—sleigh took damage on pass."));
            }
        }

        bool survived = sleighHits < 2;
        int presentsDelivered = survived
            ? dossier.DropZones.Count
            : Math.Max(0, dossier.DropZones.Count - sleighHits);

        int memUsed = slots.Sum(s => s.MemoryMbCost);
        int powerUsed = slots.Sum(s => s.IsActive ? s.PowerWatts : 0);

        int score = (presentsDelivered * 250)
                  + (survived ? 300 : 0)
                  + reports.Count(r => r.Outcome == EngagementOutcome.JamEffective) * 120
                  + Math.Max(0, (dossier.MaxMemoryMb - memUsed) * 2)
                  - (sleighHits * 200);

        return new SortieResult(
            SleighSurvived: survived,
            PresentsDelivered: presentsDelivered,
            TotalDropZones: dossier.DropZones.Count,
            Score: Math.Max(0, score),
            MemoryUsedMb: memUsed,
            PowerUsedWatts: powerUsed,
            Engagements: reports);
    }

    private static MdfSlotConfig? FindBestMatchingSlot(IReadOnlyList<MdfSlotConfig> slots, ThreatEmitter threat)
    {
        return slots
            .Where(s => s.IsActive && (s.TargetEmitterId == threat.Id || s.Band == threat.Band))
            .OrderByDescending(s => s.TargetEmitterId == threat.Id ? 1 : 0)
            .ThenByDescending(s => s.PowerWatts)
            .FirstOrDefault();
    }

    private static double ComputeSuccessChance(ThreatEmitter threat, MdfSlotConfig? slot)
    {
        if (slot is null || !slot.IsActive)
            return 0.10;

        bool bandMatch = slot.Band == threat.Band;
        double baseChance = bandMatch ? 0.55 : 0.18;

        double techniqueBonus = (slot.Technique, threat.Mode) switch
        {
            (JammingTechnique.BarrageNoise, RadarMode.FrequencyAgile) => 0.25,
            (JammingTechnique.BarrageNoise, RadarMode.EarlyWarning) => 0.15,
            (JammingTechnique.RgpoDeception, RadarMode.Tracking) => 0.30,
            (JammingTechnique.RgpoDeception, RadarMode.ConicalScan) => 0.25,
            (JammingTechnique.DrfmFalseTargets, RadarMode.EarlyWarning) => 0.30,
            (JammingTechnique.DrfmFalseTargets, RadarMode.Tracking) => 0.15,
            _ => 0.05
        };

        double powerFactor = (slot.PowerWatts / 40.0) * 0.20;
        double lethalityPenalty = threat.Lethality * 0.05;
        double uncertaintyPenalty = threat.IsIntelUncertain && slot.Technique != JammingTechnique.BarrageNoise
            ? 0.10
            : 0.0;

        double total = baseChance + techniqueBonus + powerFactor - lethalityPenalty - uncertaintyPenalty;
        return Math.Clamp(total, 0.05, 0.95);
    }
}
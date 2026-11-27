using System;
using System.Collections.Generic;
using Godot;

namespace JammerInc.Game;

public enum FrequencyBand
{
    VhfUhf,
    SBand,
    CBand,
    XBand,
    KuBand
}

public enum RadarMode
{
    EarlyWarning,
    Tracking,
    ConicalScan,
    FrequencyAgile
}

public enum JammingTechnique
{
    None,
    BarrageNoise,
    RgpoDeception,
    DrfmFalseTargets
}

public enum EngagementOutcome
{
    JamEffective,
    MarginalBurnThrough,
    TrackMaintained,
    HitByThreat
}

public sealed class ThreatEmitter
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required FrequencyBand Band { get; init; }
    public required RadarMode Mode { get; init; }
    public required double FrequencyGhz { get; init; }
    public bool IsIntelUncertain { get; init; }
    public bool IsDecoyOrLowPriority { get; init; }
    public int Lethality { get; init; } // 1..5
    public Vector2 MapPosition { get; init; }
    public float DetectionRadius { get; init; } = 160f;
}

public sealed class MdfSlotConfig
{
    public int SlotIndex { get; init; }
    public string? TargetEmitterId { get; set; }
    public FrequencyBand Band { get; set; } = FrequencyBand.XBand;
    public JammingTechnique Technique { get; set; } = JammingTechnique.None;
    public int PowerWatts { get; set; } = 0; // e.g., 0..50 per slot
    public int MemoryMbCost => Technique == JammingTechnique.None ? 0 : 20 + (PowerWatts / 2);

    public bool IsActive => Technique != JammingTechnique.None && PowerWatts > 0;
}

public sealed class MissionDossier
{
    public required int SortieNumber { get; init; }
    public required string Title { get; init; }
    public required int MaxMemoryMb { get; init; }
    public required int MaxPowerWatts { get; init; }
    public required List<ThreatEmitter> Threats { get; init; }
    public required List<Vector2> DropZones { get; init; }
}

public sealed record ThreatEngagementReport(
    string ThreatId,
    string ThreatName,
    EngagementOutcome Outcome,
    double SuccessChance,
    string Summary
);

public sealed record SortieResult(
    bool SleighSurvived,
    int PresentsDelivered,
    int TotalDropZones,
    int Score,
    int MemoryUsedMb,
    int PowerUsedWatts,
    IReadOnlyList<ThreatEngagementReport> Engagements
);
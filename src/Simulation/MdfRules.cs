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
        ("Nampo Weather / Comms Dish", FrequencyBand.CBand, RadarMode.EarlyWarning, 5.10, 0, true),

        ("Kaesong Ridge Long-Range Scan", FrequencyBand.VhfUhf, RadarMode.EarlyWarning, 0.32, 1, false),
        ("Sinuiju Border Horizon Watch", FrequencyBand.VhfUhf, RadarMode.EarlyWarning, 0.58, 2, false),
        ("Hamhung Coastal Picket Radar", FrequencyBand.SBand, RadarMode.EarlyWarning, 2.40, 2, false),
        ("Nampo Port Surveillance Mast", FrequencyBand.SBand, RadarMode.EarlyWarning, 2.75, 2, false),
        ("Chongjin Bay Search Array", FrequencyBand.VhfUhf, RadarMode.EarlyWarning, 0.62, 1, false),
        ("Hyesan Valley Sentry Dish", FrequencyBand.VhfUhf, RadarMode.FrequencyAgile, 0.78, 2, false),
        ("Sariwon Rail Corridor Beacon", FrequencyBand.SBand, RadarMode.EarlyWarning, 2.55, 0, true),
        ("Kanggye Mountain Relay", FrequencyBand.CBand, RadarMode.EarlyWarning, 4.85, 0, true),
        ("Sunan Airfield Approach Scope", FrequencyBand.SBand, RadarMode.ConicalScan, 3.10, 2, false),
        ("Rason Harbor Traffic Radar", FrequencyBand.XBand, RadarMode.EarlyWarning, 8.60, 0, true),

        ("SA-3 Low-Altitude Reindeer Trap", FrequencyBand.CBand, RadarMode.Tracking, 5.75, 3, false),
        ("SA-5 High-Ceiling Sleigh Hunter", FrequencyBand.SBand, RadarMode.Tracking, 2.85, 5, false),
        ("Mobile AAA Tinsel-Lock Unit", FrequencyBand.KuBand, RadarMode.Tracking, 15.40, 4, false),
        ("Chodo Island Target Illuminator", FrequencyBand.XBand, RadarMode.Tracking, 9.15, 5, false),
        ("Kaechon Battery Lock Director", FrequencyBand.XBand, RadarMode.Tracking, 9.50, 4, false),
        ("Anju Sector Missile Tracker", FrequencyBand.CBand, RadarMode.Tracking, 6.10, 3, false),
        ("Kumgang Coastal Gun Director", FrequencyBand.KuBand, RadarMode.Tracking, 14.80, 3, false),
        ("Songrim Precision Lock Post", FrequencyBand.XBand, RadarMode.Tracking, 8.95, 4, false),
        ("Kujang Bunker Fire-Control", FrequencyBand.KuBand, RadarMode.Tracking, 16.20, 5, false),
        ("Tanchon Ore-Port Point Defense", FrequencyBand.XBand, RadarMode.Tracking, 9.05, 3, false),

        ("Mirimsan Conical Sweep Post", FrequencyBand.CBand, RadarMode.ConicalScan, 5.25, 3, false),
        ("Haeju Littoral Conical Tracker", FrequencyBand.SBand, RadarMode.ConicalScan, 3.25, 3, false),
        ("Kilju Basin Nutating Dish", FrequencyBand.CBand, RadarMode.ConicalScan, 5.65, 2, false),
        ("Hoeryong Pass Conical Radar", FrequencyBand.XBand, RadarMode.ConicalScan, 8.75, 3, false),
        ("Sinpo Shipyard Scan Tower", FrequencyBand.SBand, RadarMode.ConicalScan, 3.40, 2, false),
        ("Onchon Coastal Nutation Array", FrequencyBand.CBand, RadarMode.ConicalScan, 4.95, 2, false),
        ("Sakju River Sweep Station", FrequencyBand.SBand, RadarMode.ConicalScan, 3.05, 3, false),
        ("Manpo Canyon Conical Scope", FrequencyBand.XBand, RadarMode.ConicalScan, 9.20, 4, false),

        ("Pukchang Hopping Pulse Battery", FrequencyBand.XBand, RadarMode.FrequencyAgile, 9.65, 4, false),
        ("Tongchon Agile Waveform Node", FrequencyBand.KuBand, RadarMode.FrequencyAgile, 15.85, 5, false),
        ("Taechon Frequency-Hopping Array", FrequencyBand.CBand, RadarMode.FrequencyAgile, 5.90, 3, false),
        ("Kusong Agile Counter-Stealth", FrequencyBand.XBand, RadarMode.FrequencyAgile, 10.10, 4, false),
        ("Koksan Agile Jam-Resistant Dish", FrequencyBand.KuBand, RadarMode.FrequencyAgile, 16.60, 4, false),
        ("Yongbyon Perimeter Hopping Radar", FrequencyBand.XBand, RadarMode.FrequencyAgile, 9.45, 5, false),
        ("Kimchaek Agile Shore Battery", FrequencyBand.CBand, RadarMode.FrequencyAgile, 5.55, 3, false),
        ("Huichon Agile Valley Node", FrequencyBand.KuBand, RadarMode.FrequencyAgile, 14.30, 3, false),

        ("Pyongyang Metro Telemetry Loop", FrequencyBand.VhfUhf, RadarMode.EarlyWarning, 0.28, 0, true),
        ("Wonsan Holiday Light Controller", FrequencyBand.KuBand, RadarMode.ConicalScan, 13.90, 0, true),
        ("Nampo Grain Silo Level Sensor", FrequencyBand.KuBand, RadarMode.EarlyWarning, 17.10, 0, true),
        ("DMZ Tin-Can Acoustic Repeater", FrequencyBand.VhfUhf, RadarMode.Tracking, 0.52, 0, true),
        ("Sariwon Tractor Dispatch Link", FrequencyBand.SBand, RadarMode.FrequencyAgile, 2.30, 0, true),
        ("Hamhung Harbor Fog Horn Radar", FrequencyBand.XBand, RadarMode.ConicalScan, 8.40, 0, true),
        ("Chongjin Cold-Storage Telemetry", FrequencyBand.CBand, RadarMode.Tracking, 4.70, 0, true),
        ("Yalu Ice-Thickness Probe", FrequencyBand.VhfUhf, RadarMode.FrequencyAgile, 0.85, 0, true)
    ];

    public static MissionDossier GenerateDossier(int sortieNumber, int slotCount = 4, int? seed = null)
    {
        int safeSortie = Math.Max(1, sortieNumber);
        var rng = seed.HasValue ? new Random(HashCode.Combine(seed.Value, safeSortie)) : Random.Shared;

        int maxCatalogThreats = Math.Min(Catalog.Length, slotCount + 3);
        int threatCount = Math.Clamp(2 + safeSortie, 3, maxCatalogThreats);

        var threats = new List<ThreatEmitter>(threatCount);
        for (int i = 0; i < threatCount; i++)
        {
            var template = Catalog[rng.Next(Catalog.Length)];
            bool uncertain = safeSortie >= 2 && rng.NextDouble() < Math.Min(0.60, 0.25 + (safeSortie - 2) * 0.08);

            float x = 160f + (i * ((680f - 160f) / Math.Max(1, threatCount - 1))) + rng.Next(-28, 29);
            float y = 135f + rng.Next(-65, 185);

            int lethalityBoost = (safeSortie - 1) / 2;
            int scaledLethality = template.Decoy
                ? 0
                : Math.Clamp(template.Lethality + lethalityBoost, 1, 5);

            threats.Add(new ThreatEmitter
            {
                Id = $"THR-{safeSortie}-{i + 1}",
                Name = template.Name,
                Band = template.Band,
                Mode = template.Mode,
                FrequencyGhz = Math.Round(template.Ghz + (rng.NextDouble() - 0.5) * 0.3, 2),
                IsIntelUncertain = uncertain,
                IsDecoyOrLowPriority = template.Decoy,
                Lethality = scaledLethality,
                MapPosition = new Vector2(x, y),
                DetectionRadius = template.Decoy ? 110f : 150f + scaledLethality * 14f
            });
        }

        int dropZoneCount = Math.Clamp(3 + ((safeSortie - 1) / 2), 3, 5);
        var dropZones = new List<Vector2>(dropZoneCount);
        for (int d = 0; d < dropZoneCount; d++)
        {
            float baseX = Mathf.Lerp(180f, 740f, dropZoneCount == 1 ? 0.5f : (float)d / (dropZoneCount - 1));
            float baseY = (d % 2 == 0) ? 290f : 205f;
            dropZones.Add(new Vector2(
                baseX + rng.Next(-25, 26),
                baseY + rng.Next(-35, 36)));
        }

        int maxMemoryMb = Math.Max(75, 125 - (safeSortie - 1) * 8);
        int maxPowerWatts = Math.Max(65, 105 - (safeSortie - 1) * 7);

        return new MissionDossier
        {
            SortieNumber = safeSortie,
            Title = $"Night {safeSortie} Sortie",
            MaxMemoryMb = maxMemoryMb,
            MaxPowerWatts = maxPowerWatts,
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
using System;
using System.Collections.Generic;
using Godot;
using MindQuest.Core;

namespace MindQuest.Progression
{
    public class WorldZone
    {
        public string ZoneId { get; set; } = "";
        public string Name { get; set; } = "";
        public int MinLevel { get; set; }
        public int MaxLevel { get; set; }
        public Vector2 MapPosition { get; set; }
        public string BossName { get; set; } = "";
        public bool IsLocked { get; set; }
    }

    /// <summary>
    /// Landscape Pixel Art World Map Controller.
    /// Connects Tutorial Village, Java Kingdom, Python Realm, C# Empire, and Bug Citadel.
    /// </summary>
    public partial class WorldMapController : Control
    {
        public static readonly List<WorldZone> Zones = new()
        {
            new WorldZone
            {
                ZoneId = "TutorialVillage",
                Name = "Tutorial Village",
                MinLevel = 1,
                MaxLevel = 20,
                MapPosition = new Vector2(120, 360),
                BossName = "Syntax Minion"
            },
            new WorldZone
            {
                ZoneId = "JavaKingdom",
                Name = "Java Kingdom",
                MinLevel = 1,
                MaxLevel = 500,
                MapPosition = new Vector2(380, 240),
                BossName = "Java Bug Emperor"
            },
            new WorldZone
            {
                ZoneId = "PythonRealm",
                Name = "Python Realm",
                MinLevel = 501,
                MaxLevel = 1000,
                MapPosition = new Vector2(680, 480),
                BossName = "Python Shadow Serpent"
            },
            new WorldZone
            {
                ZoneId = "CSharpEmpire",
                Name = "C# Empire",
                MinLevel = 1001,
                MaxLevel = 1500,
                MapPosition = new Vector2(960, 260),
                BossName = "Ultimate Bug King"
            },
            new WorldZone
            {
                ZoneId = "BugCitadel",
                Name = "The Bug Citadel",
                MinLevel = 1500,
                MaxLevel = 1500,
                MapPosition = new Vector2(1160, 360),
                BossName = "Kernel Singularity"
            }
        };

        public event Action<WorldZone>? OnZoneSelected;

        public void SelectZone(string zoneId, int playerLevel)
        {
            var zone = Zones.Find(z => z.ZoneId == zoneId);
            if (zone != null)
            {
                if (playerLevel >= zone.MinLevel)
                {
                    OnZoneSelected?.Invoke(zone);
                }
                else
                {
                    GD.Print($"Zone {zone.Name} is locked! Requires Level {zone.MinLevel}.");
                }
            }
        }
    }
}

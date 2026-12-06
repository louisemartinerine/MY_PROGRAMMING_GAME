using System;
using Godot;
using MindQuest.Core;

namespace MindQuest.Progression
{
    public enum KingdomRealm
    {
        TutorialVillage,
        JavaKingdom,      // Lv 1 - 500
        PythonRealm,      // Lv 501 - 1000
        CSharpEmpire,     // Lv 1001 - 1500
        BugCitadel        // Endgame Arena
    }

    /// <summary>
    /// Manages the massive 1500-level progression curve, realm transitions, titles, and boss gates.
    /// </summary>
    public class ProgressionSystem
    {
        public const int MaxLevel = 1500;

        public static KingdomRealm GetRealmForLevel(int level)
        {
            if (level <= 0) return KingdomRealm.TutorialVillage;
            if (level <= 500) return KingdomRealm.JavaKingdom;
            if (level <= 1000) return KingdomRealm.PythonRealm;
            if (level <= 1500) return KingdomRealm.CSharpEmpire;
            return KingdomRealm.BugCitadel;
        }

        public static string GetRealmName(KingdomRealm realm) => realm switch
        {
            KingdomRealm.TutorialVillage => "Tutorial Village",
            KingdomRealm.JavaKingdom => "Java Kingdom (Lv. 1 - 500)",
            KingdomRealm.PythonRealm => "Python Realm (Lv. 501 - 1000)",
            KingdomRealm.CSharpEmpire => "C# Empire (Lv. 1001 - 1500)",
            KingdomRealm.BugCitadel => "The Bug Citadel",
            _ => "Unknown Realm"
        };

        public static string GetCurrentMajorBoss(int level)
        {
            if (level <= 500) return "Java Bug Emperor";
            if (level <= 1000) return "Python Shadow Serpent";
            return "Ultimate Bug King";
        }

        /// <summary>
        /// Exponential RPG level XP requirement curve: XP = (Level^1.85) * 80
        /// </summary>
        public static long GetXpRequiredForLevel(int level)
        {
            if (level <= 1) return 100;
            return (long)(Math.Pow(level, 1.85) * 80);
        }

        public static string GetTitleForLevel(int level)
        {
            if (level >= 1500) return "Supreme Debugger";
            if (level >= 1000) return "Python Grandmaster";
            if (level >= 500) return "Java Master";
            if (level >= 250) return "Code Architect";
            if (level >= 100) return "Senior Bug Stalker";
            if (level >= 50) return "Syntax Detective";
            if (level >= 20) return "Logic Hunter";
            return "Syntax Novice";
        }

        /// <summary>
        /// Adds XP to player, handling multiple level-ups and title rewards
        /// </summary>
        public static (bool leveledUp, int newLevel, string unlockedTitle) AddExperience(SaveSystem.PlayerSaveData player, long amount)
        {
            player.CurrentXP += amount;
            bool leveledUp = false;
            string newTitle = player.CurrentTitle;

            while (player.Level < MaxLevel)
            {
                long req = GetXpRequiredForLevel(player.Level);
                if (player.CurrentXP >= req)
                {
                    player.CurrentXP -= req;
                    player.Level++;
                    leveledUp = true;

                    // Level milestones
                    string milestoneTitle = GetTitleForLevel(player.Level);
                    if (milestoneTitle != player.CurrentTitle)
                    {
                        player.CurrentTitle = milestoneTitle;
                        newTitle = milestoneTitle;
                    }
                }
                else
                {
                    break;
                }
            }

            return (leveledUp, player.Level, newTitle);
        }
    }
}

using System;
using System.Collections.Generic;
using Godot;
using MindQuest.Core;

namespace MindQuest.Progression
{
    public class Achievement
    {
        public string Id { get; set; } = "";
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string RewardTitle { get; set; } = "";
        public string? RewardOutfit { get; set; }
        public string? RewardAccessory { get; set; }
        public bool IsUnlocked { get; set; }
    }

    public class AchievementManager
    {
        public static readonly List<Achievement> Achievements = new()
        {
            new Achievement
            {
                Id = "FirstBug",
                Title = "First Bug Squashed",
                Description = "Fix your very first bug in Tutorial Village.",
                RewardTitle = "Junior Patcher"
            },
            new Achievement
            {
                Id = "Level50",
                Title = "Syntax Sleuth",
                Description = "Reach Level 50 in the Java Kingdom.",
                RewardTitle = "Syntax Detective",
                RewardAccessory = "Programmer Glasses"
            },
            new Achievement
            {
                Id = "Level100",
                Title = "Century Debugger",
                Description = "Reach Level 100. Unlocked Code Architect skill.",
                RewardTitle = "Senior Bug Stalker",
                RewardOutfit = "Code Hunter Outfit"
            },
            new Achievement
            {
                Id = "Level500",
                Title = "Java Master",
                Description = "Reach Level 500 and defeat the Java Bug Emperor.",
                RewardTitle = "Java Master",
                RewardOutfit = "Java Master Armor"
            },
            new Achievement
            {
                Id = "Level1000",
                Title = "Python Grandmaster",
                Description = "Reach Level 1000 and defeat the Python Shadow Serpent.",
                RewardTitle = "Python Grandmaster",
                RewardOutfit = "Python Grandmaster Cloak"
            },
            new Achievement
            {
                Id = "Level1500",
                Title = "Bug King Slayer",
                Description = "Reach Level 1500 and destroy the Ultimate Bug King.",
                RewardTitle = "Supreme Debugger",
                RewardOutfit = "Supreme Debugger Suit",
                RewardAccessory = "Cyber Mask"
            }
        };

        public static List<Achievement> CheckMilestones(SaveSystem.PlayerSaveData player, HashSet<string> unlockedIds)
        {
            var newlyUnlocked = new List<Achievement>();

            foreach (var ach in Achievements)
            {
                if (unlockedIds.Contains(ach.Id)) continue;

                bool shouldUnlock = ach.Id switch
                {
                    "FirstBug" => player.TotalBugsSquashed >= 1,
                    "Level50" => player.Level >= 50,
                    "Level100" => player.Level >= 100,
                    "Level500" => player.Level >= 500,
                    "Level1000" => player.Level >= 1000,
                    "Level1500" => player.Level >= 1500,
                    _ => false
                };

                if (shouldUnlock)
                {
                    unlockedIds.Add(ach.Id);
                    ach.IsUnlocked = true;
                    newlyUnlocked.Add(ach);

                    if (!string.IsNullOrEmpty(ach.RewardTitle))
                    {
                        player.CurrentTitle = ach.RewardTitle;
                    }
                }
            }

            return newlyUnlocked;
        }
    }
}

using System;
using Godot;
using MindQuest.Core;

namespace MindQuest.Inventory
{
    public class InventoryManager
    {
        public bool UseHintToken(SaveSystem.PlayerSaveData player)
        {
            if (player.HintTokens > 0)
            {
                player.HintTokens--;
                return true;
            }
            return false;
        }

        public bool UseXpPotion(SaveSystem.PlayerSaveData player, out long xpGained)
        {
            xpGained = 0;
            if (player.XpPotions > 0)
            {
                player.XpPotions--;
                xpGained = 500 + (player.Level * 25);
                player.CurrentXP += xpGained;
                return true;
            }
            return false;
        }

        public bool UseLogicPotion(SaveSystem.PlayerSaveData player)
        {
            if (player.LogicPotions > 0)
            {
                player.LogicPotions--;
                // Buffs bug scan precision during current mission
                return true;
            }
            return false;
        }

        public void AddLoot(SaveSystem.PlayerSaveData player, string itemType, int count = 1)
        {
            switch (itemType.ToLower())
            {
                case "debugcrystal":
                case "debug crystal":
                case "debug crystals":
                    player.DebugCrystals += count;
                    break;
                case "logicpotion":
                case "logic potion":
                    player.LogicPotions += count;
                    break;
                case "xppotion":
                case "xp potion":
                    player.XpPotions += count;
                    break;
                case "codescroll":
                case "code scroll":
                    player.CodeScrolls += count;
                    break;
                case "hinttoken":
                case "hint token":
                    player.HintTokens += count;
                    break;
            }
        }
    }
}

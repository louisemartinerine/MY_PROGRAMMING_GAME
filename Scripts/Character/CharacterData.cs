using System.Collections.Generic;
using Godot;

namespace MindQuest.Character
{
    public class CharacterCustomizationOptions
    {
        public static readonly List<string> Hairstyles = new()
        {
            "Cyber Ponytail", "Pixie Buzz", "Spiky Anime", "Messy Hacker", "Long Flowing Waves",
            "Slicked Back Neon", "Afro Bun", "Dreadlocks Cyber", "Side Part Analyst", "Twin Braids",
            "Top Knot Ronin", "Classic Crew", "Undercut Shave", "Curtain Bangs", "Curly Taper",
            "Feathered Bob", "Mohawk Circuit", "V-Cut Rebel", "Fringe Terminal", "Wild Matrix Shag"
        };

        public static readonly Dictionary<string, Color> HairColors = new()
        {
            { "Black", new Color("#1a1a1a") },
            { "Brown", new Color("#5c3826") },
            { "Blue", new Color("#00d2ff") },
            { "Purple", new Color("#bd00ff") },
            { "Silver", new Color("#e0e0e0") },
            { "Gold", new Color("#ffd700") }
        };

        public static readonly List<string> FaceTypes = new()
        {
            "Friendly", "Serious", "Confident", "Determined"
        };

        public static readonly List<string> EyeShapes = new()
        {
            "Standard Sharp", "Focused Monocle", "Almond Cyber", "Wide Visionary"
        };

        public static readonly Dictionary<string, Color> EyeColors = new()
        {
            { "Cyan Neon", new Color("#00ffff") },
            { "Emerald Green", new Color("#00ff66") },
            { "Amber Gold", new Color("#ffaa00") },
            { "Ruby Red", new Color("#ff0055") },
            { "Deep Obsidian", new Color("#222222") }
        };

        public static readonly List<string> Accessories = new()
        {
            "None",
            "Programmer Glasses",
            "Headphones",
            "Cyber Mask",
            "Developer Cap"
        };

        public static readonly List<string> Outfits = new()
        {
            "Student Outfit",
            "Code Hunter Outfit",
            "Java Master Armor",
            "Python Grandmaster Cloak",
            "Supreme Debugger Suit"
        };
    }
}

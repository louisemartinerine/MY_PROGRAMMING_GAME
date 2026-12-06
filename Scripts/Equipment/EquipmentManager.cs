using System.Collections.Generic;

namespace MindQuest.Equipment
{
    public class EquipmentItem
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public int RequiredLevel { get; set; }
        public string Description { get; set; } = "";
        public int DebugPowerBonus { get; set; }
        public float XpMultiplier { get; set; } = 1.0f;
    }

    public class EquipmentManager
    {
        public static readonly List<EquipmentItem> Weapons = new()
        {
            new EquipmentItem
            {
                Id = "BasicKeyboard",
                Name = "Basic Keyboard",
                RequiredLevel = 1,
                Description = "A clackety membrane keyboard from the Tutorial Village.",
                DebugPowerBonus = 5,
                XpMultiplier = 1.0f
            },
            new EquipmentItem
            {
                Id = "DebugWand",
                Name = "Debug Wand",
                RequiredLevel = 20,
                Description = "A laser stylus that pulses when pointing at unhandled exceptions.",
                DebugPowerBonus = 25,
                XpMultiplier = 1.05f
            },
            new EquipmentItem
            {
                Id = "SyntaxBlade",
                Name = "Syntax Blade",
                RequiredLevel = 100,
                Description = "Forged from tempered silicon; cuts through tangled spaghetti code with ease.",
                DebugPowerBonus = 120,
                XpMultiplier = 1.15f
            },
            new EquipmentItem
            {
                Id = "JavaCompilerSword",
                Name = "Java Compiler Sword",
                RequiredLevel = 500,
                Description = "Trophy weapon taken from the Java Bug Emperor. Emits JVM bytecode sparks.",
                DebugPowerBonus = 600,
                XpMultiplier = 1.30f
            },
            new EquipmentItem
            {
                Id = "PythonSerpentStaff",
                Name = "Python Serpent Staff",
                RequiredLevel = 1000,
                Description = "Channeling dynamic duck typing and the power of the Python Shadow Serpent.",
                DebugPowerBonus = 1500,
                XpMultiplier = 1.50f
            },
            new EquipmentItem
            {
                Id = "DebuggerCore",
                Name = "Debugger Core",
                RequiredLevel = 1500,
                Description = "The supreme cosmic artifact of the Master Debugger. Omniscient logic awareness.",
                DebugPowerBonus = 5000,
                XpMultiplier = 2.0f
            }
        };

        public static EquipmentItem? GetWeaponForLevel(int level)
        {
            EquipmentItem? best = Weapons[0];
            foreach (var w in Weapons)
            {
                if (level >= w.RequiredLevel)
                {
                    best = w;
                }
            }
            return best;
        }
    }
}

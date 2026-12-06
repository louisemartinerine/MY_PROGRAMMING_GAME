using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using MindQuest.Core;
using MindQuest.Progression;

namespace MindQuest.Missions
{
    public class DailyQuestProgress
    {
        public string DateKey { get; set; } = DateTime.UtcNow.ToString("yyyy-MM-dd");
        public int BugsFixedToday { get; set; } = 0;
        public int MissionsCompletedToday { get; set; } = 0;
        public long XpEarnedToday { get; set; } = 0;

        public bool BugsFixedClaimed { get; set; } = false;
        public bool MissionsCompletedClaimed { get; set; } = false;
        public bool XpEarnedClaimed { get; set; } = false;
    }

    /// <summary>
    /// Coordinates the 2000+ Mission Catalog across Java Kingdom, Python Realm, and C# Empire.
    /// Supports hand-crafted milestones and procedural progressive challenges.
    /// </summary>
    public class MissionManager
    {
        private readonly Dictionary<int, MissionData> _missions = new();
        public DailyQuestProgress DailyProgress { get; private set; } = new();

        public MissionManager()
        {
            InitializeCuratedMissions();
        }

        public MissionData GetMission(int missionId)
        {
            if (_missions.TryGetValue(missionId, out var mission))
            {
                return mission;
            }

            // Procedurally generate progressive mission if above curated list (up to 2000+)
            return GenerateProceduralMission(missionId);
        }

        private void InitializeCuratedMissions()
        {
            // Level 1: Java Kingdom Entrance - Syntax Error
            _missions[1] = new MissionData
            {
                MissionId = 1,
                Title = "The Missing Semicolon",
                Description = "A rogue terminal instruction halted the village energy gate. Restore the terminal semicolon.",
                Type = MissionType.MainStory,
                Language = CodeLanguage.Java,
                TargetLevel = 1,
                BugCount = 1,
                BuggyCode = "public class EnergyGate {\n    public static void main(String[] args) {\n        System.out.println(\"Gate Opened\")\n    }\n}",
                ExpectedPattern = @"System\.out\.println\(\s*""Gate Opened""\s*\);",
                ExpectedKeywords = new List<string> { ";" },
                ProgressiveHints = new List<string>
                {
                    "Java statements must end with a specific punctuation mark.",
                    "Look at line 3: System.out.println(\"Gate Opened\") is missing something at the very end.",
                    "Append a semicolon ';' to line 3."
                },
                Explanation = "In Java, every statement must be terminated with a semicolon ';'.",
                XpReward = 100,
                GoldReward = 50
            };

            // Level 2: Java Kingdom - Logic Error (Math)
            _missions[2] = new MissionData
            {
                MissionId = 2,
                Title = "Price Calculation Anomaly",
                Description = "The item shop checkout decreases total when tax is applied! Correct the operator.",
                Type = MissionType.MainStory,
                Language = CodeLanguage.Java,
                TargetLevel = 2,
                BugCount = 1,
                BuggyCode = "public int calculateTotal(int price, int tax) {\n    // BUG: Subtracted tax instead of adding\n    return price - tax;\n}",
                ExpectedPattern = @"return\s+price\s*\+\s*tax\s*;",
                ForbiddenKeywords = new List<string> { "price - tax" },
                ExpectedKeywords = new List<string> { "+" },
                ProgressiveHints = new List<string>
                {
                    "Tax increases the price of an item.",
                    "Check the operator between price and tax on line 3.",
                    "Change 'price - tax' to 'price + tax'."
                },
                Explanation = "Logic bugs compile without errors but yield incorrect results.",
                XpReward = 150,
                GoldReward = 75
            };

            // Level 20: Java Kingdom - Off-by-one array index
            _missions[20] = new MissionData
            {
                MissionId = 20,
                Title = "Array Buffer Overflow",
                Description = "A radar scanner crashes when reading the last sensor probe. Fix the loop boundary.",
                Type = MissionType.MainStory,
                Language = CodeLanguage.Java,
                TargetLevel = 20,
                BugCount = 2,
                BuggyCode = "int[] sensors = new int[5];\nfor (int i = 0; i <= sensors.length; i++) {\n    sensors[i] = i * 10;\n}",
                ExpectedPattern = @"i\s*<\s*sensors\.length",
                ForbiddenKeywords = new List<string> { "<= sensors.length" },
                ProgressiveHints = new List<string>
                {
                    "Array indices run from 0 to length - 1.",
                    "The condition 'i <= sensors.length' accesses sensors[5], throwing ArrayIndexOutOfBoundsException.",
                    "Change '<=' to '<' in the for-loop condition."
                },
                Explanation = "Arrays in Java and C# are 0-indexed. Accessing index == length causes an out of bounds exception.",
                XpReward = 400,
                GoldReward = 200
            };

            // Level 500: BOSS - Java Bug Emperor
            _missions[500] = new MissionData
            {
                MissionId = 500,
                Title = "Confront the Java Bug Emperor",
                Description = "The Bug Emperor has infected the garbage collector with concurrent memory leaks and deadlock loops!",
                Type = MissionType.BossEncounter,
                Language = CodeLanguage.Java,
                TargetLevel = 500,
                BugCount = 5,
                BuggyCode = "public synchronized void transferFunds(Account from, Account to, int amt) {\n    synchronized(from) {\n        synchronized(to) {\n            from.withdraw(amt);\n            to.deposit(amt);\n        }\n    }\n}",
                ExpectedPattern = @"transferFunds",
                Explanation = "You neutralized the deadlock and freed the Java Kingdom! Awarded Java Master Title!",
                XpReward = 25000,
                GoldReward = 10000,
                ItemReward = "Java Compiler Sword"
            };

            // Level 501: Python Realm - Indentation & Dictionary Key
            _missions[501] = new MissionData
            {
                MissionId = 501,
                Title = "Serpent's Cipher Key",
                Description = "The dictionary lookup throws KeyError when decoding secret coordinates.",
                Type = MissionType.MainStory,
                Language = CodeLanguage.Python,
                TargetLevel = 501,
                BugCount = 1,
                BuggyCode = "def get_portal_target(routes, key):\n    if key in routes:\n        return routes[key]\n    return None",
                ExpectedPattern = @"return\s+routes\.get\(\s*key\s*,\s*None\s*\)|if\s+key\s+in\s+routes",
                ProgressiveHints = new List<string>
                {
                    "Safely retrieve values using dict.get(key, default).",
                    "Or ensure 'key in routes' guard is preserved."
                },
                Explanation = "Python dictionaries throw KeyError if accessed directly with [key] when the key is missing.",
                XpReward = 600,
                GoldReward = 250
            };

            // Level 1000: BOSS - Python Shadow Serpent
            _missions[1000] = new MissionData
            {
                MissionId = 1000,
                Title = "Confront the Python Shadow Serpent",
                Description = "The Shadow Serpent coiled around the asynchronous event loop with recursive call loops!",
                Type = MissionType.BossEncounter,
                Language = CodeLanguage.Python,
                TargetLevel = 1000,
                BugCount = 8,
                BuggyCode = "async def handle_requests(queue):\n    while not queue.empty():\n        task = await queue.get()\n        await task.execute()",
                ExpectedPattern = @"queue\.get\(\)",
                Explanation = "You conquered the Python Shadow Serpent! Awarded Python Grandmaster Title!",
                XpReward = 50000,
                GoldReward = 25000,
                ItemReward = "Python Serpent Staff"
            };

            // Level 1001: C# Empire - Nullable Reference & LINQ
            _missions[1001] = new MissionData
            {
                MissionId = 1001,
                Title = "The Null Sentinel",
                Description = "A LINQ First() call crashes when no elements match the predicate.",
                Type = MissionType.MainStory,
                Language = CodeLanguage.CSharp,
                TargetLevel = 1001,
                BugCount = 1,
                BuggyCode = "var activeCore = cores.First(c => c.IsOnline);",
                ExpectedPattern = @"cores\.FirstOrDefault\(\s*c\s*=>\s*c\.IsOnline\s*\)",
                ForbiddenKeywords = new List<string> { ".First(" },
                ExpectedKeywords = new List<string> { "FirstOrDefault" },
                ProgressiveHints = new List<string>
                {
                    ".First() throws InvalidOperationException if sequence contains no matching element.",
                    "Use FirstOrDefault to return null instead of throwing."
                },
                Explanation = "FirstOrDefault gracefully handles empty query results in LINQ.",
                XpReward = 1200,
                GoldReward = 500
            };

            // Level 1500: FINAL BOSS - Ultimate Bug King
            _missions[1500] = new MissionData
            {
                MissionId = 1500,
                Title = "The Bug King's Kernel Singularity",
                Description = "The Ultimate Bug King has broken the kernel fabric of the entire cyber realm. Fix the multi-threaded race condition!",
                Type = MissionType.BossEncounter,
                Language = CodeLanguage.CSharp,
                TargetLevel = 1500,
                BugCount = 15,
                BuggyCode = "public async Task ProcessPipelineAsync() {\n    await Parallel.ForEachAsync(tasks, async (t, ct) => {\n        await t.ExecuteAsync(ct);\n    });\n}",
                ExpectedPattern = @"Parallel\.ForEachAsync",
                Explanation = "The Bug King has fallen! You have achieved the supreme title: SUPREME DEBUGGER!",
                XpReward = 100000,
                GoldReward = 50000,
                ItemReward = "Debugger Core"
            };
        }

        private MissionData GenerateProceduralMission(int missionId)
        {
            var realm = ProgressionSystem.GetRealmForLevel(missionId);
            CodeLanguage lang = realm switch
            {
                KingdomRealm.JavaKingdom => CodeLanguage.Java,
                KingdomRealm.PythonRealm => CodeLanguage.Python,
                _ => CodeLanguage.CSharp
            };

            int bugDensity = Math.Max(1, (int)Math.Sqrt(missionId / 3.0));

            return new MissionData
            {
                MissionId = missionId,
                Title = $"Sector {missionId}: Algorithmic Integrity",
                Description = $"Eliminate {bugDensity} logic corruption bugs in the {realm} network node.",
                Type = missionId % 5 == 0 ? MissionType.SideQuest : MissionType.MainStory,
                Language = lang,
                TargetLevel = missionId,
                BugCount = bugDensity,
                BuggyCode = $"// Sector {missionId} Subsystem\n// Bug count: {bugDensity}\nint state = 0;\nstate = state + 1;",
                ExpectedKeywords = new List<string> { "state" },
                ProgressiveHints = new List<string>
                {
                    $"Inspect variable allocations in Sector {missionId}.",
                    "Ensure return signatures match the expected data structure."
                },
                Explanation = "Subsystem node stabilized with clean instruction execution.",
                XpReward = (long)(Math.Pow(missionId, 1.2) * 50),
                GoldReward = 20 + missionId * 3
            };
        }

        public void RecordBugFixed(SaveSystem.PlayerSaveData player, MissionData mission)
        {
            player.TotalBugsSquashed += mission.BugCount;
            DailyProgress.BugsFixedToday += mission.BugCount;
            DailyProgress.MissionsCompletedToday += 1;
            DailyProgress.XpEarnedToday += mission.XpReward;
        }
    }
}

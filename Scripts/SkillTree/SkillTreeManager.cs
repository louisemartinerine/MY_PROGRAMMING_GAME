using System;
using System.Collections.Generic;
using Godot;

namespace MindQuest.SkillTree
{
    public class DebugSkill
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int RequiredLevel { get; set; }
        public string IconCode { get; set; } = "🔍";
        public bool IsUnlocked { get; set; }
    }

    /// <summary>
    /// Manages unlocking and activating RPG Debugging Techniques.
    /// Powers in-game tools like Variable Watchers, CPU Tracers, and Heatmap Scanners.
    /// </summary>
    public class SkillTreeManager
    {
        public List<DebugSkill> AllSkills { get; private set; } = new();

        public SkillTreeManager()
        {
            InitializeSkills();
        }

        private void InitializeSkills()
        {
            AllSkills = new List<DebugSkill>
            {
                new DebugSkill
                {
                    Id = "SyntaxScanner",
                    Name = "Syntax Scanner",
                    Description = "Highlights unclosed brackets, missing semicolons, and indentation faults in real-time.",
                    RequiredLevel = 1,
                    IconCode = "⚡"
                },
                new DebugSkill
                {
                    Id = "VariableTracker",
                    Name = "Variable Tracker",
                    Description = "Displays live memory register values as code instructions step forward.",
                    RequiredLevel = 10,
                    IconCode = "📊"
                },
                new DebugSkill
                {
                    Id = "ExecutionTracer",
                    Name = "Execution Tracer",
                    Description = "Steps line-by-line through instruction pointers and call stacks.",
                    RequiredLevel = 20,
                    IconCode = "🔀"
                },
                new DebugSkill
                {
                    Id = "RuntimeVision",
                    Name = "Runtime Vision",
                    Description = "Detects null pointer references and array index out of bounds before running.",
                    RequiredLevel = 50,
                    IconCode = "👁️"
                },
                new DebugSkill
                {
                    Id = "LogicAnalyzer",
                    Name = "Logic Analyzer",
                    Description = "Compares truth tables and boolean condition branches to find logic discrepancies.",
                    RequiredLevel = 75,
                    IconCode = "🧠"
                },
                new DebugSkill
                {
                    Id = "CodeArchitect",
                    Name = "Code Architect",
                    Description = "Generates modular class inheritance diagrams and interface dependency graphs.",
                    RequiredLevel = 100,
                    IconCode = "🏛️"
                },
                new DebugSkill
                {
                    Id = "PerformanceInspector",
                    Name = "Performance Inspector",
                    Description = "Benchmarks Big-O time and space complexity and flags infinite recursion stacks.",
                    RequiredLevel = 250,
                    IconCode = "⚙️"
                },
                new DebugSkill
                {
                    Id = "MasterDebugger",
                    Name = "Master Debugger Core",
                    Description = "Instantly reveals thread concurrency deadlocks and memory corruption vectors.",
                    RequiredLevel = 500,
                    IconCode = "👑"
                }
            };
        }

        public void UpdateSkillUnlocks(int playerLevel, HashSet<string> unlockedIds)
        {
            foreach (var skill in AllSkills)
            {
                if (playerLevel >= skill.RequiredLevel)
                {
                    skill.IsUnlocked = true;
                    unlockedIds.Add(skill.Id);
                }
            }
        }
    }
}

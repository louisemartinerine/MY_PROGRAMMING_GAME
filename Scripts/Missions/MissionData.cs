using System.Collections.Generic;

namespace MindQuest.Missions
{
    public enum MissionType
    {
        MainStory,
        SideQuest,
        DailyBounty,
        BossEncounter
    }

    public enum CodeLanguage
    {
        Java,
        Python,
        CSharp
    }

    public class TestCase
    {
        public string Input { get; set; } = "";
        public string ExpectedOutput { get; set; } = "";
        public string Description { get; set; } = "";
    }

    public class MissionData
    {
        public int MissionId { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public MissionType Type { get; set; } = MissionType.MainStory;
        public CodeLanguage Language { get; set; } = CodeLanguage.Java;
        public int TargetLevel { get; set; } = 1;
        public int BugCount { get; set; } = 1;

        // Code and Verification
        public string BuggyCode { get; set; } = "";
        public string ExpectedPattern { get; set; } = ""; // Regex or exact AST pattern
        public List<string> ExpectedKeywords { get; set; } = new();
        public List<string> ForbiddenKeywords { get; set; } = new();
        public List<TestCase> TestCases { get; set; } = new();

        // Hints & Learning
        public List<string> ProgressiveHints { get; set; } = new();
        public string Explanation { get; set; } = "";

        // Rewards
        public long XpReward { get; set; } = 150;
        public long GoldReward { get; set; } = 50;
        public string? ItemReward { get; set; }
    }
}

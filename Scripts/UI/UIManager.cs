using Godot;
using MindQuest.Core;
using MindQuest.Debugging;
using MindQuest.Progression;

namespace MindQuest.UI
{
    /// <summary>
    /// Master UI Manager for Godot. Toggles screens, binds input forms, and coordinates views.
    /// </summary>
    public partial class UIManager : Control
    {
        [Export] public Control? LoginScreen;
        [Export] public Control? CharacterCreationScreen;
        [Export] public Control? WorldMapScreen;
        [Export] public Control? DebuggingArenaScreen;
        [Export] public Control? BossBattleScreen;
        [Export] public Control? SkillTreeScreen;
        [Export] public Control? InventoryScreen;
        [Export] public Control? ProfileScreen;

        // HUD Elements
        [Export] public Label? LevelLabel;
        [Export] public Label? XpLabel;
        [Export] public Label? GoldLabel;
        [Export] public Label? TitleLabel;
        [Export] public ProgressBar? XpProgressBar;

        public override void _Ready()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged += UpdateViewForState;
                GameManager.Instance.OnLevelUp += HandleLevelUpNotification;
                UpdateHUD();
                UpdateViewForState(GameManager.Instance.CurrentState);
            }
        }

        public void UpdateViewForState(GameState state)
        {
            if (LoginScreen != null) LoginScreen.Visible = state == GameState.AccountLogin;
            if (CharacterCreationScreen != null) CharacterCreationScreen.Visible = state == GameState.CharacterCreation;
            if (WorldMapScreen != null) WorldMapScreen.Visible = state == GameState.WorldMap;
            if (DebuggingArenaScreen != null) DebuggingArenaScreen.Visible = state == GameState.DebuggingArena;
            if (BossBattleScreen != null) BossBattleScreen.Visible = state == GameState.BossBattle;
            if (SkillTreeScreen != null) SkillTreeScreen.Visible = state == GameState.SkillTree;
            if (InventoryScreen != null) InventoryScreen.Visible = state == GameState.Inventory;
            if (ProfileScreen != null) ProfileScreen.Visible = state == GameState.Profile;

            UpdateHUD();
        }

        public void UpdateHUD()
        {
            if (GameManager.Instance == null) return;
            var player = GameManager.Instance.SaveSys.CurrentData;

            if (LevelLabel != null) LevelLabel.Text = $"Lv. {player.Level}";
            if (GoldLabel != null) GoldLabel.Text = $"💰 {player.Gold:N0}";
            if (TitleLabel != null) TitleLabel.Text = $"[{player.CurrentTitle}]";

            long reqXp = Progression.ProgressionSystem.GetXpRequiredForLevel(player.Level);
            if (XpLabel != null) XpLabel.Text = $"XP: {player.CurrentXP:N0} / {reqXp:N0}";
            if (XpProgressBar != null)
            {
                XpProgressBar.MaxValue = reqXp;
                XpProgressBar.Value = player.CurrentXP;
            }
        }

        private void HandleLevelUpNotification(int newLevel, string newTitle)
        {
            GD.Print($"🎉 LEVEL UP! Reached Level {newLevel} - Title: {newTitle}");
            UpdateHUD();
        }
    }
}

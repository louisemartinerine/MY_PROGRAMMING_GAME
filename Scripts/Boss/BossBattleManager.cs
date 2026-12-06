using System;
using Godot;

namespace MindQuest.Boss
{
    public class BossProfile
    {
        public string Name { get; set; } = "";
        public int Level { get; set; }
        public int MaxHealth { get; set; }
        public int CurrentHealth { get; set; }
        public string SpecialAttackName { get; set; } = "";
        public string TitleAwarded { get; set; } = "";
        public string RewardWeapon { get; set; } = "";
    }

    /// <summary>
    /// Manages the intense multi-phase Boss Battles at Levels 500, 1000, and 1500.
    /// Real-time battle loop where fixing code inflicts damage on the Boss.
    /// </summary>
    public partial class BossBattleManager : Node
    {
        public BossProfile? CurrentBoss { get; private set; }
        public float BattleTimer { get; private set; }
        public bool IsBattleActive { get; private set; }

        public event Action<int, int>? OnBossHealthChanged;
        public event Action<string>? OnBossAttackWarning;
        public event Action<BossProfile>? OnBossDefeated;
        public event Action? OnPlayerGlitchDefeat;

        public void StartBossEncounter(int level)
        {
            CurrentBoss = level switch
            {
                >= 1500 => new BossProfile
                {
                    Name = "Ultimate Bug King",
                    Level = 1500,
                    MaxHealth = 10000,
                    CurrentHealth = 10000,
                    SpecialAttackName = "Kernel Memory Singularity",
                    TitleAwarded = "Supreme Debugger",
                    RewardWeapon = "Debugger Core"
                },
                >= 1000 => new BossProfile
                {
                    Name = "Python Shadow Serpent",
                    Level = 1000,
                    MaxHealth = 5000,
                    CurrentHealth = 5000,
                    SpecialAttackName = "Infinite Async Recursion Loop",
                    TitleAwarded = "Python Grandmaster",
                    RewardWeapon = "Python Serpent Staff"
                },
                _ => new BossProfile
                {
                    Name = "Java Bug Emperor",
                    Level = 500,
                    MaxHealth = 2500,
                    CurrentHealth = 2500,
                    SpecialAttackName = "Garbage Collection Deadlock",
                    TitleAwarded = "Java Master",
                    RewardWeapon = "Java Compiler Sword"
                }
            };

            BattleTimer = 60.0f; // 60 seconds per phase
            IsBattleActive = true;
            OnBossHealthChanged?.Invoke(CurrentBoss.CurrentHealth, CurrentBoss.MaxHealth);
            OnBossAttackWarning?.Invoke($"{CurrentBoss.Name} casts {CurrentBoss.SpecialAttackName}!");
        }

        public void ApplyPlayerBugFixDamage(int damage)
        {
            if (!IsBattleActive || CurrentBoss == null) return;

            CurrentBoss.CurrentHealth = Math.Max(0, CurrentBoss.CurrentHealth - damage);
            OnBossHealthChanged?.Invoke(CurrentBoss.CurrentHealth, CurrentBoss.MaxHealth);

            if (CurrentBoss.CurrentHealth <= 0)
            {
                IsBattleActive = false;
                OnBossDefeated?.Invoke(CurrentBoss);
            }
        }

        public override void _Process(double delta)
        {
            if (!IsBattleActive) return;

            BattleTimer -= (float)delta;
            if (BattleTimer <= 0)
            {
                // Boss attack executes
                OnPlayerGlitchDefeat?.Invoke();
                IsBattleActive = false;
            }
        }
    }
}

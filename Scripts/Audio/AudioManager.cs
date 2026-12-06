using Godot;

namespace MindQuest.Audio
{
    /// <summary>
    /// Retro 8-bit / 16-bit Chiptune Audio & SFX Controller.
    /// Supports sound effects for typing, bug fixes, errors, level ups, and boss encounters.
    /// </summary>
    public partial class AudioManager : Node
    {
        public static AudioManager? Instance { get; private set; }

        private AudioStreamPlayer? _bgmPlayer;
        private AudioStreamPlayer? _sfxPlayer;

        public override void _Ready()
        {
            Instance = this;

            _bgmPlayer = new AudioStreamPlayer { Bus = "Music" };
            AddChild(_bgmPlayer);

            _sfxPlayer = new AudioStreamPlayer { Bus = "SFX" };
            AddChild(_sfxPlayer);
        }

        public void PlaySfx(string sfxName)
        {
            // Plays sound effect with slight random pitch for retro dynamic feel
            if (_sfxPlayer == null) return;
            _sfxPlayer.PitchScale = (float)GD.RandRange(0.95, 1.05);
            // In full game, load pre-bundled .wav / .ogg
            // e.g. _sfxPlayer.Stream = GD.Load<AudioStream>($"res://Assets/Audio/{sfxName}.wav");
            // _sfxPlayer.Play();
        }

        public void PlayBgm(string themeName)
        {
            // e.g. "cyber_city", "java_palace", "python_swamp", "csharp_citadel", "boss_battle"
        }
    }
}

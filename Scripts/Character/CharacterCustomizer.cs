using Godot;
using MindQuest.Core;

namespace MindQuest.Character
{
    /// <summary>
    /// Controls the modular layered pixel character sprite rendering in Godot.
    /// Manages hair, eyes, skin, outfits, accessories, and pixel animations (Idle, Type, Victory).
    /// </summary>
    public partial class CharacterCustomizer : Node2D
    {
        [Export] public Sprite2D? BaseBodySprite;
        [Export] public Sprite2D? OutfitSprite;
        [Export] public Sprite2D? FaceSprite;
        [Export] public Sprite2D? EyesSprite;
        [Export] public Sprite2D? HairSprite;
        [Export] public Sprite2D? AccessorySprite;
        [Export] public AnimationPlayer? AnimPlayer;

        public void ApplyCustomization(SaveSystem.PlayerSaveData data)
        {
            // Apply hair color modulation
            if (CharacterCustomizationOptions.HairColors.TryGetValue(data.HairColor, out Color hairCol))
            {
                if (HairSprite != null) HairSprite.Modulate = hairCol;
            }

            // Apply eye color modulation
            if (CharacterCustomizationOptions.EyeColors.TryGetValue(data.EyeColor, out Color eyeCol))
            {
                if (EyesSprite != null) EyesSprite.Modulate = eyeCol;
            }

            // Visible accessories
            if (AccessorySprite != null)
            {
                AccessorySprite.Visible = data.Accessory != "None";
            }

            PlayIdleAnimation();
        }

        public void PlayIdleAnimation()
        {
            AnimPlayer?.Play("idle_breathe");
        }

        public void PlayDebuggingAnimation()
        {
            AnimPlayer?.Play("typing_code");
        }

        public void PlayVictoryAnimation()
        {
            AnimPlayer?.Play("victory_fistpump");
        }
    }
}

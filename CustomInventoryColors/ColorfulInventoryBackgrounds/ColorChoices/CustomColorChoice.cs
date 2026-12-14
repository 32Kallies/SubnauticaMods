using UnityEngine;

namespace ColorfulInventoryBackgrounds.ColorChoices;

internal class CustomColorChoice : ColorChoice
{
    private readonly CustomBackground _customBackground;

    public CustomColorChoice(CustomBackground customBackground) : base(customBackground.name + " (Custom)", Color.white)
    {
        _customBackground = customBackground;
    }
    
    public override Sprite GetSprite(BackgroundType backgroundType)
    {
        if (CachedSprite == null)
        {
            CachedSprite = BackgroundIconGenerator.TextureToBackgroundSprite(_customBackground.texture);
        }
        return CachedSprite;
    }

    public override Color TextColor(BackgroundType backgroundType)
    {
        return BackgroundIconGenerator.GetRepresentationalColor(GetSprite(backgroundType).texture);
    }
}
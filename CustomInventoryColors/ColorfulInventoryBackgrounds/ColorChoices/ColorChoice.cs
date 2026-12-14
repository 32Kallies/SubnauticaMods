using UnityEngine;

namespace ColorfulInventoryBackgrounds.ColorChoices;

internal class ColorChoice
{
    private readonly string _name;
    private readonly Color _color;

    protected Sprite CachedSprite;

    public ColorChoice(string name, Color color)
    {
        _name = name;
        _color = color;
    }

    protected virtual string GetName(BackgroundType backgroundType)
    {
        return _name;
    }

    public string GetColoredNameString(BackgroundType backgroundType)
    {
        return $"<color=#{ColorUtility.ToHtmlStringRGB(TextColor(backgroundType))}>{GetName(backgroundType)}</color>";
    }

    public virtual Sprite GetSprite(BackgroundType backgroundType)
    {
        if (CachedSprite == null)
        {
            CachedSprite = BackgroundIconGenerator.CreatePaintedIcon(_color);
        }
        return CachedSprite;
    }

    // call this method when the sprite of a color choice needs to be changed
    public virtual void RefreshSprite()
    {
        CachedSprite = null;
    }

    public virtual Color TextColor(BackgroundType backgroundType)
    {
        return _color;
    }
}
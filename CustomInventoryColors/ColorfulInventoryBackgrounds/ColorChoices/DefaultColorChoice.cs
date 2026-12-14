using System.Collections.Generic;
using UnityEngine;

namespace ColorfulInventoryBackgrounds.ColorChoices;

// this class defines the default color choice for ALL background types!
internal class DefaultColorChoice : ColorChoice
{
    public DefaultColorChoice() : base("Default", Color.white)
    {
    }

    protected override string GetName(BackgroundType backgroundType)
    {
        if (backgroundType.UseEnum)
        {
            switch (backgroundType.enumValue)
            {
                case CraftData.BackgroundType.Normal:
                    return "Default (blue)";
                case CraftData.BackgroundType.Blueprint:
                    return "Default (purple)";
                case CraftData.BackgroundType.PlantWater:
                    return "Default (blue)";
                case CraftData.BackgroundType.PlantWaterSeed:
                    return "Default (blue)";
                case CraftData.BackgroundType.PlantAir:
                    return "Default (green)";
                case CraftData.BackgroundType.PlantAirSeed:
                    return "Default (green)";
                case CraftData.BackgroundType.ExosuitArm:
                    return "Default (purple)";
                default:
                    return "Unknown";
            }
        }

        switch (backgroundType.stringValue)
        {
            default:
                return GetColoredNameString(new BackgroundType(CraftData.BackgroundType.Normal));
        }
    }

    private Sprite _defaultSprite; // sprite used for "normal items"
    private Dictionary<CraftData.BackgroundType, Sprite> _backgroundSprites = new(); // default background sprites for all of the vanilla background types

    private void CacheBackgroundSprite(CraftData.BackgroundType type, Sprite sprite)
    {
        if (!_backgroundSprites.ContainsKey(type))
        {
            _backgroundSprites.Add(type, sprite);
            return;
        }
        _backgroundSprites[type] = sprite;
    }

    private bool BackgroundSpriteCached(CraftData.BackgroundType type)
    {
        return _backgroundSprites.ContainsKey(type);
    }

    private Sprite GetBackgroundSprite(CraftData.BackgroundType type)
    {
        if (_backgroundSprites.TryGetValue(type, out var sprite))
        {
            return sprite;
        }
        return null;
    }

    public override Sprite GetSprite(BackgroundType backgroundType)
    {
        if (backgroundType.VanillaBackground)
        {
            var vanillaBackgroundType = backgroundType.enumValue;
            if (!BackgroundSpriteCached(vanillaBackgroundType))
            {
                CacheBackgroundSprite(vanillaBackgroundType, BackgroundDataManager.GetBackgroundData(backgroundType).DefaultSprite);
            }
            return GetBackgroundSprite(vanillaBackgroundType);
        }
        else if (_defaultSprite == null)
        {
            _defaultSprite = BackgroundDataManager.GetDefaultBackgroundData().DefaultSprite;
        }
        return _defaultSprite;
    }

    public override void RefreshSprite()
    {
        _backgroundSprites = new Dictionary<CraftData.BackgroundType, Sprite>();
        _defaultSprite = null;
    }

    public override Color TextColor(BackgroundType backgroundType)
    {
        return Color.white;
    }
}
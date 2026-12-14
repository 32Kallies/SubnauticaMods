using HarmonyLib;
using UnityEngine;

namespace ColorfulInventoryBackgrounds.Patches;

[HarmonyPatch(typeof(SpriteManager))]
file static class SpriteManagerPatches
{
    // public static Atlas.Sprite GetBackground(CraftData.BackgroundType backgroundType)
    [HarmonyPatch(nameof(SpriteManager.GetBackground))] // original method gets an Atlas.Sprite for the item background
    [HarmonyPatch(new[] { typeof(TechType) })] // clarify the correct method overload
    [HarmonyPrefix]
    private static bool SetBackgroundSpritePostfix(TechType techType, ref Sprite __result)
    {
        var actualBackgroundType = BackgroundTypeManager.GetBackgroundType(techType);
        var backgroundData = actualBackgroundType.GetData();
        if (backgroundData == null)
        {
            return true;
        }
        var backgroundDataId = backgroundData.ID;
        var choiceIndex = Plugin.ModConfig.GetSelectedIndexForBackground(backgroundDataId);
        if (choiceIndex < 0) // if invalid (-1), use original background
        {
            return true;
        }
        var choice = ColorChoiceManager.GetColorChoiceAtIndex(choiceIndex);
        __result = choice.GetSprite(actualBackgroundType);
        return false;
    }
}
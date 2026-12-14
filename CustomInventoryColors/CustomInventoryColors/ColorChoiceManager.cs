using System.Collections.Generic;
using CustomInventoryColors.ColorChoices;
using UnityEngine;

namespace CustomInventoryColors;

internal static class ColorChoiceManager
{
    public static void Initialize()
    {
        ColorChoices = new List<ColorChoice>(_defaultColorChoices);
        foreach (var loadedBackground in CustomColorChoiceManager.LoadedBackgrounds)
        {
            ColorChoices.Add(new CustomColorChoice(loadedBackground));
        }
        _initialized = true;
    }

    public static List<ColorChoice> ColorChoices;

    private static bool _initialized = false;

    private static ColorChoice[] _defaultColorChoices = new ColorChoice[]
    {
        new DefaultColorChoice(),
        new("Red", new Color(255f / 255, 40f / 255, 40f / 255)),
        new("Orange", new Color(255f / 255, 110f / 255, 3f / 255)),
        new("Yellow", new Color(252f / 255, 227f / 255, 3f / 255)),
        new("Green", new Color(88f / 255, 232f / 255, 84f / 255)),
        new("Dark Green", new Color(30f / 255, 134f / 255, 40f / 255)),
        new("Cyan", new Color(0f, 0.85f, 0.98f)),
        new("Purple", new Color(140f / 255, 86f / 255, 255f / 255)),
        new("Pink", new Color(255f / 255, 66f / 255, 207f / 255)),
        new("White", new Color(1, 1, 1)),
        new("Gray", new Color(0.5f, 0.5f, 0.5f)),
    };

    public static void RefreshAll()
    {
        if (!_initialized)
        {
            return;
        }
        foreach (var choice in ColorChoices)
        {
            choice.RefreshSprite();
        }
    }

    public static ColorChoice GetColorChoiceAtIndex(int index)
    {
        return ColorChoices[index];
    }

    public static string[] GetColorChoiceNames(BackgroundType backgroundType)
    {
        var colorChoicesAsString = new string[ColorChoices.Count];
        for (int i = 0; i < ColorChoices.Count; i++)
        {
            colorChoicesAsString[i] = ColorChoices[i].GetColoredNameString(backgroundType);
        }
        return colorChoicesAsString;
    }

    // old comment, not gonna fix the code tho: ModOptions class is extremely limited, that is why I HAVE to do this
    public static int ChoiceNameToIndex(string backgroundDataID, string choiceOption)
    {
        foreach (var backgroundData in BackgroundDataManager.BackgroundsDatas)
        {
            if (backgroundData.ID == backgroundDataID)
            {
                for (int i = 0; i < ColorChoices.Count; i++)
                {
                    if (ColorChoices[i].GetColoredNameString(backgroundData.BackgroundType) == choiceOption)
                    {
                        return i;
                    }
                }
            }
        }
        return 0;
    }
}
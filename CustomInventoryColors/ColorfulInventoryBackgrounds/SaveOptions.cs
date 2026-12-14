using System.Collections.Generic;
using Nautilus.Json;

namespace ColorfulInventoryBackgrounds;

internal class SaveOptions : ConfigFile
{
    public Dictionary<string, int> BackgroundColorChoices = new(); // id - value

    public int GetBackgroundColorChoice(string backgroundTypeID)
    {
        if (BackgroundColorChoices.TryGetValue(backgroundTypeID, out int value))
        {
            return value;
        }
        return 0;
    }
}
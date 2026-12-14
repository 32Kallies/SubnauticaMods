using System.Collections.Generic;
using System.IO;

namespace ColorfulInventoryBackgrounds;

internal static class CustomColorChoiceManager
{
    public static IReadOnlyList<CustomBackground> LoadedBackgrounds => _loadedBackgrounds;
    private static CustomBackground[] _loadedBackgrounds;
    private static readonly string[] ValidFileExtensions = new string[] { ".png" };
    private static readonly bool IncludeFileExtension = true;

    private static string GetCustomFolderPath()
    {
        return Plugin.GetPathInAssetsFolder("Custom");
    }

    private static bool GetFileExtensionValid(string extensionWithPeriod)
    {
        foreach (var valid in ValidFileExtensions)
        {
            if (extensionWithPeriod.Equals(valid))
                return true;
        }

        return false;
    }

    public static void LoadCustomFiles()
    {
        var imageFiles = Directory.GetFiles(GetCustomFolderPath());
        var backgrounds = new List<CustomBackground>();
        foreach (var imagePath in imageFiles)
        {
            var extension = Path.GetExtension(imagePath);
            if (GetFileExtensionValid(extension))
            {
                backgrounds.Add(new CustomBackground(
                    IncludeFileExtension
                        ? Path.GetFileName(imagePath)
                        : Path.GetFileNameWithoutExtension(imagePath),
                    BackgroundIconGenerator.LoadTextureFromFile(imagePath)));
            }
        }

        _loadedBackgrounds = backgrounds.ToArray();
    }
}
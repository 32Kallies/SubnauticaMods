using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;

namespace CustomInventoryColors;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus", "1.0.0.57")]
internal class Plugin : BaseUnityPlugin
{
    public new static ManualLogSource Logger { get; private set; }

    private static Assembly Assembly { get; } = Assembly.GetExecutingAssembly();

    internal static string AssetFolderPath { get; } = Path.Combine(Path.GetDirectoryName(Assembly.Location), "Assets");
    internal static Options ModConfig { get; private set; }

    private void Awake()
    {
        // set project-scoped logger instance
        Logger = base.Logger;
        
        CustomColorChoiceManager.LoadCustomFiles();
        ColorChoiceManager.Initialize();
        ModConfig = new Options();
        OptionsPanelHandler.RegisterModOptions(ModConfig);
        Harmony.CreateAndPatchAll(Assembly, $"{PluginInfo.PLUGIN_GUID}");
        WaitScreenHandler.RegisterLateLoadTask(PluginInfo.PLUGIN_NAME,
            _ => BackgroundTypeAssociations.RefreshAllBackgroundTypes());
        
        Logger.LogInfo($"Plugin {PluginInfo.PLUGIN_GUID} is loaded!");
    }

    internal static string GetPathInAssetsFolder(string pathRelativeToAssetsFolder)
    {
        return Path.Combine(AssetFolderPath, pathRelativeToAssetsFolder);
    }
}
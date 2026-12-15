using System.Collections.Generic;
using Nautilus.Options;

namespace CustomInventoryColors;

public class Options : ModOptions
{
    private readonly SaveOptions _savedOptions;

    public Options() : base("Inventory Color Customization")
    {
        _savedOptions = new SaveOptions();
        _savedOptions.Load();
        EnsureSettingsAreValid();
        BuildModOptions();
    }
    
    private void EnsureSettingsAreValid()
    {
        if (ColorChoiceManager.ColorChoices == null || _savedOptions == null || _savedOptions.BackgroundColorChoices == null) return;
        int maxChoices = ColorChoiceManager.ColorChoices.Count;
        string[] keys = new string[_savedOptions.BackgroundColorChoices.Count];
        _savedOptions.BackgroundColorChoices.Keys.CopyTo(keys, 0);
        foreach (var key in keys)
        {
            if (_savedOptions.BackgroundColorChoices[key] >= maxChoices)
            {
                _savedOptions.BackgroundColorChoices[key] = 0;
            }
        }
    }

    private void BuildModOptions()
    {
        AddBackgroundColorOption(new BackgroundType(CraftData.BackgroundType.Normal), "Normal Item Color");
        AddBackgroundColorOption(new BackgroundType(CraftData.BackgroundType.ExosuitArm), "Exosuit Arms Color");
        AddBackgroundColorOption(new BackgroundType(CraftData.BackgroundType.PlantWater), "Water Flora Color");
        AddBackgroundColorOption(new BackgroundType(CraftData.BackgroundType.PlantWaterSeed), "Water Seeds Color");
        AddBackgroundColorOption(new BackgroundType(CraftData.BackgroundType.PlantAir), "Air Flora Color");
        AddBackgroundColorOption(new BackgroundType(CraftData.BackgroundType.PlantAirSeed), "Air Seeds Color");
        AddBackgroundColorOption(new BackgroundType(BackgroundTypeAssociations.Category_Creatures), "Creatures Color");
        AddBackgroundColorOption(new BackgroundType(BackgroundTypeAssociations.Category_Precursor), "Precursor Items Color");
        AddBackgroundColorOption(new BackgroundType(BackgroundTypeAssociations.Category_Tools), "Tools Color");
        AddBackgroundColorOption(new BackgroundType(BackgroundTypeAssociations.Category_Equipment), "Equipment Color");
        AddBackgroundColorOption(new BackgroundType(BackgroundTypeAssociations.Category_Vehicles), "Vehicle Colors");
        AddBackgroundColorOption(new BackgroundType(BackgroundTypeAssociations.Category_UpgradeModules), "Upgrade Colors");
        AddBackgroundColorOption(new BackgroundType(BackgroundTypeAssociations.Category_Buildable), "Constructable Colors");
        AddBackgroundColorOption(new BackgroundType(BackgroundTypeAssociations.Category_Deployables), "Deployables Colors");
        AddBackgroundColorOption(new BackgroundType(BackgroundTypeAssociations.Category_Food), "Food Colors");
        AddBackgroundColorOption(new BackgroundType(BackgroundTypeAssociations.Category_Drinks), "Drink Colors");
        
        // AddBackgroundColorOption(CraftData.BackgroundType.Blueprint, "Blueprint Color (Unused)");
    }

    private void AddBackgroundColorOption(BackgroundType backgroundType, string label)
    {
        string id = backgroundType.GetData().ID;
        string[] choices = ColorChoiceManager.GetColorChoiceNames(backgroundType);
        int index = _savedOptions.GetBackgroundColorChoice(BackgroundDataManager.GetBackgroundData(backgroundType).ID);
        var option = ModChoiceOption<string>.Create(id, label, choices, index, tooltip: "Only applies to newly picked up items while in-game.");
        option.OnChanged += OnChoiceChanged;
        AddItem(option);
    }
    
    private void OnChoiceChanged(object sender, ChoiceChangedEventArgs<string> eventArgs)
    {
        var key = eventArgs.Id;
        int value = ColorChoiceManager.ChoiceNameToIndex(key, eventArgs.Value);
        _savedOptions.BackgroundColorChoices ??= new Dictionary<string, int>();
        var dict = _savedOptions.BackgroundColorChoices;
        dict[key] = value;
        _savedOptions.Save();
    }

    public int GetSelectedIndexForBackground(string backgroundType)
    {
        return _savedOptions.GetBackgroundColorChoice(backgroundType);
    }
}
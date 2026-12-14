using System;
using System.Collections.Generic;

namespace CustomInventoryColors;

internal static class BackgroundTypeManager
{
    private static bool _initializedDictionary;
    private static Dictionary<TechType, string> _customCategorizations;

    public const string Category_Creatures = "Creatures";
    public const string Category_Precursor = "Precursor";
    public const string Category_Tools = "Tools";
    public const string Category_Deployables = "Deployables";
    public const string Category_FoodDrinks = "FoodDrinks";

    private static readonly BackgroundType CreatureBackgroundType = new(Category_Creatures);
    private static readonly BackgroundType PrecursorBackgroundType = new(Category_Precursor);
    private static readonly BackgroundType ToolsBackgroundType = new(Category_Tools);
    private static readonly BackgroundType DeployablesBackgroundType = new(Category_Deployables);
    private static readonly BackgroundType FoodDrinksBackgroundType = new(Category_FoodDrinks);
    
    public static BackgroundType GetBackgroundType(TechType tech)
    {
        if (!_initializedDictionary)
        {
            PopulateDictionary();
        }

        if (_customCategorizations.TryGetValue(tech, out var category))
        {
            switch (category)
            {
                default:
                    break;
                case Category_Creatures:
                    return CreatureBackgroundType;
                case Category_Precursor:
                    return PrecursorBackgroundType;
                case Category_Tools:
                    return ToolsBackgroundType;
                case Category_Deployables:
                    return DeployablesBackgroundType;
                case Category_FoodDrinks:
                    return FoodDrinksBackgroundType;
            }
        }
        return new BackgroundType(TechData.GetBackgroundType(tech));
    }

    private static void PopulateDictionary()
    {
        _customCategorizations = new Dictionary<TechType, string>();
        foreach (var behaviour in CreatureData.behaviourTypeList)
        {
            _customCategorizations.Add(behaviour.Key, Category_Creatures);
        }

        // TODO: automatically determine by TechGroup (later in loading?)
        /*
         * Vehicles
         * Don't override ones set by mods
         * determine tablets by items in the Equipment tab ending in "tablet"
         * electronics starting in "Ion"
         */
        
        // precursor
        _customCategorizations.Add(TechType.PrecursorKey_Purple, Category_Precursor);
        _customCategorizations.Add(TechType.PrecursorKey_Orange, Category_Precursor);
        _customCategorizations.Add(TechType.PrecursorKey_Blue, Category_Precursor);
        _customCategorizations.Add(TechType.PrecursorKey_White, Category_Precursor);
        _customCategorizations.Add(TechType.PrecursorKey_Red, Category_Precursor);
        _customCategorizations.Add(TechType.PrecursorIonCrystal, Category_Precursor);
        _customCategorizations.Add(TechType.PrecursorIonPowerCell, Category_Precursor);
        _customCategorizations.Add(TechType.PrecursorIonBattery, Category_Precursor);

        // tools
        _customCategorizations.Add(TechType.Terraformer, Category_Tools);
        _customCategorizations.Add(TechType.Transfuser, Category_Tools);
        _customCategorizations.Add(TechType.AirBladder, Category_Tools);
        _customCategorizations.Add(TechType.Flare, Category_Tools);
        _customCategorizations.Add(TechType.Flashlight, Category_Tools);
        _customCategorizations.Add(TechType.Builder, Category_Tools);
        _customCategorizations.Add(TechType.LaserCutter, Category_Tools);
        _customCategorizations.Add(TechType.LEDLight, Category_Tools);
        _customCategorizations.Add(TechType.DiveReel, Category_Tools);
        _customCategorizations.Add(TechType.PropulsionCannon, Category_Tools);
        _customCategorizations.Add(TechType.Welder, Category_Tools);
        _customCategorizations.Add(TechType.RepulsionCannon, Category_Tools);
        _customCategorizations.Add(TechType.Scanner, Category_Tools);
        _customCategorizations.Add(TechType.StasisRifle, Category_Tools);
        _customCategorizations.Add(TechType.Knife, Category_Tools);
        _customCategorizations.Add(TechType.HeatBlade, Category_Tools);
        _customCategorizations.Add(TechType.FireExtinguisher, Category_Tools);

        // deployables
        _customCategorizations.Add(TechType.Beacon, Category_Deployables);
        _customCategorizations.Add(TechType.CyclopsDecoy, Category_Deployables);
        _customCategorizations.Add(TechType.Gravsphere, Category_Deployables);
        _customCategorizations.Add(TechType.Constructor, Category_Deployables);
        _customCategorizations.Add(TechType.Seaglide, Category_Deployables);
        _customCategorizations.Add(TechType.SmallStorage, Category_Deployables);

        // water
        _customCategorizations.Add(TechType.FilteredWater, Category_FoodDrinks);
        _customCategorizations.Add(TechType.DisinfectedWater, Category_FoodDrinks);
        _customCategorizations.Add(TechType.WaterFiltrationSuitWater, Category_FoodDrinks);
        _customCategorizations.Add(TechType.Coffee, Category_FoodDrinks);
        _customCategorizations.Add(TechType.BigFilteredWater, Category_FoodDrinks);

        // misc foods & edible plants
        _customCategorizations.Add(TechType.KooshChunk, Category_FoodDrinks);
        _customCategorizations.Add(TechType.BulboTreePiece, Category_FoodDrinks);
        _customCategorizations.Add(TechType.PurpleVegetable, Category_FoodDrinks);
        _customCategorizations.Add(TechType.HangingFruit, Category_FoodDrinks);
        _customCategorizations.Add(TechType.Melon, Category_FoodDrinks);
        _customCategorizations.Add(TechType.NutrientBlock, Category_FoodDrinks);
        _customCategorizations.Add(TechType.Snack1, Category_FoodDrinks);
        _customCategorizations.Add(TechType.Snack2, Category_FoodDrinks);
        _customCategorizations.Add(TechType.Snack3, Category_FoodDrinks);

        // automatic categorizations
            
        foreach (var data in CraftData.techMapping)
        {
            AutomaticallyCategorize(data.Key);
        }

        // mark as complete to reduce redundant calls
        _initializedDictionary = true;
    }

    private static void AutomaticallyCategorize(TechType techType)
    {
        // TODO: Automatically determine tools (maybe just group all equipable items together??)
        var foodDrinkTechType = techType;
        if (foodDrinkTechType == TechType.None) return;
        var techTypeName = foodDrinkTechType.ToString();
        if (techTypeName.StartsWith("cooked",
                StringComparison.OrdinalIgnoreCase) ||
            techTypeName.StartsWith("cured", StringComparison.OrdinalIgnoreCase))
        {
            _customCategorizations.Add(foodDrinkTechType, Category_FoodDrinks);
        }
    }
}
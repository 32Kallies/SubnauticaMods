using System;
using System.Collections.Generic;
using Nautilus.Handlers;

namespace CustomInventoryColors;

internal static class BackgroundTypeAssociations
{
    private static bool _initializedDictionary;
    private static Dictionary<TechType, string> _customCategorizations;

    public const string Category_Creatures = "Creatures";
    public const string Category_Precursor = "Precursor";
    public const string Category_Tools = "Tools";
    public const string Category_Equipment = "Equipment";
    public const string Category_Machines = "Machines";
    public const string Category_Food = "Food";
    public const string Category_Drinks = "Drinks";
    public const string Category_UpgradeModules = "Upgrade Modules";
    public const string Category_Vehicles = "Vehicles";
    public const string Category_Buildable = "Buildable";

    private static readonly BackgroundType CreatureBackgroundType = new(Category_Creatures);
    private static readonly BackgroundType PrecursorBackgroundType = new(Category_Precursor);
    private static readonly BackgroundType ToolsBackgroundType = new(Category_Tools);
    private static readonly BackgroundType EquipmentBackgroundType = new(Category_Equipment);
    private static readonly BackgroundType MachinesBackgroundType = new(Category_Machines);
    private static readonly BackgroundType FoodBackgroundType = new(Category_Food);
    private static readonly BackgroundType DrinksBackgroundType = new(Category_Drinks);
    private static readonly BackgroundType UpgradeModuleBackgroundType = new(Category_UpgradeModules);
    private static readonly BackgroundType VehiclesBackgroundType = new(Category_Vehicles);
    private static readonly BackgroundType BuildableBackgroundType = new(Category_Buildable);

    private static readonly int BackgroundTypeTechDataKey = TechData.PropertyToID("backgroundType");
    private static readonly int LastVanillaBackgroundType = (byte)CraftData.BackgroundType.ExosuitArm;

    private static readonly HashSet<TechGroup> BuildableTechGroups = new()
    {
        TechGroup.BasePieces,
        TechGroup.ExteriorModules,
        TechGroup.InteriorModules,
        TechGroup.InteriorPieces,
        TechGroup.Miscellaneous,
    };

    public static BackgroundType GetBackgroundType(TechType tech)
    {
        if (!_initializedDictionary)
        {
            PopulateDictionary();
        }
        
        if (HasCustomBackgroundSet(tech) || !_customCategorizations.TryGetValue(tech, out var category))
            return new BackgroundType(TechData.GetBackgroundType(tech));

        return category switch
        {
            Category_Creatures => CreatureBackgroundType,
            Category_Precursor => PrecursorBackgroundType,
            Category_Tools => ToolsBackgroundType,
            Category_Equipment => EquipmentBackgroundType,
            Category_Machines => MachinesBackgroundType,
            Category_Food => FoodBackgroundType,
            Category_Drinks => DrinksBackgroundType,
            Category_UpgradeModules => UpgradeModuleBackgroundType,
            Category_Vehicles => VehiclesBackgroundType,
            Category_Buildable => BuildableBackgroundType,
            _ => new BackgroundType(TechData.GetBackgroundType(tech))
        };
    }

    private static bool HasCustomBackgroundSet(TechType techType)
    {
        if (TechData.entries.TryGetValue(techType, out JsonValue techData))
        {
            foreach (int key in techData.Keys)
            {
                if (key != BackgroundTypeTechDataKey) continue;
                JsonValue value = techData[key];
                if (value is { propertyType: JsonValue.Type.Int })
                {
                    return value.GetInt() > LastVanillaBackgroundType;
                }
            }
        }

        return false;
    }

    public static void RefreshAllBackgroundTypes() // SLOW, called right before the game finishes loading
    {
        PopulateDictionary();
    }

    private static void PopulateDictionary()
    {
        _customCategorizations ??= new Dictionary<TechType, string>();

        // Creatures
        foreach (var behaviour in CreatureData.behaviourTypeList)
        {
            if (behaviour.Key is TechType.Cyclops or TechType.RocketBase
                or TechType.Exosuit or TechType.Seamoth) continue; // why are these in the list
            _customCategorizations[behaviour.Key] = Category_Creatures;
        }

        // Basic automatic categorization
        foreach (var grouping in CraftData.groups)
        {
            if (grouping.Value.TryGetValue(TechCategory.Equipment, out var allEquipment))
            {
                allEquipment.ForEach(tt => _customCategorizations[tt] = Category_Equipment);
            }

            if (grouping.Value.TryGetValue(TechCategory.Tools, out var allTools))
            {
                allTools.ForEach(tt => _customCategorizations[tt] = Category_Tools);
            }

            if (grouping.Value.TryGetValue(TechCategory.Machines, out var allDeployables))
            {
                allDeployables.ForEach(tt => _customCategorizations[tt] = Category_Machines);
            }

            if (grouping.Value.TryGetValue(TechCategory.CookedFood, out var cookedFood))
            {
                cookedFood.ForEach(tt => _customCategorizations[tt] = Category_Food);
            }

            if (grouping.Value.TryGetValue(TechCategory.CuredFood, out var curedFood))
            {
                curedFood.ForEach(tt => _customCategorizations[tt] = Category_Food);
            }

            if (grouping.Value.TryGetValue(TechCategory.Water, out var drinks))
            {
                drinks.ForEach(tt => _customCategorizations[tt] = Category_Drinks);
            }

            if (grouping.Value.TryGetValue(TechCategory.MapRoomUpgrades, out var scannerRoomUpgrades))
            {
                scannerRoomUpgrades.ForEach(tt => _customCategorizations[tt] = Category_UpgradeModules);
            }

            if (grouping.Value.TryGetValue(TechCategory.Workbench, out var modificationStationUpgrades))
            {
                modificationStationUpgrades.ForEach(tt =>
                {
                    string category = Category_Equipment;
                    var equipmentType = TechData.GetEquipmentType(tt);
                    if (equipmentType is EquipmentType.Hand)
                    {
                        category = Category_Tools;
                    }

                    if (equipmentType is EquipmentType.CyclopsModule or EquipmentType.ExosuitModule
                        or EquipmentType.SeamothModule or EquipmentType.VehicleModule)
                    {
                        category = Category_UpgradeModules;
                    }

                    _customCategorizations[tt] = category;
                });
            }

            if (BuildableTechGroups.Contains(grouping.Key))
            {
                foreach (var category in grouping.Value)
                {
                    category.Value.ForEach(tt => _customCategorizations[tt] = Category_Buildable);
                }
            }
        }

        // Advanced automatic categorization
        foreach (var data in CraftData.techMapping)
        {
            AutomaticallyCategorize(data.Key);
        }

        // mark as complete to reduce redundant calls
        _initializedDictionary = true;
    }

    private static void AutomaticallyCategorize(TechType techType)
    {
        if (techType == TechType.None) return;

        // food
        var techTypeName = techType.ToString();
        if (techTypeName.StartsWith("cooked", StringComparison.OrdinalIgnoreCase) ||
            techTypeName.StartsWith("cured", StringComparison.OrdinalIgnoreCase))
        {
            _customCategorizations[techType] = Category_Food;
            return;
        }

        // precursor keys
        if (techTypeName.StartsWith("precursorkey_", StringComparison.OrdinalIgnoreCase))
        {
            _customCategorizations[techType] = Category_Precursor;
            return;
        }

        // precursor keys
        if (techTypeName.StartsWith("precursorion", StringComparison.OrdinalIgnoreCase))
        {
            _customCategorizations[techType] = Category_Precursor;
            return;
        }

        // precursor keys
        if (techTypeName.EndsWith("torpedo", StringComparison.OrdinalIgnoreCase))
        {
            _customCategorizations[techType] = Category_UpgradeModules;
            return;
        }

        // Misc equipment
        var type = TechData.GetEquipmentType(techType);

        if (type is EquipmentType.CyclopsModule or EquipmentType.ExosuitModule
            or EquipmentType.SeamothModule or EquipmentType.VehicleModule)
        {
            _customCategorizations[techType] = Category_UpgradeModules;
        }

        if (type is EquipmentType.Tank or EquipmentType.Body or EquipmentType.Foots or EquipmentType.Gloves or
            EquipmentType.Head or EquipmentType.Chip or EquipmentType.DecoySlot)
        {
            _customCategorizations[techType] = Category_Equipment;
        }

        if (GetIsVehicle(techType))
        {
            _customCategorizations[techType] = Category_Vehicles;
        }
    }

    private static bool GetIsVehicle(TechType techType)
    {
        var tree = CraftTree.GetTree(CraftTree.Type.Constructor);
        if (tree == null) Plugin.Logger.LogError("Constructor is null");

        foreach (var node in CraftTree.constructor.nodes)
        {
            if (GetIsVehicle(techType, node))
                return true;
        }

        return false;
    }

    private static bool GetIsVehicle(TechType techType, CraftNode root)
    {
        foreach (var node in root)
        {
            if (node.techType0 == techType)
                return true;
            if (GetIsVehicle(techType, node))
                return true;
        }

        return false;
    }
}
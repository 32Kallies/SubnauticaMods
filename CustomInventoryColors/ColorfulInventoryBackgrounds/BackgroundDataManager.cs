namespace ColorfulInventoryBackgrounds;

internal static class BackgroundDataManager
{
    public static BackgroundData[] BackgroundsDatas = {
        new(new BackgroundType(CraftData.BackgroundType.Normal), "Normal"),
        new(new BackgroundType(CraftData.BackgroundType.Blueprint), "Blueprint"),
        new(new BackgroundType(CraftData.BackgroundType.PlantWater), "PlantWater"),
        new(new BackgroundType(CraftData.BackgroundType.PlantWaterSeed), "PlantWater"),
        new(new BackgroundType(CraftData.BackgroundType.PlantAir), "PlantAir"),
        new(new BackgroundType(CraftData.BackgroundType.PlantAirSeed), "PlantAir"),
        new(new BackgroundType(CraftData.BackgroundType.ExosuitArm), "ExosuitArm"),
        new(new BackgroundType(BackgroundTypeManager.Category_Creatures), "Normal"),
        new(new BackgroundType(BackgroundTypeManager.Category_Precursor), "Normal"),
        new(new BackgroundType(BackgroundTypeManager.Category_Tools), "Normal"),
        new(new BackgroundType(BackgroundTypeManager.Category_Deployables), "Normal"),
        new(new BackgroundType(BackgroundTypeManager.Category_FoodDrinks), "Normal"),
    };

    public static BackgroundData GetDefaultBackgroundData()
    {
        return BackgroundsDatas[0];
    }

    public static BackgroundData GetBackgroundData(BackgroundType backgroundType)
    {
        foreach (var background in BackgroundsDatas)
        {
            if (background.BackgroundType.Equals(backgroundType))
            {
                return background;
            }
        }
        return null;
    }

    public static void RefreshAll()
    {
        foreach (var data in BackgroundsDatas)
        {
            data.RefreshDefaultSprite();
        }
    }
}
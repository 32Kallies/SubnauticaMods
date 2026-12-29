using System.Collections;
using KallieʼsPropPack.MonoBehaviours.Corpses;
using Nautilus.Assets;
using Nautilus.Utility;
using UnityEngine;

namespace KallieʼsPropPack.Prefabs;

public static class LatchedFloater
{
    public static PrefabInfo Info { get; } =
        new("LatchedFloater", "KallieʼsPropPack/LatchedFloater", TechType.None);

    public static void Register()
    {
        var prefab = new CustomPrefab(Info);
        prefab.SetGameObject(GetPrefabAsync);
        prefab.Register();
    }

    private static IEnumerator GetPrefabAsync(IOut<GameObject> result)
    {
        var task = CraftData.GetPrefabForTechTypeAsync(TechType.Floater);
        yield return task;
        var floaterPrefab = task.GetResult();
        if (floaterPrefab == null) Plugin.Logger.LogError("Floater prefab not found");
        var floaterModel = floaterPrefab.transform.Find("Floater_Small");
        if (floaterModel == null) Plugin.Logger.LogError("Floater model not found");

        var prefab = new GameObject("LatchedFloater");
        prefab.SetActive(false);
        var model = Object.Instantiate(floaterModel, prefab.transform);
        model.transform.localPosition = new Vector3(0, 0.25f, 0);
        model.transform.localRotation = Quaternion.identity;
        // do this later to add the SkyApplier appropriately
        PrefabUtils.AddBasicComponents(prefab, Info.ClassID, Info.TechType, LargeWorldEntity.CellLevel.Near);
        var animation = prefab.AddComponent<SetAnimationOnEnable>();
        animation.animator = model.GetComponent<Animator>();
        animation.animationParameter = "stuckTo";
        animation.animationValue = true;
        
        result.Set(prefab);
    }
}
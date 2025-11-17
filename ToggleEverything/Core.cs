using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine.SceneManagement;

namespace ToggleEverything;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public class Core : BasePlugin
{
    public const string PluginGuid = "com.Intacote.ToggleEverythingForBepInEx";
    public const string PluginName = "ToggleEverythingForBepInEx";
    public const string PluginVersion = "1.0.0";
    private const string _mainMenuSceneName = "MainMenu";
    private bool _isInitialized = false;

    public override void Load()
    {
        var harmony = new Harmony(PluginGuid);
        harmony.PatchAll();
        SceneManager.sceneLoaded +=
            (UnityEngine.Events.UnityAction<Scene, LoadSceneMode>)OnSceneLoaded;
        Log.LogInfo("ToggleEverythingForBepInEx initialized!");
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (_isInitialized)
            return;
        if (scene.name == _mainMenuSceneName)
        {
            _isInitialized = true;
            foreach (var weapon in DataManager.Instance.unsortedWeapons)
                weapon.canAlwaysToggle = true;
            foreach (var tome in DataManager.Instance.unsortedTomes)
                tome.canAlwaysToggle = true;
            foreach (var item in DataManager.Instance.unsortedItems)
                item.canAlwaysToggle = true;
            Log.LogInfo("All weapons, tomes, and items can now be toggled at any time.");
        }
    }
}
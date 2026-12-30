using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;

namespace ToggleEverything;

[HarmonyPatch(typeof(UnlocksUi))]
internal static class UnlocksButtons
{
    private const string ContainerName = "ToggleEverythingButtons";
    private static readonly string[] StrippedComponents = { "LocalizeStringEvent", "ResizeOnLocalization", "TextSizer" };
    private static int _currentTab;

    [HarmonyPostfix]
    [HarmonyPatch(nameof(UnlocksUi.OnTabSelected))]
    private static void OnTabSelected(UnlocksUi __instance, int __0)
    {
        _currentTab = __0;
        UpdateVisibility(__instance);
    }

    private static void UpdateVisibility(UnlocksUi ui)
    {
        var container = ui.transform.Find("WindowLayers/Tabs/" + ContainerName);
        if (container != null)
            container.gameObject.SetActive(_currentTab is 1 or 2 or 3);
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(UnlocksUi.OnEnable))]
    private static void OnEnable(UnlocksUi __instance)
    {
        var tabs = __instance.transform.Find("WindowLayers/Tabs");
        if (tabs == null || tabs.Find(ContainerName) != null)
            return;
        var template = __instance.transform.Find("Footer/Footer/BuyContainer/ButtonNew2");
        if (template == null)
        {
            Core.Logger.LogWarning("Could not find a button template in the Unlocks window.");
            return;
        }

        var container = new GameObject(ContainerName);
        container.SetActive(false);
        var rect = container.AddComponent<RectTransform>();
        rect.SetParent(tabs, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1f, 0.5f);
        rect.anchoredPosition = new Vector2(-15f, 0f);
        rect.sizeDelta = new Vector2(600f, 80f);
        rect.localScale = new Vector3(0.75f, 0.75f, 1f);
        var layout = container.AddComponent<HorizontalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleRight;
        layout.spacing = 15f;
        layout.childControlWidth = layout.childControlHeight = false;
        layout.childForceExpandWidth = layout.childForceExpandHeight = false;

        CreateButton(template.gameObject, rect, "Select All", () => SetAll(__instance, true));
        CreateButton(template.gameObject, rect, "Clear All", () => SetAll(__instance, false));
        container.SetActive(true);
        foreach (var button in container.GetComponentsInChildren<MyButton>(true))
            button.SetInteractable(true);
        UpdateVisibility(__instance);
    }

    private static void CreateButton(GameObject template, Transform parent, string label, Action onClick)
    {
        var go = UnityEngine.Object.Instantiate(template, parent, false);
        go.name = "B_" + label.Replace(" ", "");
        foreach (var component in go.GetComponentsInChildren<Component>(true))
            if (StrippedComponents.Contains(component.GetIl2CppType().Name))
                UnityEngine.Object.DestroyImmediate(component);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(260f, 68f);
        var text = go.GetComponentInChildren<TextMeshProUGUI>(true);
        text.rectTransform.sizeDelta = new Vector2(220f, 42f);
        text.text = label;

        var button = go.GetComponent<Button>();
        for (var i = 0; i < button.onClick.GetPersistentEventCount(); i++)
            button.onClick.SetPersistentListenerState(i, UnityEventCallState.Off);
        button.onClick.AddListener((UnityAction)onClick);
        button.interactable = true;
        var overlay = go.transform.Find("DisabledOverlay");
        if (overlay != null)
            overlay.gameObject.SetActive(false);
    }

    private static void SetAll(UnlocksUi ui, bool activated)
    {
        foreach (var container in ui.unlockContainers)
        {
            if (container == null || !container.gameObject.activeInHierarchy)
                continue;
            var unlockable = container.unlockable;
            if (unlockable != null && MyAchievements.CanToggleActivation(unlockable)
                && MyAchievements.IsActivated(unlockable) != activated)
                container.ToggleActivation();
        }
    }
}

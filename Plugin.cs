using BaldiPlusLevelMaker.CustomButtons;
using BepInEx;
using HarmonyLib;
using ModdedModesAPI.ModesAPI;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.Registers;
using MTM101BaldAPI.SaveSystem;
using MTM101BaldAPI.UI;
using System.Collections;
using TMPro;
using UnityEngine;

namespace BaldiPlusLevelMaker
{
    [BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
    [BepInDependency("mtm101.rulerp.bbplus.baldidevapi", MTM101BaldiDevAPI.VersionNumber)]
    [BepInProcess("BALDI.exe")]
    public class Plugin : BaseUnityPlugin
    {
        public static Plugin instance { get; private set; }
        public static AssetManager assetMan = new AssetManager();

        private void Awake()
        {
            Harmony harmony = new(PluginInfo.PLUGIN_GUID);
            harmony.PatchAllConditionals();
            instance = this;

            LoadingEvents.RegisterOnAssetsLoaded(Info, PreLoad(), LoadingEventOrder.Pre);
            ModdedSaveGame.AddSaveHandler(Info);
        }

        private IEnumerator PreLoad()
        {
            yield return 1;
            yield return "Loading Assets";

            CustomModesHandler.OnMainMenuInitialize += () =>
            {
                ModeObject mode = ModeObject.CreateBlankScreenInstance("LevelMakerMode", false, [new(0, 0)]);

                var testButton = UIHelpers.CreateText<TextMeshProUGUI>(BaldiFonts.ComicSans24, "Notebooks:4", mode.ScreenTransform, Vector3.zero).gameObject.ConvertToButton<StandardMenuButton>();
                testButton.text.rectTransform.anchoredPosition = new(-140f, 130f);
                testButton.text.color = Color.black;
                testButton.text.raycastTarget = true;
                testButton.underlineOnHigh = true;
                var label = testButton.gameObject.AddComponent<TextLabel>();
                label.text = (TextMeshProUGUI)testButton.text;
                testButton.OnPress.AddListener(label.OnPress);

                var playButton = UIHelpers.CreateText<TextMeshProUGUI>(BaldiFonts.ComicSans24, "PLAY!", mode.ScreenTransform, Vector3.zero).gameObject.ConvertToButton<StandardMenuButton>();
                playButton.text.rectTransform.anchoredPosition = new(275f, -170f);
                playButton.text.color = Color.black;
                playButton.text.raycastTarget = true;
                playButton.underlineOnHigh = true;

                ModeObject main = ModeObject.CreateModeObjectOverExistingScreen(SelectionScreen.MainScreen);
                var mainBut = main.StandardButtonBuilder.CreateTransitionButton(mode);
                mainBut.AddTextVisual("Level Maker", out TextMeshProUGUI text);
                main.StandardButtonBuilder.AddDescriptionText(mainBut, "Create custom random-generated floors, with multiple possibilities!");
            };
        }
    }

    public static class PluginInfo
    {
        public const string PLUGIN_GUID = "wazkitta.plusmod.baldilevelmaker";
        public const string PLUGIN_NAME = "Baldi Level Maker";
        public const string PLUGIN_VERSION = "1.0";
    }
}

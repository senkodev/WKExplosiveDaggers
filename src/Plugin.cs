using BepInEx;
using HarmonyLib;
using TrinketAndBindingFramework;

namespace ExplosiveDaggers
{
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency("com.cicismods.trinketandbindingframework")]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "senkodev.whiteknuckle.explosivedaggers";
        public const string Name = "ExplosiveDaggers";
        public const string Version = "1.0.0";

        public const string ModeId = "senkodev_explosive_daggers";
        public static bool Enabled;

        private void Awake()
        {
            CustomModeRegistry.Register(ModeId, "Explosive Daggers", "Shoot explosive rebar upon opening your hands",
            CustomModeRegistry.Difficulty.Hard, on => Enabled = on);
            CustomModeRegistry.InjectIntoGamemode("*", ModeId);

            new Harmony(Guid).PatchAll();
            Logger.LogInfo($"{Name} {Version} loaded");
        }
    }
}

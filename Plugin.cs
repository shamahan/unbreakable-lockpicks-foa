using System;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;

namespace UnbreakableLockpicks
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "unbreakablelockpicks";
        public const string PluginName = "Unbreakable Lockpicks";
        public const string PluginVersion = "1.0.0";

        private const string TargetType =
            "Awaken.TG.Main.Locations.Actions.Lockpicking.LockpickingInteraction";
        private const string TargetMethod = "UpdateLockCurrentMaxAngle";

        private void Awake()
        {
            ConfigEntry<bool> enabled = Config.Bind(
                "General", "Enabled", true,
                "Locks turn at any pick position and lockpicks never break. Set to false for vanilla lockpicking.");
            LockPatch.Enabled = enabled.Value;
            enabled.SettingChanged += (_, __) => LockPatch.Enabled = enabled.Value;

            Type type = Type.GetType(TargetType + ", TG.Main") ?? AccessTools.TypeByName(TargetType);
            var target = type == null ? null : AccessTools.Method(type, TargetMethod);
            if (target == null)
            {
                Logger.LogError($"{TargetType}.{TargetMethod} not found - the game was updated, the mod is not applied.");
                return;
            }

            new Harmony(PluginGuid).Patch(
                target,
                prefix: new HarmonyMethod(typeof(LockPatch), nameof(LockPatch.Prefix)));
            Logger.LogInfo($"{PluginName} {PluginVersion} loaded: pick angle check disabled.");
        }
    }
}

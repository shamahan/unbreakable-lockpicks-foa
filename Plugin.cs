using System;
using System.Reflection;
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
        public const string PluginVersion = "1.1.0";

        private const string TargetType =
            "Awaken.TG.Main.Locations.Actions.Lockpicking.LockpickingInteraction";

        private void Awake()
        {
            ConfigEntry<bool> enabled = Config.Bind(
                "General", "Enabled", true,
                "Lockpicks never break. Set to false for vanilla lockpicking.");
            ConfigEntry<bool> ignorePickAngle = Config.Bind(
                "General", "IgnorePickAngle", true,
                "Locks open at any pick position. Set to false to look for the right angle yourself; the lockpick still never breaks.");

            void ApplySettings()
            {
                PickPatch.Enabled = enabled.Value;
                LockPatch.Enabled = enabled.Value && ignorePickAngle.Value;
            }

            ApplySettings();
            enabled.SettingChanged += (_, __) => ApplySettings();
            ignorePickAngle.SettingChanged += (_, __) => ApplySettings();

            Type type = Type.GetType(TargetType + ", TG.Main") ?? AccessTools.TypeByName(TargetType);
            var harmony = new Harmony(PluginGuid);
            bool pickPatched = TryPatch(harmony, type, "ConsumePickHP",
                postfix: new HarmonyMethod(typeof(PickPatch), nameof(PickPatch.Postfix)));
            bool lockPatched = TryPatch(harmony, type, "UpdateLockCurrentMaxAngle",
                prefix: new HarmonyMethod(typeof(LockPatch), nameof(LockPatch.Prefix)));

            if (pickPatched && lockPatched)
                Logger.LogInfo($"{PluginName} {PluginVersion} loaded.");
        }

        // The patches do not depend on each other: if a game update breaks one,
        // the other still works.
        private bool TryPatch(Harmony harmony, Type type, string methodName,
            HarmonyMethod prefix = null, HarmonyMethod postfix = null)
        {
            MethodInfo target = type == null ? null : AccessTools.Method(type, methodName);
            if (target == null)
            {
                Logger.LogError($"{TargetType}.{methodName} not found - the game was updated, this part of the mod is not applied.");
                return false;
            }

            try
            {
                harmony.Patch(target, prefix, postfix);
                return true;
            }
            catch (Exception e)
            {
                Logger.LogError($"{TargetType}.{methodName} could not be patched - the game was updated, this part of the mod is not applied.\n{e}");
                return false;
            }
        }
    }
}

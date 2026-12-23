using System;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using CleanFaceShields.Patches;
using SPTushonka.Reflection.Patching;

namespace CleanFaceShields;

[BepInPlugin("com.penguingreentea.CleanFaceShields", "CleanFaceShields", PluginVersion)]
public class Plugin : BasePlugin
{
    // BepInEx 6 parses this as SemVer: keep it to three parts.
    public const string PluginVersion = "2.0.0";

    public static ManualLogSource LogSource;

    public override void Load()
    {
        LogSource = Log;

        TryEnable(() => new VisorEffectSetMaskPatch());
        TryEnable(() => new VisorEffectControllerSetMaskPatch());
    }

    // ModulePatch.Enable throws when its target is missing (e.g. renamed by a game update);
    // keep one broken patch from stopping the other.
    private static void TryEnable(Func<ModulePatch> create)
    {
        try
        {
            create().Enable();
        }
        catch (Exception ex)
        {
            LogSource.LogError($"Failed to enable patch: {ex}");
        }
    }
}

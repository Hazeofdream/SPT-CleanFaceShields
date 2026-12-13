using System.Reflection;
using SPT.Reflection.Patching;
using UnityEngine;

namespace CleanFaceShields.Patches;

internal class FaceShieldPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(VisorEffect).GetMethod(
            nameof(VisorEffect.SetDefault),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly);
    }

    [PatchPrefix]
    static bool Prefix(VisorEffect __instance)
    {
        Material material = __instance.GetMaterial();
        material.SetTexture("_GlassDamageTex", __instance.GetOrCreateGlassRenderTexture());
        return false;
    }
}

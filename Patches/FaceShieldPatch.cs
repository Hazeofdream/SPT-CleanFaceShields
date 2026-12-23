using System.Reflection;
using EFT.CameraControl;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;
using LegacyEMask = VisorEffect.EMask;
using RenderStackEMask = RenderStackStructure.ImageEffects.VisorEffectStructure.EMask;
using RenderStackVisorEffect = RenderStackStructure.ImageEffects.VisorEffectStructure.VisorEffect;

namespace CleanFaceShields.Patches;

// SPT 5.0 moved the face shield overlay out of the VisorEffect MonoBehaviour (which nothing uses any more)
// into RenderStack's VisorEffect, reached through VisorEffectController. As before, SetMask first applies
// the profile's default mask, scratches, blur mask and distortion mask (SetDefault, which IL2CPP inlined into
// SetMask, so it can't be patched on its own), then swaps in the shield's own shape mask if it has one.
// Clearing those textures afterwards leaves the same state the pre-5.0 SetDefault prefix produced: the shield
// shape mask and the glass damage (bullet crack) texture stay, the smudge/blur/distortion go.
internal static class VisorCleaner
{
    private static bool _loggedFirstClean;

    internal static void Clean(RenderStackVisorEffect visorEffect, RenderStackEMask mask)
    {
        if (visorEffect == null)
        {
            return;
        }

        Material material = visorEffect._material;
        if (material == null)
        {
            return;
        }

        material.SetTexture(RenderStackVisorEffect.ScratchesId, (Texture)null);
        material.SetTexture(RenderStackVisorEffect.BlurMaskId, (Texture)null);
        material.SetTexture(RenderStackVisorEffect.DistorMaskId, (Texture)null);

        // Shields with a Narrow/Wide shape keep it; otherwise SetMask left the default smudged mask in place.
        var shapeMasks = visorEffect._visorMaskDictionary;
        if (shapeMasks == null || !shapeMasks.ContainsKey(mask))
        {
            material.SetTexture(RenderStackVisorEffect.MaskId, (Texture)null);
        }

        if (!_loggedFirstClean)
        {
            _loggedFirstClean = true;
            Plugin.LogSource.LogInfo($"Cleaned face shield visor textures (mask: {mask})");
        }
    }
}

internal class VisorEffectSetMaskPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(RenderStackVisorEffect), nameof(RenderStackVisorEffect.SetMask));
    }

    [PatchPostfix]
    static void Postfix(RenderStackVisorEffect __instance, RenderStackEMask mask)
    {
        VisorCleaner.Clean(__instance, mask);
    }
}

// The game calls this through IVisorEffect, so it can't be inlined: it still runs if IL2CPP inlined
// RenderStack's VisorEffect.SetMask into it and the patch above is skipped.
internal class VisorEffectControllerSetMaskPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(VisorEffectController), nameof(VisorEffectController.SetMask));
    }

    [PatchPostfix]
    static void Postfix(VisorEffectController __instance, LegacyEMask faceShieldMask)
    {
        VisorCleaner.Clean(__instance._visorEffect, (RenderStackEMask)(int)faceShieldMask);
    }
}

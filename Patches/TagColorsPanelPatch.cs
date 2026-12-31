using EFT.UI;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.Reflection.Patching;
using System.Reflection;
using UnityEngine;

namespace MoreTagColours.Patches
{
    internal class TagColorsPanelPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(TagColorsPanel), nameof(TagColorsPanel.Show));
        }

        [PatchPrefix]
        public static void Prefix(ref Il2CppStructArray<Color> colors)
        {
            TagColorPalette.Apply();
            colors = GetColorPatch.Color0;
        }
    }
}

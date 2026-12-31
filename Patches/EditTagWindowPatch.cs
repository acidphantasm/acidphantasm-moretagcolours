using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MoreTagColours.Config;
using SPTushonka.Reflection.Patching;
using System;
using System.Reflection;
using UnityEngine;

namespace MoreTagColours.Patches
{
    internal static class TagColorPalette
    {
        public static void Apply()
        {
            Color[] colors = GetColorPatch.Color0;
            Il2CppStructArray<Color> current = TagComponent.TagColors;
            if (current == null || current.Length != colors.Length)
            {
                TagComponent.TagColors = colors;
                return;
            }

            colors.AsSpan().CopyTo(current.AsSpan());
            GC.KeepAlive(current);
        }

        public static bool Contains(int colorIndex)
        {
            return colorIndex >= 0 && colorIndex < GetColorPatch.Color0.Length;
        }
    }

    internal class GetColorPatch : ModulePatch
    {
        public static readonly Color[] Color0 =
        [
            MoreTagColoursConfig.Colour01.Value,
            MoreTagColoursConfig.Colour02.Value,
            MoreTagColoursConfig.Colour03.Value,
            MoreTagColoursConfig.Colour04.Value,
            MoreTagColoursConfig.Colour05.Value,
            MoreTagColoursConfig.Colour06.Value,
            MoreTagColoursConfig.Colour07.Value,
            MoreTagColoursConfig.Colour08.Value,
            MoreTagColoursConfig.Colour09.Value,

            MoreTagColoursConfig.Colour10.Value,
            MoreTagColoursConfig.Colour11.Value,
            MoreTagColoursConfig.Colour12.Value,
            MoreTagColoursConfig.Colour13.Value,
            MoreTagColoursConfig.Colour14.Value,
            MoreTagColoursConfig.Colour15.Value,
            MoreTagColoursConfig.Colour16.Value,
            MoreTagColoursConfig.Colour17.Value,
            MoreTagColoursConfig.Colour18.Value,

            new(0.1f, 0.1f, 0.1f),
            new(0.2f, 0.2f, 0.2f),
            new(0.3f, 0.3f, 0.3f),
            new(0.4f, 0.4f, 0.4f),
            new(0.5f, 0.5f, 0.5f),
            new(0.6f, 0.6f, 0.6f),
            new(0.7f, 0.7f, 0.7f),
            new(0.8f, 0.8f, 0.8f),
            new(0.9f, 0.9f, 0.9f)
        ];

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(EditTagWindow), nameof(EditTagWindow.GetColor), [typeof(int)]);
        }

        [PatchPrefix]
        public static bool Prefix(ref Color __result, int colorIndex)
        {
            if (!TagColorPalette.Contains(colorIndex))
            {
                colorIndex = 0;
            }
            __result = Color0[colorIndex];
            return false;
        }
    }

    internal class ResizeWindowPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(EditTagWindow), nameof(EditTagWindow.Show), [typeof(TagComponent)]);
        }

        [PatchPostfix]
        public static void Postfix(EditTagWindow __instance)
        {
            TagColorPalette.Apply();
            __instance.GetComponent<RectTransform>().sizeDelta = new Vector2(450, 260);
        }
    }

    internal class SetTagPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(TagComponent), nameof(TagComponent.Set), [typeof(string), typeof(int), typeof(bool)]);
        }

        [PatchPrefix]
        public static bool Prefix(TagComponent __instance, string name, int color, bool simulate, ref OperationResult<SetTagResult> __result)
        {
            TagColorPalette.Apply();
            if (!TagColorPalette.Contains(color))
            {
                return true;
            }

            string oldName = __instance.Name;
            int oldColor = __instance.Color;
            if (!simulate)
            {
                __instance.Name = name;
                __instance.Color = color;
            }

            __result = new SetTagResult(__instance, name, color, oldName, oldColor);
            return false;
        }
    }

    internal class SaveTagPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(ItemUiContext.__c__DisplayClass34_0), nameof(ItemUiContext.__c__DisplayClass34_0.Method_Internal_Void_String_Int32_PDM_0));
        }

        [PatchPrefix]
        public static bool Prefix(ItemUiContext.__c__DisplayClass34_0 __instance, string tagName, int tagColor)
        {
            TagColorPalette.Apply();
            if (!TagColorPalette.Contains(tagColor))
            {
                return true;
            }

            TagComponent tag = __instance.tagComponent;
            ItemUiContext context = __instance.__4__this;
            if (tag == null || context == null || context._itemController == null)
            {
                return true;
            }

            context._itemController.TryRunNetworkTransaction(tag.Set(tagName, tagColor, true), null);
            return false;
        }
    }
}

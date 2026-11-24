/*using System;
using HarmonyLib;

namespace MoreChemicalExpansions
{
    [HarmonyPatch(typeof(ChemicalHelper), nameof(ChemicalHelper.HandleTemperatureReaction))]
    internal static class TemperatureReactionPatch
    {
        [ThreadStatic] internal static bool ReadingReactionTags;

        [HarmonyAfter("mod.chemext")]
        private static bool Prefix(GameItem container, out bool __state)
        {
            __state = MoreChemicalExpansions.Active;
            if (!__state) return true;
            Run(container, false);
            return false;
        }

        private static void Postfix(GameItem container, bool __state)
        {
            // ChemExt's suppressing prefix skips ours. It has already run the vanilla reactions.
            if (!__state && MoreChemicalExpansions.Active && ChemRegistry.HasCustomReactions && ModHelper.IsModRunning("chemext"))
                Run(container, true);
        }

        private static void Run(GameItem container, bool customOnly)
        {
            if (container == null || WaterHelper.IsEmpty(container)) return;
            int sum;
            bool previous = ReadingReactionTags;
            ReadingReactionTags = true;
            try
            {
                sum = ChemRegistry.Dispatch(container, customOnly);
            }
            finally
            {
                ReadingReactionTags = previous;
            }
            if (sum > 0)
            {
                ItemFeature feature = WaterFeatureHelper.GetWaterFeature(container);
                WaterFeatureHelper.OnLiquidChanged(container, feature.IsExposed());
            }
        }
    }

    [HarmonyPatch(typeof(GameItem), nameof(GameItem.GetTagReadonly), new[] { typeof(string) })]
    internal static class ReadonlyTagPatch
    {
        private static bool Prefix(GameItem __instance, string tagName, ref TagState __result)
        {
            if (!TemperatureReactionPatch.ReadingReactionTags) return true;
            __result = __instance.modifiedState.GetTag(tagName);
            return false;
        }
    }
}*/

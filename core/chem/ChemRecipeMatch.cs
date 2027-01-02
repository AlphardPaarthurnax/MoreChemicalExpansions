// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using System;
using System.Reflection;
using HarmonyLib;

namespace MoreChemicalExpansions.core.chem
{
    [HarmonyPatch]
    public static class ChemRecipeMatch
    {
        /** 原版刷新状态检查 */
        private static readonly Func<GameItem, bool> Current = AccessTools.MethodDelegate<Func<GameItem, bool>>(AccessTools.Method(typeof(ChemicalHelper), "IsLiquidRefreshCurrent"));
        /** 原版刷新记录 */
        private static readonly Action<GameItem> Remember = AccessTools.MethodDelegate<Action<GameItem>>(AccessTools.Method(typeof(ChemicalHelper), "RememberLiquidRefresh"));

        /** 配方匹配 */
        private static bool Match(GameItem c, BaseRecipe recipe)
        {
            foreach (string key in recipe.keys)
            {
                if (c.ReadTagInt(key) <= 0)
                    return false;
            }
            return true;
        }

        /** 接管容器反应 */
        [HarmonyPrefix]
        [HarmonyBefore("mod.chemext")]
        [HarmonyPatch(typeof(ChemicalHelper), nameof(ChemicalHelper.HandleTemperatureReaction))]
        private static bool Dispatch(GameItem __0, ref GameItem ___quietReactionContainer)
        {
            if (ChemRecipe.recipes.Count == 0)
                return true;

            if (__0 == null || WaterHelper.IsEmpty(__0))
                return false;

            int result = 0;

            // 顺序匹配并执行
            for (int i = 0; i < ChemRecipe.recipes.Count; i++)
            {
                BaseRecipe recipe = ChemRecipe.recipes[i];
                if (Match(__0, recipe)) result += recipe.process(__0);
            }

            // 原版刷新
            if (result <= 0) return false;

            if (Current(__0))
            {
                ___quietReactionContainer = __0;
            }
            else
            {
                ItemFeature feature = WaterFeatureHelper.GetWaterFeature(__0);
                WaterFeatureHelper.OnLiquidChanged(__0, feature.IsExposed());
                Remember(__0);
            }
            return false;
        }

        // ---- 原版剪枝 ----
        private static readonly MethodInfo Reaction = AccessTools.Method(typeof(ChemicalHelper), nameof(ChemicalHelper.HandleTemperatureReaction));
        private static readonly MethodInfo Router = AccessTools.Method(typeof(ChemRecipeMatch), nameof(Dispatch));
        private static readonly MethodInfo Filter = AccessTools.Method(typeof(ChemRecipeMatch), nameof(CheckPatch));

        [HarmonyPostfix]
        [HarmonyPatch(typeof(ChemicalHelper), "IsReactionChainMethod")]
        private static void CheckPatch(MethodBase __0, MethodBase __originalMethod, ref bool __result)
        {
            if (!__result) 
                return;

            bool reaction = __0 == Reaction;
            if (!reaction && __0 != __originalMethod)
                return;

            Patches p = Harmony.GetPatchInfo(__0);
            if (p == null || p.Prefixes.Count + p.Postfixes.Count + p.Transpilers.Count + p.Finalizers.Count + p.InnerPrefixes.Count + p.InnerPostfixes.Count != 1) 
                return;
            if (reaction ? p.Prefixes.Count != 1 : p.Postfixes.Count != 1)
                return;

            Patch patch = reaction ? p.Prefixes[0] : p.Postfixes[0];
            if (patch.owner == "mod." + Utils.ModId && patch.PatchMethod == (reaction ? Router : Filter))
                __result = false;
        }
    }
}
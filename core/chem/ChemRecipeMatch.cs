// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using System.Collections;
using HarmonyLib;

namespace MoreChemicalExpansions.core.chem
{
    [HarmonyPatch(typeof(ChemicalHelper), nameof(ChemicalHelper.HandleTemperatureReaction))]
    public static class ChemRecipeMatch
    {
        private static BitArray containerMask;
        
        [HarmonyBefore("mod.chemext")]
        private static bool Prefix(GameItem container)
        {
            if (container == null || !container.IsTag("LIQUID_CONTAINER_TAG")) return false;

            if (containerMask == null) containerMask = new BitArray(ChemLiquid.LiquidCount);
            containerMask.SetAll(false);
            
            if (!ChemLiquid.GetContainerBit(container, containerMask)) return false;
            
            bool update = false;
            foreach (BaseRecipe recipe in ChemRecipe.recipes)
            {
                if(!RequiredCheck(containerMask, recipe.RequiredLiquidMask, recipe.changeBits)) continue;
                recipe.process(container);
                Refresh(container, containerMask, recipe.changeBits);
                update =  true;
            }
            if (update)
            {
                ItemFeature feature = WaterFeatureHelper.GetWaterFeature(container);
                WaterFeatureHelper.OnLiquidChanged(container, feature.IsExposed());
                update = false;
            }
            return false;
        }
        /** 匹配 */
        private static bool RequiredCheck(BitArray container, BitArray required, int[] changeBits)
        {
            foreach (int bit in changeBits)
            {
                if (required[bit] && !container[bit]) return false;
            }
            return true;
        }
        private static void Refresh(GameItem container, BitArray required, int[] changeBits)
        {
            foreach (int bit in changeBits)
            {
                string part = ChemLiquid.GetLiquidById(bit).currentPart;
                required[bit] = !string.IsNullOrEmpty(part) && container.modifiedState.dict.TryGetValue(part, out TagState tag) && tag.GetInt() > 0;
            }
        }
    }
}

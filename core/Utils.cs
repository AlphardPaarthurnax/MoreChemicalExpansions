// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using System;
using System.Collections.Generic;
using MoreChemicalExpansions.core.chem;
using MoreChemicalExpansions.core.items;
using MoreChemicalExpansions.core.machine;
using UnityEngine;

namespace MoreChemicalExpansions.core
{
    public static class Utils
    {
        public const string ModId = "more_chemical_expansions";
        public const string ModName = "更多化学扩展 | More Chemical Expansions";
        
        public static string Text(string key, params object[] args)
        {
            return ModHelper.GetLocalized(ModId, key, args);
        }
        public static void FitSpriteToGrid(LoadedMod mod, string spriteId, int gridWidth, int gridHeight)
        {
            const float gridCellPixels = 16f;
            const float canvasPixelsPerUnit = 100f;

            Sprite source = mod.Sprites[spriteId];
            Rect rect = source.rect;
            float widthScale = rect.width / (gridWidth * gridCellPixels);
            float heightScale = rect.height / (gridHeight * gridCellPixels);
            float pixelsPerUnit = canvasPixelsPerUnit * Mathf.Max(widthScale, heightScale);
            mod.Sprites[spriteId] = Sprite.Create(source.texture, rect, new Vector2(0.5f, 0.5f),
                pixelsPerUnit, 0, SpriteMeshType.FullRect);
            UnityEngine.Object.Destroy(source);
        }
        public static int WeightRandom(float probability, int amount)
        {
            int result = 0;
            for (int i = 0; i < amount; i++)
            {
                if (UnityEngine.Random.value < probability) result++;
            }
            return result;
        }
        public static int SimRandom(float probability, int amount)
        {
            float randomFactor =  UnityEngine.Random.value * 2f - 1f;
            float probabilityFactor = randomFactor * 0.1f * probability + probability;
            return (int)Math.Floor(amount * probabilityFactor);
        }
        public static MachineRecipe.MaterialKind GetMaterialKind(int uid)
        {
            if (uid > 0 && uid < ChemLiquid.Offset) return MachineRecipe.MaterialKind.Gas;
            if (uid >= ChemLiquid.Offset && uid < ItemRegistry.Offset) return MachineRecipe.MaterialKind.Liquid;
            if (uid >= ItemRegistry.Offset) return MachineRecipe.MaterialKind.Item;
            return MachineRecipe.MaterialKind.ERROR;
        }

        public static int[] RandomNSection(int n, int amount)
        {
            if (n == 1) return new[] { amount };
            
            List<int> cuts = new List<int>(n - 1);
            while (cuts.Count < n - 1)
            {
                int cut = RNG.GetRandomInt(1, amount - 1);
                if (!cuts.Contains(cut)) cuts.Add(cut);
            }
            cuts.Sort();

            int[] result = new int[n];
            int prev = 0;
            int i = 0;

            foreach (int cut in cuts)
            {
                result[i++] = cut - prev;
                prev = cut;
            }

            result[n - 1] = amount - prev;

            return result;
        }
        public static bool IsBattery(GameItem item) => item.IsTag("power_source_item");
        public static bool IsModule(GameItem item) => item.IsTag("MODULE_TAG") || item.IsTag("MODULE_TYPE_UNIVERSAL");
        public static bool IsLiquidContainer(GameItem item) => item.IsTag("LIQUID_CONTAINER_TAG");
        public static bool CanUseMaterialSlot(GameItem item) => GeneralHelper.IsItemOwned(item) && !IsBattery(item) && !IsModule(item);
        /** 干湿判定 */
        public static bool IsWet(GameItem container)
        {
            int volume = 0;

            for (int index = 0; index < ChemLiquid.LiquidCount; index++)
            {
                if (!ChemLiquid.IsWetLiquid(index)) continue;

                string part = ChemLiquid.GetLiquidById(index).currentPart;

                if (container.modifiedState.dict.TryGetValue(part, out TagState tag))
                    volume += tag.GetInt();

                if (volume > 100) return true;
            }

            return false;
        }
    }
}

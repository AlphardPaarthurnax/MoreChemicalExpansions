// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using System;
using System.Collections;
using System.Collections.Generic;

namespace MoreChemicalExpansions.core.chem
{
    public static class ChemLiquid
    {
        /** 液体流体掩码 */
        private static BitArray wetMask;
        /** 暂存液体流体ID */
        private static readonly HashSet<string> wetLiquidIds = new HashSet<string>(StringComparer.Ordinal)
        {
            "water",
            "alcohol",
            "lipobond_agent"
        };
        /** 流体集 */
        private static readonly List<Liquid> liquids = new List<Liquid>();
        /** Id映射表 */
        private static readonly Dictionary<string, int> bitByLiquidId = new Dictionary<string, int>(StringComparer.Ordinal);
        private static readonly HashSet<string> registeredLiquidIds = new HashSet<string>(StringComparer.Ordinal);
        /** CurrentPart映射表 */
        private static readonly Dictionary<string, int> bitByCurrentPart = new Dictionary<string, int>(StringComparer.Ordinal);
        private static bool registerLocked = false;
        public static int LiquidCount => liquids.Count;
        public static bool IsWetLiquid(int index) => wetMask[index];
        public static int Offset { get; internal set; }
        public static int getIDfromUID(int uid) => uid-Offset;
        public static int getUIDfromID(int id) => id+Offset;
        public static Liquid getLiquidfromID(int id) => liquids[id];
        /** 流体注册 */
        public static bool RegisterLiquid(Liquid liquid, string color, int? colorMultiplier = null, bool isWet = false) {
            if (registerLocked ||
                liquid == null ||
                string.IsNullOrWhiteSpace(liquid.identifier) || 
                Liquid.Liquids.Exists(existing =>
                    existing != null &&
                    string.Equals(existing.identifier, liquid.identifier, StringComparison.OrdinalIgnoreCase))
                ) return false;
            // 校验重复
            if (color != null) liquid.color = color;
            if (colorMultiplier.HasValue) liquid.colorMultiplier = colorMultiplier.Value;
            string suffix = liquid.identifier.ToUpperInvariant();
            liquid.part = "PART_" + suffix;
            liquid.currentPart = "CURRENT_PART_" + suffix;
            // 补全参数
            Liquid.LiquidDict.Add(liquid.identifier, liquid);
            Liquid.Liquids.Add(liquid);
            if (liquid.metabolismRatePerDay > 0) Liquid.IngestableLiquids.Add(liquid);
            registeredLiquidIds.Add(liquid.identifier);
            if (isWet) wetLiquidIds.Add(liquid.identifier);
            // 原版注册
            return true;
        }
        internal static string GetRegisteredColor(string liquidId) =>
            registeredLiquidIds.Contains(liquidId) && bitByLiquidId.TryGetValue(liquidId, out int index) ? liquids[index].color : null;
        public static int GetIndexByLiquidId(string liquidId) {
            return liquidId != null && bitByLiquidId.TryGetValue(liquidId, out int bit) ? bit : -1;
        }
        public static int GetIndexByCurrentPart(string currentPart) {
            return currentPart != null && bitByCurrentPart.TryGetValue(currentPart, out int bit) ? bit : -1;
        }
        public static Liquid GetLiquidById(int liquidId) {
            return liquids[liquidId];
        }
        /**
         * 获取容器BitArray
         */
        public static bool GetContainerBit(GameItem container, BitArray mask) {
            mask.Length = liquids.Count;
            mask.SetAll(false);

            if (container?.modifiedState?.dict == null) return false;

            bool hasLiquid = false;
            foreach (KeyValuePair<string, TagState> liquid in container.modifiedState.dict)
            {
                if (liquid.Value.GetInt() > 0 && bitByCurrentPart.TryGetValue(liquid.Key, out int index))
                {
                    mask[index] = true;
                    hasLiquid = true;
                }
            }
            return hasLiquid;
        }
        /** 从原版流体集注册流体位 */
        public static void RegisterAllLiquidBit() {
            if (registerLocked) return;

            liquids.AddRange(Liquid.Liquids);
            wetMask = new BitArray(liquids.Count);
            for (int index = 0; index < liquids.Count; index++)
            {
                Liquid liquid = liquids[index];
                
                bitByLiquidId.Add(liquid.identifier, index);
                
                wetMask[index] = wetLiquidIds.Contains(liquid.identifier);
                
                if (string.IsNullOrEmpty(liquid.currentPart)) continue;
                
                bitByCurrentPart.Add(liquid.currentPart, index);
            }
            registerLocked = true;
        }
    }
}

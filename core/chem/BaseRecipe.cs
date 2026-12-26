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
    public class BaseRecipe
    {
        public int priority { get; private set; }
        /** 配方匹配Flag */
        public BitArray RequiredLiquidMask { get; private set; }
        /** 更新标记 */
        public int[] changeBits { get; private set; }
        private readonly string[] requiredLiquidIds;
        private readonly string[] affectedLiquidIds;
        public readonly Action<GameItem> process;
        /** <param name="priority"> 优先级 </param>
         *  <param name="requiredLiquidIds"> 需求流体 </param>
         *  <param name="affectedLiquidIds"> 数量受影响的流体 </param>
         *  <param name="process"> 配方处理函数 </param>*/
        public BaseRecipe(int priority,  string[] requiredLiquidIds, string[] affectedLiquidIds, Action<GameItem> process)
        {
            this.priority = priority;
            this.requiredLiquidIds = requiredLiquidIds;
            this.affectedLiquidIds = affectedLiquidIds;
            this.process = process;
            
            BuildLiquidBits();
        }
        /** 构建流体位 */
        private void BuildLiquidBits()
        {
            RequiredLiquidMask = new BitArray(ChemLiquid.LiquidCount);
            HashSet<int> refreshBits = new HashSet<int>();
            foreach (string id in requiredLiquidIds)
            {
                int bit = ResolveBit(id);
                RequiredLiquidMask[bit] = true;
                refreshBits.Add(bit);
            }
            foreach (string id in affectedLiquidIds)
                refreshBits.Add(ResolveBit(id));
            
            changeBits = new int[refreshBits.Count];
            refreshBits.CopyTo(changeBits);
        }
        /** 解析流体到位索引 */
        private static int ResolveBit(string id)
        {
            int bit = ChemLiquid.GetIndexByLiquidId(id);
            if (bit < 0) throw new ArgumentException($"Unknown recipe liquid '{id}'.");
            return bit;
        }
    }
}

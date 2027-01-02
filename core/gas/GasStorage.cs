// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using System;
using System.Collections.Generic;
using System.Linq;

namespace MoreChemicalExpansions.core.gas
{
    public static class GasStorage
    {
        private const string CapacityTag = "MCE_GAS_CAPACITY";
        /** 通知AdvancedUi */
        internal static event Action<GameItem> Changed;
        /** 是气体容器 */
        public static bool IsContainer(GameItem item) => GetCapacity(item) > 0;
        /** 获取容器大小 */
        public static int GetCapacity(GameItem item) => GetTagAmount(item, CapacityTag);
        /** 设置容器大小并添加回调 */
        public static void SetCapacity(GameItem item, int capacity)
        {
            if (capacity < GetTotal(item)) return;

            item.ModifyTag(CapacityTag, tag => tag.Enable().SetInt(capacity), true);
            item.mayThisTargetItemFunc -= CanTransfer;
            item.mayThisTargetItemFunc += CanTransfer;
            item.canThisTargetItemFunc -= CanTransfer;
            item.canThisTargetItemFunc += CanTransfer;
            item.onThisTargetItemFunc -= Transfer;
            item.onThisTargetItemFunc += Transfer;
            RefreshContentsSprite(item);
            Changed?.Invoke(item);
        }
        /** 获取单种气体体积 */
        public static int GetAmount(GameItem item, int id)
        {
            if (!Materials.IsGas(id)) return 0;
            return GetTagAmount(item, Materials.GetMaterial(id).gas.tag);
        }
        /** 获取剩余空间 */
        public static int GetFreeCapacity(GameItem item) => GetCapacity(item) - GetTotal(item);
        /** 枚举气体 */
        internal static IEnumerable<(int Id, int Amount)> GetContents(GameItem item)
        {
            foreach (KeyValuePair<string, TagState> entry in item.state.dict)
            {
                int id = Materials.GetId(entry.Key);
                if (!Materials.IsGas(id)) continue;
                int amount = entry.Value.GetInt();
                if (amount > 0) yield return (id, amount);
            }
        }
        /** 容器内气体总量 */
        private static int GetTotal(GameItem item)
        {
            int total = 0;
            foreach (KeyValuePair<string, TagState> entry in item.state.dict)
            {
                if (!Materials.IsGas(Materials.GetId(entry.Key))) continue;
                total += entry.Value.GetInt();
            }
            return total;
        }
        /** 读取标签 */
        private static int GetTagAmount(GameItem item, string tag) => item != null && item.state.dict.TryGetValue(tag, out TagState state) ? state.GetInt() : 0;
        /** 写入标签 */
        private static void SetTagAmount(GameItem item, string tag, int amount) => item.ModifyTag(tag, state => state.Enable().SetInt(amount), true);
        
        /** 设置气体体积 */
        public static void SetAmount(GameItem item, int id, int amount)
        {
            if (!Materials.IsGas(id) || !IsContainer(item) || amount < 0) return;
            string tag = Materials.GetMaterial(id).gas.tag;
            if (amount - GetTagAmount(item, tag) > GetFreeCapacity(item)) return;
            SetTagAmount(item, tag, amount);
            RefreshContentsSprite(item);
            Changed?.Invoke(item);
        }
        private static void RefreshContentsSprite(GameItem item)
        {
            if (item is GameItemElement element && item.getItemSpriteModifierForItemFunc != null)
                element.HandleInnateModSprite();
        }
        /** 两个容器可以转移气体 */
        private static bool CanTransfer(GameItem source, GameItem target) =>
            source != target && 
            IsContainer(source) && 
            IsContainer(target) &&
            GeneralHelper.IsItemOwned(source) && 
            GeneralHelper.IsItemOwned(target) &&
            GetTotal(source) > 0 && 
            GetFreeCapacity(target) > 0;
        /** 转移气体 */
        private static void Transfer(GameItem source, GameItem target)
        {
            (int Id, int Amount)[] parts = GetContents(source).ToArray();
            int[] amounts = parts.Select(part => part.Amount).ToArray();
            
            int trans = Math.Min(amounts.Sum(), GetFreeCapacity(target));
            if (trans <= 0) return;

            int[] moved = WaterHelper.SplitProportionally(amounts, trans);
            for (int i = 0; i < parts.Length; i++)
            {
                if (moved[i] == 0) continue;

                (int Id, int Amount) part = parts[i];
                string tag = Materials.GetMaterial(part.Id).gas.tag;
                SetTagAmount(source, tag, part.Amount - moved[i]);
                SetTagAmount(target, tag, GetTagAmount(target, tag) + moved[i]);
            }

            source.Validate();
            target.Validate();
            Changed?.Invoke(source);
            Changed?.Invoke(target);
        }
    }
}

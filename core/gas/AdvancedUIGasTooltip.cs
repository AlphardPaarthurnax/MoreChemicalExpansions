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
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MoreChemicalExpansions.core.chem;

namespace MoreChemicalExpansions.core.gas
{
    internal static class AdvancedUIGasTooltip
    {
        private const string AdvancedUiId = "tinyblack.advancedui.prototype";
        private const string ContentsId = Utils.ModId + ".gas";
        private static NativeContents provider;

        /** AdvancedUI状态 */
        internal static bool IsActive => provider != null && provider.IsAvailable();
        /** 查找启用的AdvancedUI */
        internal static void Register()
        {
            if (provider != null) return;

            LoadedMod advancedUi = ModLoader.Mods.Find(mod => mod.IsEnabled && mod.Manifest?.ID == AdvancedUiId);
            if (advancedUi?.Assembly == null) return;

            provider = new NativeContents(advancedUi.Assembly);
        }
        internal static void Unregister()
        {
            provider?.Dispose();
            provider = null;
        }

        /** 后置回调 添加UI*/
        private static void AppendGasContents(GameItem __0, object __result)
        {
            provider?.Append(__0, __result, ContentsId + ".volume", null);
        }
        internal static bool TryAppendMachineSlot(GameItem item, object data, string id, string label)
        {
            return provider?.Append(item, data, id, label) == true;
        }

        private static void ApplyComponentColor(string __0, ref string __result)
        {
            int id = Materials.GetId(__0);
            if (id == 0) return;
            
            Material material = Materials.GetMaterial(id);
            if (Materials.IsGas(id))
            {
                __result = material.gas.color;
                return;
            }

            string color = Materials.IsSolid(id) ? material.solid.color : material.liquid.color;
            __result = "#" + color;
        }

        private sealed class NativeContents : IDisposable
        {
            private readonly Harmony harmony = new Harmony(ContentsId);
            private readonly MethodInfo readItem;
            private readonly MethodInfo postfix;
            private readonly MethodInfo componentColor;
            private readonly MethodInfo colorPostfix;
            private readonly ConstructorInfo createEntry;
            private readonly ConstructorInfo createPart;
            private readonly FieldInfo itemContents;
            private readonly Dictionary<string, FieldInfo> entryFields;
            private readonly Dictionary<string, FieldInfo> partFields;
            private readonly Func<bool> available;
            private readonly Action<GameItem> invalidate;
            /** 绑定 AdvancedUI 成员 */
            internal NativeContents(Assembly assembly)
            {
                available = (Func<bool>)AccessTools.Method("AdvancedUI.Api.AUIProperties:get_IsAvailable").CreateDelegate(typeof(Func<bool>));
                invalidate = (Action<GameItem>)AccessTools.Method("AdvancedUI.Api.AUIProperties:Invalidate", new[] { typeof(GameItem) }).CreateDelegate(typeof(Action<GameItem>));
                readItem = AccessTools.Method("AdvancedUI.Prototype.Capture:ReadItem");
                itemContents = AccessTools.Field("AdvancedUI.Prototype.ItemData:contents");
                createEntry = AccessTools.Constructor(AccessTools.TypeByName("AdvancedUI.Prototype.Entry"), Type.EmptyTypes);
                createPart = AccessTools.Constructor(AccessTools.TypeByName("AdvancedUI.Prototype.Part"), Type.EmptyTypes);
                entryFields = new Dictionary<string, FieldInfo>(StringComparer.Ordinal)
                {
                    { "id", AccessTools.Field("AdvancedUI.Prototype.Entry:id") },
                    { "kind", AccessTools.Field("AdvancedUI.Prototype.Entry:kind") },
                    { "label", AccessTools.Field("AdvancedUI.Prototype.Entry:label") },
                    { "current", AccessTools.Field("AdvancedUI.Prototype.Entry:current") },
                    { "max", AccessTools.Field("AdvancedUI.Prototype.Entry:max") },
                    { "unit", AccessTools.Field("AdvancedUI.Prototype.Entry:unit") },
                    { "contentName", AccessTools.Field("AdvancedUI.Prototype.Entry:contentName") },
                    { "note", AccessTools.Field("AdvancedUI.Prototype.Entry:note") },
                    { "provider", AccessTools.Field("AdvancedUI.Prototype.Entry:provider") },
                    { "parts", AccessTools.Field("AdvancedUI.Prototype.Entry:parts") }
                };
                partFields = new Dictionary<string, FieldInfo>(StringComparer.Ordinal)
                {
                    { "id", AccessTools.Field("AdvancedUI.Prototype.Part:id") },
                    { "name", AccessTools.Field("AdvancedUI.Prototype.Part:name") },
                    { "amount", AccessTools.Field("AdvancedUI.Prototype.Part:amount") },
                    { "percent", AccessTools.Field("AdvancedUI.Prototype.Part:percent") }
                };
                postfix = AccessTools.Method(typeof(AdvancedUIGasTooltip), nameof(AppendGasContents));
                colorPostfix = AccessTools.Method(typeof(AdvancedUIGasTooltip), nameof(ApplyComponentColor));
                componentColor = AccessTools.Method("AdvancedUI.Prototype.PanelLayout:ComponentColor", new[] { typeof(string) });
                harmony.Patch(readItem, postfix: new HarmonyMethod(postfix));
                if (componentColor != null)
                    harmony.Patch(componentColor, postfix: new HarmonyMethod(colorPostfix));
                GasStorage.Changed += Invalidate;
            }
            internal bool IsAvailable() => available();
            
            /** UI */
            internal bool Append(GameItem item, object data, string id, string label)
            {
                int capacity = GasStorage.GetCapacity(item); // 总容量
                if (capacity <= 0 || data == null) return false;

                (int Id, int Amount)[] parts = GasStorage.GetContents(item).ToArray(); // 成分量
                double total = parts.Sum(part => (double)part.Amount); // 总成分量
                
                string contents = parts.Length == 1 
                    ? Materials.GetMaterial(parts[0].Id).gas.getDisplayName()
                    : Utils.Text(parts.Length == 0 ? "gas_contents_empty" : "gas_contents_mixture");

                // 绘制
                object entry = createEntry.Invoke(null); // 创建记录
                entryFields["id"].SetValue(entry, id); // 设id
                if (label != null)
                    entryFields["label"].SetValue(entry, label);
                entryFields["kind"].SetValue(entry, "liquid"); // 显示类型 白嫖流体类
                entryFields["current"].SetValue(entry, total / 1_000d); // 已装体积 -> 总成分量
                entryFields["max"].SetValue(entry, capacity / 1_000d); // 总容量
                entryFields["unit"].SetValue(entry, "mL"); // 单位
                entryFields["contentName"].SetValue(entry, contents); // 名称
                entryFields["note"].SetValue(entry, "native-component"); // 成分标记
                entryFields["provider"].SetValue(entry, ContentsId); // 来源？

                // 遍历显示成分
                IList componentRows = (IList)entryFields["parts"].GetValue(entry);
                foreach ((int Id, int Amount) part in parts)
                {
                    Gas gas = Materials.GetMaterial(part.Id).gas;
                    object row = createPart.Invoke(null);// 创建行
                    partFields["id"].SetValue(row, gas.tag);
                    partFields["name"].SetValue(row, gas.getDisplayName());
                    partFields["amount"].SetValue(row, part.Amount / 1_000d);
                    partFields["percent"].SetValue(row, part.Amount / total * 100d);
                    componentRows.Add(row);
                }

                ((IList)itemContents.GetValue(data)).Add(entry); // 添加记录
                return true;
            }
            /** 刷新缓存 */
            private void Invalidate(GameItem item)
            {
                if (IsAvailable()) invalidate(item);
            }
            public void Dispose()
            {
                GasStorage.Changed -= Invalidate;
                if (componentColor != null) harmony.Unpatch(componentColor, colorPostfix);
                harmony.Unpatch(readItem, postfix);
            }
        }
    }
}

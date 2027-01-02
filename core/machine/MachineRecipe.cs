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
using MoreChemicalExpansions.core.gas;
using MoreChemicalExpansions.core.items;

namespace MoreChemicalExpansions.core.machine
{
    public class MachineRecipe : IEquatable<MachineRecipe>
    {
        public string id { get; }
        public int priority { get; private set; }
        public int workload { get; private set; }
        private readonly List<(string slot, int id, int amount, float probability)> materials = new List<(string slot, int id, int amount, float probability)>();
        private readonly List<(string slot, int id, int amount, float probability)> outcomes =  new List<(string slot, int id, int amount, float probability)>();
        private Func<Dictionary<string, Dictionary<int, int>>, bool> matcher;
        private Func<RecipeMachine, bool> process;
        public delegate void RandomRule(out List<(string slot, int id, int amount)> pMaterials, out List<(string slot, int id, int amount)> pOutcomes);
        private RandomRule randomRule;
        private Func<int, float> qualityToProbability = quality => quality * 0.01f;
        
        public MachineRecipe(string id, int priority, int workload, 
            (string slot, int id, int amount, float probability)[] materials, 
            (string slot, int id, int amount, float probability)[] outcomes)
        {
            if (string.IsNullOrWhiteSpace(id) || workload < 0  || materials == null || outcomes == null || outcomes.Length == 0)
                throw new ArgumentException("Invalid Recipe");

            this.id = id;
            this.workload = workload;
            this.priority = priority;
            
            this.materials.AddRange(materials);
            this.outcomes.AddRange(outcomes);
        }
        internal bool CanOutputItem(string slotId, int itemUid)
        {
            return outcomes.Exists(output => output.slot == slotId && output.id == itemUid && output.amount > 0);
        }
        public MachineRecipe setMatcher(Func<Dictionary<string, Dictionary<int, int>>, bool> matcher)
        {
            this.matcher = matcher;
            return this;
        }
        public MachineRecipe setProcess(Func<RecipeMachine, bool> process)
        {
            this.process = process;
            return this;
        }
        public MachineRecipe setRandomRule(RandomRule randomRule)
        {
            this.randomRule = randomRule;
            return this;
        }
        public MachineRecipe setQualityToProbability(Func<int, float> converter)
        {
            qualityToProbability = converter;
            return this;
        }
        public bool matchRecipe(Dictionary<string, Dictionary<int, int>> inventory)
        {
            if (matcher != null)
            {
                return matcher(inventory);
            }
            foreach ((string slot, int id, int amount, float probability) material in materials)
            {
                if (!inventory.TryGetValue(material.slot, out Dictionary<int, int> slotInventory)) return false;
                if (!slotInventory.TryGetValue(material.id, out int itemAmount)) return false;
                if (itemAmount < material.amount) return false;
            }
            return true;
        }
        public void Random(RecipeMachine machine, out List<(string slot, int id, int amount)> pMaterials, out List<(string slot, int id, int amount)> pOutcomes)
        {
            if (randomRule != null)
            {
                randomRule(out pMaterials, out pOutcomes);
                return;
            }

            float qualityX = qualityToProbability(machine.GetEffectiveQuality(machine.machineItem));
            
            pMaterials = new List<(string, int, int)>(materials.Count);
            pOutcomes =  new List<(string, int, int)>(outcomes.Count);
            
            foreach ((string slot, int id, int amount, float probability) x in materials)
            {
                int pa;
                if (x.probability >= 1f) pa = x.amount;
                else pa = ItemRegistry.IsItem(x.id) ? Utils.WeightRandom(x.probability, x.amount) : Utils.SimRandom(x.probability, x.amount);
                pMaterials.Add((x.slot, x.id, pa));
            }
            foreach ((string slot, int id, int amount, float probability) x in outcomes)
            {
                int pa;
                float p = Math.Max(0f, Math.Min(1f, x.probability + qualityX));
                if (p >= 1f) pa = x.amount;
                else pa = ItemRegistry.IsItem(x.id) ? Utils.WeightRandom(p, x.amount) : Utils.SimRandom(p, x.amount);
                pOutcomes.Add((x.slot, x.id, pa));
            }
        }
        public bool Process(RecipeMachine machine)
        {
            if (process != null)
            {
                return process(machine);
            }
            // ---- 实际消耗产出 ----
            List<(string slot, int id, int amount)> pMaterials = new List<(string slot, int id, int amount)>();
            List<(string slot, int id, int amount)> pOutcomes =  new List<(string slot, int id, int amount)>();
            Random(machine, out pMaterials, out pOutcomes);
            
            // ---- 剩余空间 ----
            Dictionary<string, int> needLiquidSpace =  new Dictionary<string, int>();
            Dictionary<string, int> needGasSpace =  new Dictionary<string, int>();
            Dictionary<string, GameGridInventory> tempItemSpace =  new Dictionary<string, GameGridInventory>();
            List<GameItem> newItems = new List<GameItem>();
            Dictionary<GameItem, int> originalStackCounts = new Dictionary<GameItem, int>();
            
            foreach ((string slot, int id, int amount) material in pMaterials)
            {
                if (!ItemRegistry.IsItem(material.id))
                {
                    Dictionary<string, int> space = Materials.IsGas(material.id) ? needGasSpace : needLiquidSpace;
                    space.TryGetValue(material.slot, out int old);
                    space[material.slot] = old - material.amount;
                    continue;
                }
                // 物品移动
                GameGridInventory itemSlot = machine.getItemSlot(material.slot);
                if (!tempItemSpace.TryGetValue(material.slot, out GameGridInventory spaceI))
                {
                    GameGridInventory tempSlot = new GameGridInventory(itemSlot.inventoryShape.width + 1, itemSlot.inventoryShape.height + 1);
                    tempItemSpace.Add(material.slot,tempSlot);
                }
                spaceI = tempItemSpace[material.slot];
                        
                int amount = material.amount;
                foreach (GameItem item in itemSlot.childItems.ToArray())
                {
                    if (ItemRegistry.getIndexfromItemId(item.identifier) != -1 &&
                        ItemRegistry.getUIDfromID(ItemRegistry.getIndexfromItemId(item.identifier)) == material.id)
                    {
                        while (amount > 0 && item.parentInventory == itemSlot && item.unitCount > 0)
                        {
                            SlotMarker marker = spaceI.TryFindOneValidInventorySlot(item);
                            if (marker == null) break;

                            int moved = marker.TryAcceptOnce(Math.Min(amount, item.unitCount));
                            if (moved <= 0) break;

                            amount -= moved;
                        }
                    }
                }
            }
            foreach ((string slot, int id, int amount) outcome in pOutcomes)
            {
                if (!ItemRegistry.IsItem(outcome.id))
                {
                    Dictionary<string, int> space = Materials.IsGas(outcome.id) ? needGasSpace : needLiquidSpace;
                    space.TryGetValue(outcome.slot, out int old);
                    space[outcome.slot] = old + outcome.amount;
                    continue;
                }
                // 物品产出
                GameGridInventory itemSlot = machine.getItemSlot(outcome.slot);
                int amount = outcome.amount;
                while (amount > 0)
                {
                    GameItem item = ItemRegistry.getGameItemfromID(ItemRegistry.getIDfromUID(outcome.id));
                    
                    item.SetUnitCount(amount);
                    SlotMarker marker = itemSlot.TryFindOneValidInventorySlot(item);
                    if (marker != null)
                    {
                        item.SetUnitCount(Math.Min(amount, marker.numTransfer));
                        GameItem target = marker.targetItem;
                        int oldCount = target?.unitCount ?? 0;
                        int moved = marker.TryAcceptOnce(amount);
                        amount -= moved;
                        if (moved <= 0) {
                            item.Destroy();
                            break;
                        }
                        if (target == null) {
                            newItems.Add(marker.item);
                        } else {
                            if (!newItems.Contains(target) && !originalStackCounts.ContainsKey(target))
                                originalStackCounts.Add(target, oldCount);
                            item.Destroy();
                        }
                    } else {
                        item.Destroy();
                        break;
                    }
                }
                if (amount > 0)
                {
                    foreach (GameItem item in newItems)
                    {
                        item.parentInventory?.Expel(item);
                        item.Destroy();
                    }
                    foreach (KeyValuePair<GameItem, int> stack in originalStackCounts)
                    {
                        stack.Key.SetUnitCount(stack.Value);
                    }
                    foreach (KeyValuePair<string, GameGridInventory> inventory in tempItemSpace)
                    {
                        GameGridInventory originalSlot = machine.getItemSlot(inventory.Key);
                        foreach (GameItem item in inventory.Value.childItems.ToArray())
                        {
                            while (item.parentInventory == inventory.Value && item.unitCount > 0)
                            {
                                SlotMarker marker = originalSlot.TryFindOneValidInventorySlot(item);
                                if (marker == null || marker.inventory != originalSlot || marker.TryAcceptOnce(item.unitCount) <= 0)
                                {
                                    UnityEngine.Debug.LogError($"Could not return '{item.identifier}' to machine slot '{inventory.Key}'.");
                                    break;
                                }
                            }
                        }
                        if (inventory.Value.childItems.Count == 0) UnityEngine.Object.Destroy(inventory.Value.handler.gameObject);
                    }
                    return false;
                }
            }
            // 流体气体空间
            foreach (KeyValuePair<string, int> slot in needLiquidSpace)
            {
                if (machine.getLiquidSlot(slot.Key) == null ||
                    WaterHelper.GetFreeCapacity(machine.getLiquidSlot(slot.Key).childItem) < slot.Value)
                {
                    foreach (GameItem item in newItems)
                    {
                        item.parentInventory?.Expel(item);
                        item.Destroy();
                    }
                    foreach (KeyValuePair<GameItem, int> stack in originalStackCounts)
                    {
                        stack.Key.SetUnitCount(stack.Value);
                    }
                    foreach (KeyValuePair<string, GameGridInventory> inventory in tempItemSpace)
                    {
                        GameGridInventory originalSlot = machine.getItemSlot(inventory.Key);
                        foreach (GameItem item in inventory.Value.childItems.ToArray())
                        {
                            while (item.parentInventory == inventory.Value && item.unitCount > 0)
                            {
                                SlotMarker marker = originalSlot.TryFindOneValidInventorySlot(item);
                                if (marker == null || marker.inventory != originalSlot || marker.TryAcceptOnce(item.unitCount) <= 0)
                                {
                                    UnityEngine.Debug.LogError($"Could not return '{item.identifier}' to machine slot '{inventory.Key}'.");
                                    break;
                                }
                            }
                        }
                        if (inventory.Value.childItems.Count == 0) UnityEngine.Object.Destroy(inventory.Value.handler.gameObject);
                    }
                    return false;
                }
            }
            foreach (KeyValuePair<string, int> slot in needGasSpace)
            {
                if (machine.getGasSlot(slot.Key) == null ||
                    GasStorage.GetFreeCapacity(machine.getGasSlot(slot.Key).childItem) < slot.Value)
                {
                    foreach (GameItem item in newItems)
                    {
                        item.parentInventory?.Expel(item);
                        item.Destroy();
                    }
                    foreach (KeyValuePair<GameItem, int> stack in originalStackCounts)
                    {
                        stack.Key.SetUnitCount(stack.Value);
                    }
                    foreach (KeyValuePair<string, GameGridInventory> inventory in tempItemSpace)
                    {
                        GameGridInventory originalSlot = machine.getItemSlot(inventory.Key);
                        foreach (GameItem item in inventory.Value.childItems.ToArray())
                        {
                            while (item.parentInventory == inventory.Value && item.unitCount > 0)
                            {
                                SlotMarker marker = originalSlot.TryFindOneValidInventorySlot(item);
                                if (marker == null || marker.inventory != originalSlot ||
                                    marker.TryAcceptOnce(item.unitCount) <= 0)
                                {
                                    UnityEngine.Debug.LogError(
                                        $"Could not return '{item.identifier}' to machine slot '{inventory.Key}'.");
                                    break;
                                }
                            }
                        }
                        if (inventory.Value.childItems.Count == 0) UnityEngine.Object.Destroy(inventory.Value.handler.gameObject);
                    }
                    return false;
                }
            }
            // 流体气体修改
            foreach ((string slot, int id, int amount) material in pMaterials)
            {
                if (ItemRegistry.IsItem(material.id)) continue;
                // 气体
                if (Materials.IsGas(material.id))
                {
                    GameItem tank = machine.getGasSlot(material.slot).childItem;
                    int amount = GasStorage.GetAmount(tank, material.id);
                    GasStorage.SetAmount(tank, material.id, amount - material.amount);
                    continue;
                }
                // 固液
                Material m = Materials.GetMaterial(material.id);
                Liquid phase = Materials.IsSolid(material.id) ? m.solid : m.liquid;
                GameItem container = machine.getLiquidSlot(material.slot).childItem;
                container.ModifyTag(phase.currentPart, tag => tag.Enable().SetInt(container.ReadTagInt(phase.currentPart) - material.amount));
                WaterFeatureHelper.UpdateWaterFeature(container, false);
                SpriteHelper.UpdateWaterContainerSprite(container);
            }
            foreach ((string slot, int id, int amount) outcome in pOutcomes)
            {
                if (ItemRegistry.IsItem(outcome.id)) continue;
                // 气体
                if (Materials.IsGas(outcome.id))
                {
                    GameItem tank = machine.getGasSlot(outcome.slot).childItem;
                    int amount = GasStorage.GetAmount(tank, outcome.id);
                    GasStorage.SetAmount(tank, outcome.id, amount + outcome.amount);
                    continue;
                }
                // 固液
                Material m = Materials.GetMaterial(outcome.id);
                Liquid phase = Materials.IsSolid(outcome.id) ? m.solid : m.liquid;
                GameItem container = machine.getLiquidSlot(outcome.slot).childItem;
                container.ModifyTag(phase.currentPart, tag => tag.Enable().SetInt(container.ReadTagInt(phase.currentPart) + outcome.amount));
                WaterFeatureHelper.UpdateWaterFeature(container, false);
                SpriteHelper.UpdateWaterContainerSprite(container);
            }
            // 释放空间
            foreach (GameGridInventory tempSlot in tempItemSpace.Values)
            {
                foreach (GameItem item in tempSlot.childItems.ToArray())
                {
                    tempSlot.Expel(item);
                    item.Destroy();
                }
                UnityEngine.Object.Destroy(tempSlot.handler.gameObject);
            }
            return true;
        }
        public bool Equals(MachineRecipe other)
        {
            return other != null && string.Equals(id, other.id, StringComparison.Ordinal);
        }
    }
}

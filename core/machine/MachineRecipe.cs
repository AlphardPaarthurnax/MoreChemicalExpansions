using System;
using System.Collections.Generic;
using MoreChemicalExpansions.core.chem;
using MoreChemicalExpansions.core.gas;
using MoreChemicalExpansions.core.items;

namespace MoreChemicalExpansions.core.machine
{
    public class MachineRecipe : IEquatable<MachineRecipe>
    {
        public enum MaterialKind { Item, Liquid, Gas, ERROR}
        
        public string id { get; }
        public int priority { get; private set; }
        public int workload { get; private set; }
        private readonly List<(string slot, int id, int amount, float probability)> materials = new List<(string slot, int id, int amount, float probability)>();
        private readonly List<(string slot, int id, int amount, float probability)> outcomes =  new List<(string slot, int id, int amount, float probability)>();
        private Func<Dictionary<string, Dictionary<int, int>>, bool> matcher;
        private Action<RecipeMachine> process;
        
        public MachineRecipe(string id, int priority, int workload, 
            (string slot, MaterialKind kind, string id, int amount, float probability)[] materials, 
            (string slot, MaterialKind kind, string id, int amount, float probability)[] outcomes)
        {
            if (string.IsNullOrWhiteSpace(id) || workload < 0 || outcomes.Length == 0)
                throw new ArgumentException("A recipe needs an ID, positive work and at least one outcome.");

            this.id = id;
            this.workload = workload;
            this.priority = priority;

            foreach ((string slot, MaterialKind kind, string id, int amount, float probability) material in materials)
            {
                if (material.kind == MaterialKind.Item) {
                    int itemId = ItemRegistry.getIndexfromItemId(material.id);
                    if (itemId <= -1) throw new ArgumentException($"Recipe '{id}' cannot resolve {material.kind} ID '{material.id ?? "<null>"}' in slot '{material.slot}'.");
                    this.materials.Add((material.slot, ItemRegistry.getUIDfromID(itemId), material.amount, material.probability));
                } else if (material.kind == MaterialKind.Liquid) {
                    int liquidId = ChemLiquid.GetIndexByLiquidId(material.id);
                    if (liquidId < 0) throw new ArgumentException($"Recipe '{id}' cannot resolve {material.kind} ID '{material.id ?? "<null>"}' in slot '{material.slot}'.");
                    this.materials.Add((material.slot, ChemLiquid.getUIDfromID(liquidId), material.amount, material.probability));
                } else if (material.kind == MaterialKind.Gas) {
                    int gasId = Gas.getIDfromStringId(material.id);
                    if (gasId <= -1) throw new ArgumentException($"Recipe '{id}' cannot resolve {material.kind} ID '{material.id ?? "<null>"}' in slot '{material.slot}'.");
                    this.materials.Add((material.slot, Gas.getUIDfromID(gasId), material.amount, material.probability));
                }
            }
            foreach ((string slot, MaterialKind kind, string id, int amount, float probability) outcome in outcomes)
            {
                if (outcome.kind == MaterialKind.Item) {
                    int itemId = ItemRegistry.getIndexfromItemId(outcome.id);
                    if (itemId <= -1) throw new ArgumentException($"Recipe '{id}' cannot resolve {outcome.kind} ID '{outcome.id ?? "<null>"}' in slot '{outcome.slot}'.");
                    this.outcomes.Add((outcome.slot, ItemRegistry.getUIDfromID(itemId), outcome.amount, outcome.probability));
                } else if (outcome.kind == MaterialKind.Liquid) {
                    int liquidId = ChemLiquid.GetIndexByLiquidId(outcome.id);
                    if (liquidId < 0) throw new ArgumentException($"Recipe '{id}' cannot resolve {outcome.kind} ID '{outcome.id ?? "<null>"}' in slot '{outcome.slot}'.");
                    this.outcomes.Add((outcome.slot, ChemLiquid.getUIDfromID(liquidId), outcome.amount, outcome.probability));
                } else if (outcome.kind == MaterialKind.Gas) {
                    int gasId = Gas.getIDfromStringId(outcome.id);
                    if (gasId <= -1) throw new ArgumentException($"Recipe '{id}' cannot resolve {outcome.kind} ID '{outcome.id ?? "<null>"}' in slot '{outcome.slot}'.");
                    this.outcomes.Add((outcome.slot, Gas.getUIDfromID(gasId), outcome.amount, outcome.probability));
                }
            }
        }
        public MachineRecipe setMatcher(Func<Dictionary<string, Dictionary<int, int>>, bool> matcher)
        {
            this.matcher = matcher;
            return this;
        }
        public MachineRecipe setProcess(Action process)
        {
            this.process = process;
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
        public void Process(RecipeMachine machine)
        {
            if (process != null)
            {
                process(machine);
                return;
            }

            // ---- 实际消耗产出 ----
            List<(string slot, int id, int amount)> pMaterials = new List<(string slot, int id, int amount)>();
            List<(string slot, int id, int amount)> pOutcomes =  new List<(string slot, int id, int amount)>();
            
            foreach ((string slot, int id, int amount, float probability) material in materials)
            {
                if (material.probability < 1.0f && Utils.GetMaterialKind(material.id) == MaterialKind.Item) {
                    pMaterials.Add((material.slot, material.id, Utils.WeightRandom(material.probability, material.amount)));
                } else if (material.probability < 1.0f && Utils.GetMaterialKind(material.id) != MaterialKind.Item) {
                    pMaterials.Add((material.slot, material.id, Utils.SimRandom(material.probability, material.amount)));
                } else {
                    pMaterials.Add((material.slot, material.id, material.amount));
                }
            }
            foreach ((string slot, int id, int amount, float probability) outcome in outcomes)
            {
                if (outcome.probability < 1.0f && Utils.GetMaterialKind(outcome.id) == MaterialKind.Item) {
                    pOutcomes.Add((outcome.slot, outcome.id, Utils.WeightRandom(outcome.probability, outcome.amount)));
                } else if (outcome.probability < 1.0f && Utils.GetMaterialKind(outcome.id) != MaterialKind.Item) {
                    pOutcomes.Add((outcome.slot, outcome.id, Utils.SimRandom(outcome.probability, outcome.amount)));
                } else {
                    pOutcomes.Add((outcome.slot, outcome.id, outcome.amount));
                }
            }
            
            // ---- 剩余空间 ----
            Dictionary<string, int> needLiquidSpace =  new Dictionary<string, int>();
            Dictionary<string, int> needGasSpace =  new Dictionary<string, int>();
            
            foreach ((string slot, int id, int amount) material in pMaterials)
            {
                switch (Utils.GetMaterialKind(material.id))
                {
                    case MaterialKind.Liquid:
                        needLiquidSpace.TryGetValue(material.slot, out int spaceL);
                        needLiquidSpace[material.slot] = spaceL - material.amount;
                        break;
                    case MaterialKind.Gas:
                        needGasSpace.TryGetValue(material.slot, out int spaceG);
                        needGasSpace[material.slot] = spaceG - material.amount;
                        break;
                    case MaterialKind.Item:
                        
                        break;
                }
            }
            foreach ((string slot, int id, int amount) material in pOutcomes)
            {
                switch (Utils.GetMaterialKind(material.id))
                {
                    case MaterialKind.Liquid:
                        needLiquidSpace.TryGetValue(material.slot, out int spaceL);
                        needLiquidSpace[material.slot] = spaceL + material.amount;

                        break;
                    case MaterialKind.Gas:
                        needGasSpace.TryGetValue(material.slot, out int spaceG);
                        needGasSpace[material.slot] = spaceG + material.amount;
                        break;
                    case MaterialKind.Item:
                        
                        break;
                }
            }
            foreach (KeyValuePair<string, int> slot in needLiquidSpace)
            {
                if(machine.getLiquidSlot(slot.Key) == null) return;
                if(WaterHelper.GetFreeCapacity(machine.getLiquidSlot(slot.Key).childItem) < slot.Value) return;
            }
            foreach (KeyValuePair<string, int> slot in needGasSpace)
            {
                if(machine.getGasSlot(slot.Key) == null) return;
                if(GasStorage.GetFreeCapacity(machine.getLiquidSlot(slot.Key).childItem) < slot.Value) return;
            }
            
            
            
            
            
            
            
            foreach ((string slot, int id, int amount, float probability) material in materials)
            {
                if (material.probability <= 0f) continue;
                int remaining = material.probability >= 1f
                    ? material.amount : Utils.WeightRandom(material.probability, material.amount);
                if (remaining <= 0) continue;

                MaterialKind kind = Utils.GetMaterialKind(material.id);
                if (kind == MaterialKind.Item)
                {
                    if (!itemSlots.TryGetValue(material.slot, out (int index, GameGridInventory inventory) slot)) return false;
                    int itemId = ItemRegistry.getIDfromUID(material.id);
                    foreach (GameItem item in slot.inventory.childItems)
                    {
                        if (item == null || ItemRegistry.getIndexfromItemId(item.identifier) != itemId) continue;
                        itemDeductions.TryGetValue(item, out int previous);
                        int amount = Math.Min(remaining, item.unitCount - previous);
                        if (amount <= 0) continue;
                        itemDeductions[item] = previous + amount;
                        remaining -= amount;
                        if (remaining == 0) break;
                    }
                }
                else
                {
                    bool liquid = kind == MaterialKind.Liquid;
                    if (!liquid && kind != MaterialKind.Gas) return false;
                    if (!(liquid ? liquidSlots : gasSlots).TryGetValue(material.slot, out (int index, GameSlotInventory inventory) slot))
                        return false;

                    string component = liquid
                        ? ChemLiquid.getLiquidfromID(ChemLiquid.getIDfromUID(material.id)).currentPart
                        : Gas.getGasfromID(Gas.getIDfromUID(material.id)).id;
                    foreach (GameItem container in slot.inventory.childItems)
                    {
                        if (container == null) continue;
                        int available = liquid ? container.GetTagReadonly(component).GetInt() : GasStorage.GetAmount(container, component);
                        (GameItem, MaterialKind, string) key = (container, kind, component);
                        volumeDeductions.TryGetValue(key, out int previous);
                        int amount = Math.Min(remaining, available - previous);
                        if (amount <= 0) continue;
                        volumeDeductions[key] = previous + amount;
                        containerVolumeChanges.TryGetValue(container, out int volumeChange);
                        containerVolumeChanges[container] = volumeChange - amount;
                        volumeChanges.Add((container, kind, component, -amount));
                        remaining -= amount;
                        if (remaining == 0) break;
                    }
                }
                if (remaining > 0) return false;
            }

            foreach ((string slot, int id, int amount, float probability) outcome in outcomes)
            {
                if (outcome.probability <= 0f) continue;
                int remaining = outcome.probability >= 1f
                    ? outcome.amount : Utils.WeightRandom(outcome.probability, outcome.amount);
                if (remaining <= 0) continue;

                MaterialKind kind = Utils.GetMaterialKind(outcome.id);
                if (kind == MaterialKind.Item)
                {
                    if (!itemSlots.TryGetValue(outcome.slot, out (int index, GameGridInventory inventory) grid)) return false;
                    itemOutputs.Add((grid.inventory, outcome.id, remaining));
                    continue;
                }

                bool liquid = kind == MaterialKind.Liquid;
                if (!liquid && kind != MaterialKind.Gas) return false;
                if (!(liquid ? liquidSlots : gasSlots).TryGetValue(outcome.slot, out (int index, GameSlotInventory inventory) slot))
                    return false;

                string component = liquid
                    ? ChemLiquid.getLiquidfromID(ChemLiquid.getIDfromUID(outcome.id)).currentPart
                    : Gas.getGasfromID(Gas.getIDfromUID(outcome.id)).id;
                foreach (GameItem container in slot.inventory.childItems)
                {
                    if (container == null) continue;
                    int free = liquid ? WaterHelper.GetFreeCapacity(container) : GasStorage.GetFreeCapacity(container);
                    containerVolumeChanges.TryGetValue(container, out int volumeChange);
                    int amount = Math.Min(remaining, free - volumeChange);
                    if (amount <= 0) continue;
                    containerVolumeChanges[container] = volumeChange + amount;
                    volumeChanges.Add((container, kind, component, amount));
                    remaining -= amount;
                    if (remaining == 0) break;
                }
                if (remaining > 0) return false;
            }

            // A later output can run out of grid space after earlier items have been placed.
            Dictionary<GameItem, int> previousStacks = new Dictionary<GameItem, int>();
            foreach ((GameGridInventory grid, int uid, int amount) output in itemOutputs)
            {
                int remaining = output.amount;
                while (remaining > 0)
                {
                    GameItem item = ItemRegistry.getGameItemfromID(ItemRegistry.getIDfromUID(output.uid));
                    item.SetUnitCount(remaining);
                    SlotMarker placement = output.grid.TryFindOneValidInventorySlot(item);
                    int amount = placement?.inventory == output.grid ? Math.Min(remaining, placement.numTransfer) : 0;
                    if (amount > 0)
                    {
                        item.SetUnitCount(amount);
                        GameItem target = placement.targetItem;
                        int previousCount = target?.unitCount ?? 0;
                        int placed = placement.TryAcceptOnce(amount);
                        if (placed > 0)
                        {
                            GameItem stored = target ?? placement.item;
                            if (!previousStacks.ContainsKey(stored)) previousStacks.Add(stored, previousCount);
                            if (target != null) item.Destroy();
                            remaining -= placed;
                            continue;
                        }
                    }

                    item.Destroy();
                    foreach (KeyValuePair<GameItem, int> stack in previousStacks)
                    {
                        if (stack.Value == 0)
                        {
                            stack.Key.parentInventory?.Expel(stack.Key);
                            stack.Key.Destroy();
                        }
                        else
                        {
                            stack.Key.SetUnitCount(stack.Value);
                        }
                    }
                    return false;
                }
            }

            foreach (KeyValuePair<GameItem, int> deduction in itemDeductions)
            {
                GameItem item = deduction.Key;
                if (item.unitCount == deduction.Value)
                {
                    item.parentInventory?.Expel(item);
                    item.Destroy();
                }
                else
                {
                    item.SetUnitCount(item.unitCount - deduction.Value);
                }
            }

            HashSet<GameItem> changedLiquids = new HashSet<GameItem>();
            foreach ((GameItem container, MaterialKind kind, string component, int amount) change in volumeChanges)
            {
                if (change.kind == MaterialKind.Liquid)
                {
                    int amount = change.container.GetTagReadonly(change.component).GetInt() + change.amount;
                    change.container.ModifyTag(change.component, tag => tag.Enable().SetInt(amount), true);
                    changedLiquids.Add(change.container);
                }
                else
                {
                    int amount = GasStorage.GetAmount(change.container, change.component) + change.amount;
                    GasStorage.SetAmount(change.container, change.component, amount);
                }
            }
            foreach (GameItem container in changedLiquids)
            {
                WaterFeatureHelper.UpdateWaterFeature(container, false);
                SpriteHelper.UpdateWaterContainerSprite(container);
            }
            return true;
        }
        public bool Equals(MachineRecipe other)
        {
            return other != null && string.Equals(id, other.id, StringComparison.Ordinal);
        }
    }
}

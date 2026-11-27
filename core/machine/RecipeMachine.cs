using System.Collections.Generic;
using MoreChemicalExpansions.core.chem;
using MoreChemicalExpansions.core.gas;
using MoreChemicalExpansions.core.items;

namespace MoreChemicalExpansions.core.machine
{
    public class RecipeMachine
    {
        private const string RecipeTag = "MCE_MACHINE_RECIPE";
        private const string ProgressTag = "MCE_MACHINE_PROGRESS";

        private readonly GameSlotInventory Battery;
        private readonly Dictionary<string, (int index,GameGridInventory inventory)> itemSlots = new Dictionary<string, (int index,GameGridInventory inventory)>();
        private readonly Dictionary<string, (int index,GameSlotInventory inventory)> liquidSlots = new Dictionary<string, (int index,GameSlotInventory inventory)>();
        private readonly Dictionary<string, (int index,GameSlotInventory inventory)> gasSlots = new Dictionary<string, (int index,GameSlotInventory inventory)>();
        private readonly List<(int index, MachineryPanel panel)> customPanels = new List<(int index, MachineryPanel panel)>();
        private readonly int powerPerCycle;
        private readonly int workPerCycle;
        private readonly List<MachineRecipe> machineRecipe = new List<MachineRecipe>();
        private bool repeatUntilBlocked = false;
        
        public RecipeMachine(int powerPerCycle, int workPerCycle)
        {
            if (powerPerCycle < 0 || workPerCycle <= 0) return;

            this.powerPerCycle = powerPerCycle;
            this.workPerCycle = workPerCycle;
            
            if (powerPerCycle != 0) Battery = new GameSlotInventory();
        }
        public RecipeMachine RegisterRecipes(MachineRecipe recipe)
        {
            if (machineRecipe.Contains(recipe)) return this;
            int index = machineRecipe.FindIndex(existing => existing.priority < recipe.priority);
            machineRecipe.Insert(index < 0 ? machineRecipe.Count : index, recipe);
            return this;
        }

        // -----  Slot  -----
        public RecipeMachine addItemSlot(int index, string id, int width, int height)
        {
            if (itemSlots.ContainsKey(id)) return this;
            GameGridInventory itemSlot = new GameGridInventory(width, height);
            itemSlot.mayInventoryAddItemFunc = (item, _) => GeneralHelper.IsItemOwned(item);
            itemSlots.Add(id, (index, itemSlot));
            return this;
        }
        public RecipeMachine addLiquidSlot(int index, string id, int width = 4, int height = 4)
        {
            if(liquidSlots.ContainsKey(id)) return this;
            GameSlotInventory liquidSlot = new GameSlotInventory(width, height);
            liquidSlot.mayInventoryAddItemFunc = (item, _) => GeneralHelper.IsItemOwned(item) && item.IsTag("LIQUID_CONTAINER_TAG");
            liquidSlots.Add(id, (index, liquidSlot));
            return this;
        }
        public RecipeMachine addGasSlot(int index, string id, int width = 4, int height = 4)
        {
            if(gasSlots.ContainsKey(id)) return this;
            GameSlotInventory gasSlot = new GameSlotInventory(width, height);
            gasSlot.mayInventoryAddItemFunc = (item, _) => GeneralHelper.IsItemOwned(item) && GasStorage.IsContainer(item);
            gasSlots.Add(id, (index, gasSlot));
            return this;
        }
        public GameGridInventory getItemSlot(string id)
        {
            if (itemSlots.ContainsKey(id)) return itemSlots[id].inventory;
            return null;
        }
        public GameSlotInventory getLiquidSlot(string id)
        {
            if (liquidSlots.ContainsKey(id)) return liquidSlots[id].inventory;
            return null;
        }
        public GameSlotInventory getGasSlot(string id)
        {
            if (gasSlots.ContainsKey(id)) return gasSlots[id].inventory;
            return null;
        }
        
        Dictionary<string, Dictionary<int, int>> itemInventory = new Dictionary<string, Dictionary<int, int>>();
        public void getInventory()
        {
            foreach (KeyValuePair<string, (int index, GameGridInventory inventory)> slot in itemSlots)
            {
                itemInventory.TryGetValue(slot.Key, out Dictionary<int, int> inventory);
                if (inventory == null)
                {
                    inventory = new Dictionary<int, int>();
                    itemInventory.Add(slot.Key, inventory);
                }
                inventory.Clear();
                if (slot.Value.inventory?.childItems == null) continue;

                foreach (GameItem item in slot.Value.inventory.childItems)
                {
                    if (item == null) continue;
                    int id = ItemRegistry.getIndexfromItemId(item.identifier);
                    if (id == -1) continue;
                    
                    inventory.TryGetValue(ItemRegistry.getUIDfromID(id), out int amount);
                    inventory[ItemRegistry.getUIDfromID(id)] = amount + item.unitCount;
                }
            }
            foreach (KeyValuePair<string, (int index, GameSlotInventory inventory)> slot in liquidSlots)
            {
                itemInventory.TryGetValue(slot.Key, out Dictionary<int, int> inventory);
                if (inventory == null)
                {
                    inventory = new Dictionary<int, int>();
                    itemInventory.Add(slot.Key, inventory);
                }
                inventory.Clear();
                if (slot.Value.inventory?.childItems == null) continue;

                foreach (GameItem item in slot.Value.inventory.childItems)
                {
                    if (item?.modifiedState?.dict == null) continue;

                    foreach (KeyValuePair<string, TagState> part in item.modifiedState.dict)
                    {
                        int liquidIndex = ChemLiquid.GetIndexByCurrentPart(part.Key);
                        if (liquidIndex < 0) continue;

                        int amount = part.Value.GetInt();
                        if (amount <= 0) continue;

                        inventory.TryGetValue(ChemLiquid.getUIDfromID(liquidIndex), out int total);
                        inventory[ChemLiquid.getUIDfromID(liquidIndex)] = total + amount;
                    }
                }
            }
            foreach (KeyValuePair<string, (int index, GameSlotInventory inventory)> slot in gasSlots)
            {
                itemInventory.TryGetValue(slot.Key, out Dictionary<int, int> inventory);
                if (inventory == null)
                {
                    inventory = new Dictionary<int, int>();
                    itemInventory.Add(slot.Key, inventory);
                }
                inventory.Clear();
                if (slot.Value.inventory?.childItems == null) continue;

                foreach (GameItem item in slot.Value.inventory.childItems)
                {
                    if (item == null) continue;

                    foreach ((string Id, int Amount) gas in GasStorage.GetContents(item))
                    {
                        int id = Gas.getIDfromStringId(gas.Id);
                        if (id == -1) continue;
                        inventory.TryGetValue(Gas.getUIDfromID(id), out int total);
                        inventory[Gas.getUIDfromID(id)] = total + gas.Amount;
                    }
                }
            }
        }
        /** UI 布局 */
        public virtual PixelWindow CreateWindow()
        {
            List<MachineryPanel> panels = new List<MachineryPanel>();
            List<(int index, MachineryPanel panel)> indexPanels = new List<(int index, MachineryPanel panel)>();
            
            if (powerPerCycle != 0) panels.Add(MachineHelper.PowerPanel(Battery));
            
            foreach (KeyValuePair<string, (int index, GameGridInventory inventory)> slot in itemSlots)
            {
                indexPanels.Add((slot.Value.index, MachineHelper.Panel(Utils.Text("machine_" + slot.Key), slot.Value.inventory, slot.Key)));
            }
            foreach (KeyValuePair<string, (int index, GameSlotInventory inventory)> slot in liquidSlots)
            {
                indexPanels.Add((slot.Value.index, MachineHelper.Panel(Utils.Text("machine_" + slot.Key), slot.Value.inventory, slot.Key)));
            }
            foreach (KeyValuePair<string, (int index, GameSlotInventory inventory)> slot in gasSlots)
            {
                indexPanels.Add((slot.Value.index, MachineHelper.Panel(Utils.Text("machine_" + slot.Key), slot.Value.inventory, slot.Key)));
            }
            
            indexPanels.AddRange(customPanels);
            
            indexPanels.Sort( (a, b) => a.index.CompareTo(b.index));
            for (int i = 0; i < indexPanels.Count; i++)
                panels.Add(indexPanels[i].panel);
            
            return MachineHelper.CreateMachineryWindow(true, panels.ToArray());
        }
        /** 如果你重写了PixelWindow，该函数无效 */
        public RecipeMachine addCustomPanel(int index, MachineryPanel panel)
        {
            customPanels.Add((index, panel));
            return this;
        }
        public RecipeMachine canRepeatUntilBlocked(bool b)
        {
            repeatUntilBlocked = b;
            return this;
        }
        protected GameItem OnCreateItem(string id, string name, string description, string atlas, string sprite)
        {
            GameItem machine = ItemDirectory.CreateEmptyItem(id);
            machine.SetSpriteAndShape(atlas, sprite);
            machine.SetContentWindow(CreateWindow());
            machine.name = name;
            machine.shortDescription = description;
            machine.EnableTag("CONTAINER_TAG");
            
            if (Battery != null)
            {
                MachineryHelper.InitMachinery(machine, powerPerCycle);
                MachineHelper.SetupBatterySlot(Battery, machine);
                machine.EnableTag(MachineryHelper.IS_BATTERY_POWERED_TAG);
            }
            else
            {
                machine.SetGameItemType("MACHINE");
                AudioHelper.InitMetalMachine(machine);
            }
            
            machine.onCycleEndSlotItemFunc = (item, _, __) => Advance(item);
            ModHelper.SetSource(machine, Utils.ModId, Utils.ModName);
            return machine;
        }
        private void Advance(GameItem machine)
        {
            while (RunRecipe(machine) && repeatUntilBlocked) { }
        }
        private bool RunRecipe(GameItem machine)
        {
            getInventory();
            if (Battery != null && (Battery.childItem == null ||
                                    !PowerHelper.CanDrawPowerSource(Battery.childItem,
                                        MachineryHelper.GetMachinePowerUsage(machine)))) return false;
            string activeId = machine.state.GetTag(RecipeTag).GetString();
            if (!string.IsNullOrEmpty(activeId))
            {
                MachineRecipe activeRecipe = machineRecipe.Find(recipe => recipe.id == activeId);
                bool matches = activeRecipe != null && activeRecipe.matchRecipe(itemInventory);
                if (matches)
                {
                    int progress = machine.state.GetTag(ProgressTag).GetInt() + workPerCycle;
                    machine.ModifyTag(ProgressTag, tag => tag.Enable().SetInt(progress), true);
                    if (progress < activeRecipe.workload) return true;
                    if(!activeRecipe.Process(this)) return false;
                }

                machine.ModifyTag(RecipeTag, tag => tag.Enable().SetString(string.Empty), true);
                machine.ModifyTag(ProgressTag, tag => tag.Enable().SetInt(0), true);
                if (matches) return Battery == null || MachineHelper.TryDrawCyclePower(machine, Battery);
            }

            foreach (MachineRecipe recipe in machineRecipe)
            {
                if (!recipe.matchRecipe(itemInventory)) continue;
                if (workPerCycle >= recipe.workload)
                {
                    if (!recipe.Process(this)) continue;
                    return Battery == null || MachineHelper.TryDrawCyclePower(machine, Battery);
                }
                machine.ModifyTag(RecipeTag, tag => tag.Enable().SetString(recipe.id), true);
                machine.ModifyTag(ProgressTag, tag => tag.Enable().SetInt(workPerCycle), true);
                return false;
            }
            
            return false;
        }
    }
}

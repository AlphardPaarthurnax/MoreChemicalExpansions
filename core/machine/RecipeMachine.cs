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
using System.Runtime.CompilerServices;
using HarmonyLib;
using MoreChemicalExpansions.core.chem;
using MoreChemicalExpansions.core.gas;
using MoreChemicalExpansions.core.items;

namespace MoreChemicalExpansions.core.machine
{
    public class RecipeMachine
    {
        private const string RecipeTag = "MCE_MACHINE_RECIPE";
        private const string ProgressTag = "MCE_MACHINE_PROGRESS";

        private static readonly ConditionalWeakTable<GameItem, RecipeMachine> qualityTooltipMachines = new ConditionalWeakTable<GameItem, RecipeMachine>();
        
        private readonly GameSlotInventory Battery;
        private readonly Dictionary<string, (int index, string name, bool isInput, GameGridInventory inventory)> itemSlots = new Dictionary<string, (int index, string name, bool isInput, GameGridInventory inventory)>();
        private readonly Dictionary<string, (int index, string name, bool isInput, GameSlotInventory inventory)> liquidSlots = new Dictionary<string, (int index, string name, bool isInput, GameSlotInventory inventory)>();
        private readonly Dictionary<string, (int index, string name, bool isInput, GameSlotInventory inventory)> gasSlots = new Dictionary<string, (int index, string name, bool isInput, GameSlotInventory inventory)>();
        private readonly List<(int index, MachineryPanel panel)> customPanels = new List<(int index, MachineryPanel panel)>();
        private readonly int powerPerCycle;
        private readonly int workPerCycle;
        private int baseQuality;
        public double baseBaseQuality = 0d;
        protected readonly List<MachineRecipe> machineRecipe = new List<MachineRecipe>();
        protected bool enableBatching = false;
        private string activeRecipeId = string.Empty;
        private int recipeProgress;
        
        private GameGridInventory moduleBay;
        private string moduleBayName;
        private bool efficiencyModuleEnabled = true;
        private bool performanceModuleEnabled = true;
        private bool qualityModuleEnabled = false;
        private Func<int, int, int> efficiencyModuleConverter = (basePower, percent) => basePower - basePower * percent / 100;
        private Func<int, int, int> performanceModuleConverter = (baseWork, percent) => baseWork + baseWork * percent / 100;
        private Func<int, int, int> qualityModuleConverter = (basis, percent) => basis * percent / 100;
        private Func<int, int, int, IEnumerable<string>> efficiencyTooltipFormulas;
        private Func<int, int, int, IEnumerable<string>> performanceTooltipFormulas;
        private (string labelKey, string unit, Func<int, int, int, IEnumerable<string>> formulas) qualityTooltip;
        private bool hasAdvancedUITooltip => qualityTooltip.labelKey != null || efficiencyTooltipFormulas != null || performanceTooltipFormulas != null;
        public GameItem machineItem { get; private set; }

        public RecipeMachine(int powerPerCycle, int workPerCycle, int baseQuality)
        {
            if (powerPerCycle < 0 || workPerCycle <= 0) return;

            this.powerPerCycle = powerPerCycle;
            this.workPerCycle = workPerCycle;
            this.baseQuality = baseQuality;
            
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
        public RecipeMachine addItemSlot(int index, string id, string name, bool isInput, int width, int height)
        {
            if (itemSlots.ContainsKey(id)) return this;
            GameGridInventory itemSlot = new GameGridInventory(width, height);
            
            itemSlot.EnableTag("NO_HOPPER_INVENTORY_TAG");
            itemSlot.slotPriorityFunc = (_, __, ___) => isInput ? 10 : 5;
            itemSlot.mayInventoryAddItemFunc = (item, _) => 
                GeneralHelper.IsItemOwned(item) && 
                (item.parentInventory == null || (!Utils.IsBattery(item) && !Utils.IsModule(item))) && 
                (isInput || (IsPossibleItemOutput(id, item) && (item.parentInventory == null || (!Utils.IsLiquidContainer(item) && !GasStorage.IsContainer(item)))));
            
            itemSlots.Add(id, (index, name, isInput, itemSlot));
            return this;
        }
        public RecipeMachine addLiquidSlot(int index, string id, string name, bool isInput, int width = 4, int height = 4)
        {
            if(liquidSlots.ContainsKey(id)) return this;
            GameSlotInventory liquidSlot = new GameSlotInventory(width, height);
            
            liquidSlot.slotPriorityFunc = (_, __, ___) => isInput ? 30 : 20;
            liquidSlot.mayInventoryAddItemFunc = (item, _) => Utils.CanUseMaterialSlot(item) && Utils.IsLiquidContainer(item);
            
            liquidSlots.Add(id, (index, name, isInput, liquidSlot));
            return this;
        }
        public RecipeMachine addGasSlot(int index, string id, string name, bool isInput, int width = 4, int height = 4)
        {
            if(gasSlots.ContainsKey(id)) return this;
            GameSlotInventory gasSlot = new GameSlotInventory(width, height);
            
            gasSlot.slotPriorityFunc = (_, __, ___) => isInput ? 30 : 20;
            gasSlot.mayInventoryAddItemFunc = (item, _) => Utils.CanUseMaterialSlot(item) && !Utils.IsLiquidContainer(item) && GasStorage.IsContainer(item);
            
            gasSlots.Add(id, (index, name, isInput, gasSlot));
            return this;
        }

        public RecipeMachine addModuleBay(string name, string[] shape, int width = 7)
        {
            if (moduleBay != null) return this;

            moduleBay = new GameGridInventory(shape[0], width);
            moduleBayName = name;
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
        // ---- Module ----
        public RecipeMachine SetEfficiencyModule(bool enabled)
        {
            efficiencyModuleEnabled = enabled;
            return this;
        }
        public RecipeMachine SetPerformanceModule(bool enabled)
        {
            performanceModuleEnabled = enabled;
            return this;
        }
        public RecipeMachine SetQualityModule(bool enabled)
        {
            qualityModuleEnabled = enabled;
            return this;
        }
        public RecipeMachine setEfficiencyTooltip(Func<int, int, int, IEnumerable<string>> formulas)
        {
            efficiencyTooltipFormulas = formulas;
            return this;
        }
        public RecipeMachine setPerformanceTooltip(Func<int, int, int, IEnumerable<string>> formulas)
        {
            performanceTooltipFormulas = formulas;
            return this;
        }
        public RecipeMachine setQualityTooltip(string labelKey, string unit, Func<int, int, int, IEnumerable<string>> formulas = null)
        {
            qualityModuleEnabled = true;
            qualityTooltip = (labelKey, unit, formulas);
            return this;
        }
        public RecipeMachine SetEfficiencyModuleConverter(Func<int, int, int> converter)
        {
            efficiencyModuleConverter = converter;
            return this;
        }
        public RecipeMachine SetPerformanceModuleConverter(Func<int, int, int> converter)
        {
            performanceModuleConverter = converter;
            return this;
        }
        public RecipeMachine SetQualityModuleConverter(Func<int, int, int> converter)
        {
            qualityModuleConverter = converter;
            return this;
        }
        public int GetEffectivePower(GameItem machine)
        {
            if (Battery == null) return 0;
            if (moduleBay == null || !efficiencyModuleEnabled) return powerPerCycle;

            int percent = machine.GetTagReadonly("TOTAL_PERCENTAGE_POWER_BONUS_INT").GetInt();
            return Math.Max(1, efficiencyModuleConverter(powerPerCycle, percent));
        }
        public int GetEffectiveWork(GameItem machine)
        {
            if (moduleBay == null || !performanceModuleEnabled) return workPerCycle;

            int percent = machine.GetTagReadonly("TOTAL_PERCENTAGE_PERFORMANCE_BONUS_INT").GetInt();
            return Math.Max(1, performanceModuleConverter(workPerCycle, percent));
        }
        public int GetEffectiveQuality(GameItem machine)
        {
            if (moduleBay == null || !qualityModuleEnabled)
                return 0;

            int percent = machine.GetTagReadonly("TOTAL_PERCENTAGE_QUALITY_BONUS_INT").GetInt();
            return qualityModuleConverter(baseQuality, percent);
        }
        private static int SyncModulePercent(GameItem machine, string tagName, bool enabled)
        {
            int percent = machine.GetTagReadonly(tagName).GetInt();
            if (enabled) return percent;

            if (percent != 0)
                machine.ModifyTag(tagName, tag => tag.Enable().SetInt(0), true);

            return 0;
        }
        private void RefreshModuleDisplay(GameItem machine)
        {
            int efficiency = SyncModulePercent(machine, "TOTAL_PERCENTAGE_POWER_BONUS_INT", Battery != null && efficiencyModuleEnabled);
            int performance = SyncModulePercent(machine, "TOTAL_PERCENTAGE_PERFORMANCE_BONUS_INT", performanceModuleEnabled);
            int quality = SyncModulePercent(machine, "TOTAL_PERCENTAGE_QUALITY_BONUS_INT", qualityModuleEnabled);

            machine.ModifyTag("IS_RECEIVING_BONUS_FROM_MODULE_BOOL", tag => tag.Enable().SetBool(efficiency != 0 || performance != 0 || quality != 0), true);

            if (Battery != null)
            {
                int power = GetEffectivePower(machine);
                if (MachineryHelper.GetMachinePowerUsage(machine) != power) machine.ModifyTag("machinery_drawn_power", tag => tag.Enable().SetInt(power), true);
            }

            machine.SetEnableDisableTag("PROGRESS_TYPE_MACHINE_TAG", performanceModuleEnabled);
            if (performanceModuleEnabled)
            {
                int work = GetEffectiveWork(machine);
                machine.ModifyTag("BASE_PROCESSING_SPEED_TAG", tag => tag.Enable().SetInt(workPerCycle), true);
                machine.ModifyTag("CURRENT_PROCESSING_SPEED_TAG", tag => tag.Enable().SetInt(work), true);
            }
            
            if (hasAdvancedUITooltip && advancedQualityUi.HasValue)
                advancedQualityUi.Value.invalidate(machine);
        }
        protected Dictionary<string, Dictionary<int, int>> itemInventory = new Dictionary<string, Dictionary<int, int>>();
        public void getInventory()
        {
            foreach (KeyValuePair<string, (int index, string name, bool isInput,  GameGridInventory inventory)> slot in itemSlots)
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
            foreach (KeyValuePair<string, (int index, string name, bool isInput,  GameSlotInventory inventory)> slot in liquidSlots)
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
            foreach (KeyValuePair<string, (int index, string name, bool isInput,  GameSlotInventory inventory)> slot in gasSlots)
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
            
            if (powerPerCycle != 0)
            {
                panels.Add(MachineHelper.PowerPanel(Battery));
            }
            else if (moduleBay != null)
            {
                GameSlotInventory placeholder = new GameSlotInventory();
                placeholder.mayInventoryAddItemFunc = (_, __) => false;
                panels.Add(MachineHelper.Panel(string.Empty, placeholder, "placeholder").SetHidden(true));
            }
            
            if (moduleBay != null)
                panels.Add(MachineHelper.Panel(moduleBayName, moduleBay, "module"));
            
            foreach (KeyValuePair<string, (int index, string name, bool isInput, GameGridInventory inventory)> slot in itemSlots)
            {
                indexPanels.Add((slot.Value.index, MachineHelper.Panel(slot.Value.name, slot.Value.inventory, slot.Key)));
            }
            foreach (KeyValuePair<string, (int index, string name, bool isInput, GameSlotInventory inventory)> slot in liquidSlots)
            {
                indexPanels.Add((slot.Value.index, MachineHelper.Panel(slot.Value.name, slot.Value.inventory, slot.Key)));
            }
            foreach (KeyValuePair<string, (int index, string name, bool isInput, GameSlotInventory inventory)> slot in gasSlots)
            {
                indexPanels.Add((slot.Value.index, MachineHelper.Panel(slot.Value.name, slot.Value.inventory, slot.Key)));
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
        public RecipeMachine EnableBatching(bool b)
        {
            enableBatching = b;
            return this;
        }
        private bool IsPossibleItemOutput(string slotId, GameItem item)
        {
            if (item.identifier == null) return false;

            int index = ItemRegistry.getIndexfromItemId(item.identifier);
            if (index < 0) return false;

            int uid = ItemRegistry.getUIDfromID(index);
            return machineRecipe.Any(recipe => recipe.CanOutputItem(slotId, uid));
        }
        protected virtual GameItem OnCreateItem(string id, string name, string description, string atlas, string sprite)
        {
            machineItem = ItemDirectory.CreateEmptyItem(id);
            machineItem.SetSpriteAndShape(atlas, sprite);
            machineItem.SetContentWindow(CreateWindow());
            machineItem.name = name;
            machineItem.shortDescription = description;
            machineItem.EnableTag("CONTAINER_TAG");
            
            if (Battery != null)
            {
                MachineryHelper.InitMachinery(machineItem, powerPerCycle);
                MachineHelper.SetupBatterySlot(Battery, machineItem);
                machineItem.EnableTag(MachineryHelper.IS_BATTERY_POWERED_TAG);
            }
            else
            {
                machineItem.SetGameItemType("MACHINE");
                AudioHelper.InitMetalMachine(machineItem);
            }
            
            if (moduleBay != null)
            {
                MachineHelper.SetupModuleBay(moduleBay, machineItem, () => RefreshModuleDisplay(machineItem));
                machineItem.EnableTag("STANDARD_MACHINE_TAG");
                RefreshModuleDisplay(machineItem);
            }
            
            hMachineSaveHook.Register(machineItem, _Save);
            machineItem.onLoaded += _Load;
            
            machineItem.onCycleEndSlotItemFunc = (item, _, __) => Advance(item);
            ModHelper.SetSource(machineItem, Utils.ModId, Utils.ModName);
            
            if (hasAdvancedUITooltip || itemSlots.Count != 0 || liquidSlots.Count != 0 || gasSlots.Count != 0) 
                qualityTooltipMachines.Add(machineItem, this);
            
            return machineItem;
        }
        // ---- 存读档 ----
        private void _Save()
        {
            TagSystem state = machineItem.state;
            bool active = !string.IsNullOrEmpty(activeRecipeId);
            state.GetTag(RecipeTag).SetEnabled(active).SetString(activeRecipeId);
            state.GetTag(ProgressTag).SetEnabled(active).SetInt(recipeProgress);
            Save();
        }
        private void _Load(GameItem item)
        {
            TagSystem state = item.state;
            activeRecipeId = state.GetTag(RecipeTag).GetString() ?? string.Empty;
            recipeProgress = state.GetTag(ProgressTag).GetInt();

            if (moduleBay != null)
            {
                ModuleEffectHelper.ComputeAllModuleTempStat(moduleBay.childItems);
                ModuleHelper.ComputeModuleEffect(moduleBay.childItems, item);
                RefreshModuleDisplay(item);
            }
            
            Load(item);
        }
        protected virtual void Save() { }
        protected virtual void Load(GameItem item) { }
        private void Advance(GameItem machine)
        {
            while (RunRecipe(machine) && enableBatching) { }
        }
        private bool RunRecipe(GameItem machine)
        {
            getInventory();

            int effectivePower = GetEffectivePower(machine);
            int effectiveWork = GetEffectiveWork(machine);
            GameItem battery = Battery?.childItem;

            if (Battery != null && (battery == null || !PowerHelper.CanDrawPowerSource(battery, effectivePower)))
                return false;
            // 继续当前配方
            if (!string.IsNullOrEmpty(activeRecipeId))
            {
                MachineRecipe activeRecipe = machineRecipe.Find(recipe => recipe.id == activeRecipeId);
                bool matches = activeRecipe != null && activeRecipe.matchRecipe(itemInventory);

                if (matches)
                {
                    recipeProgress += effectiveWork;
                    if (recipeProgress < activeRecipe.workload)
                        return true;
                    if (!activeRecipe.Process(this))
                        return false;
                }

                activeRecipeId = string.Empty;
                recipeProgress = 0;
                
                if (matches) return Battery == null || PowerHelper.DrawPowerSource(battery, effectivePower);
            }
            // 匹配新配方
            foreach (MachineRecipe recipe in machineRecipe)
            {
                if (!recipe.matchRecipe(itemInventory))
                    continue;

                if (effectiveWork >= recipe.workload)
                {
                    if (!recipe.Process(this))
                        continue;

                    return Battery == null || PowerHelper.DrawPowerSource(battery, effectivePower);
                }
                activeRecipeId = recipe.id;
                recipeProgress = effectiveWork;
                return true;
            }
            return false;
        }
        
        // ---- AdvancedUI ----
        private static readonly Harmony advancedQualityHarmony = new Harmony(Utils.ModId + ".machine-quality-tooltip");
        private static (MethodInfo read, MethodInfo postfix, MethodInfo row, FieldInfo bonuses, FieldInfo id, FieldInfo formulas, Action<GameItem> invalidate)? advancedQualityUi;
        private static (MethodInfo read, MethodInfo postfix, MethodInfo inventory, MethodInfo slot, FieldInfo contents, FieldInfo entryId)? advancedSlotsUi;
        
        internal static void RegisterAdvancedUITooltip()
        {
            LoadedMod Lmod = ModLoader.Mods.Find(mod => mod.IsEnabled && mod.Manifest?.ID == "tinyblack.advancedui.prototype");
            if (Lmod?.Assembly == null) return;

            RegisterAdvancedUIMod();
            RegisterAdvancedUISlots();
        }
        internal static void UnregisterAdvancedUIQualityTooltip()
        {
            if (advancedQualityUi.HasValue)
            {
                advancedQualityHarmony.Unpatch(advancedQualityUi.Value.read, advancedQualityUi.Value.postfix);
                advancedQualityUi = null;
            }
            if (advancedSlotsUi.HasValue)
            {
                advancedQualityHarmony.Unpatch(advancedSlotsUi.Value.read, advancedSlotsUi.Value.postfix);
                advancedSlotsUi = null;
            }
        }
        /** 模组 */
        private static void RegisterAdvancedUIMod()
        {
            if (advancedQualityUi.HasValue) return;

            Type itemDataType = AccessTools.TypeByName("AdvancedUI.Prototype.ItemData");
            if (itemDataType == null) return;

            MethodInfo read = AccessTools.Method("AdvancedUI.Prototype.NativeDetails:Read", new[] { typeof(GameItem), itemDataType });
            MethodInfo row = AccessTools.Method("AdvancedUI.Prototype.BonusRows:Row", new[]
            {
                typeof(string), typeof(string), typeof(int),
                typeof(double), typeof(double), typeof(string), typeof(string)
            });

            FieldInfo bonuses = AccessTools.Field("AdvancedUI.Prototype.ItemData:bonuses");
            FieldInfo formulas = AccessTools.Field("AdvancedUI.Prototype.Entry:formulas");
            FieldInfo id = AccessTools.Field("AdvancedUI.Prototype.Entry:id");
            MethodInfo invalidate = AccessTools.Method("AdvancedUI.Api.AUIProperties:Invalidate", new[] { typeof(GameItem) });

            if (read == null || row == null || bonuses == null || formulas == null || id == null || invalidate == null) return;

            MethodInfo postfix = AccessTools.Method(typeof(RecipeMachine), nameof(AppendAdvancedUIQuality));
            Action<GameItem> invalidateItem = (Action<GameItem>)invalidate.CreateDelegate(typeof(Action<GameItem>));

            advancedQualityHarmony.Patch(read, postfix: new HarmonyMethod(postfix));
            advancedQualityUi = (read, postfix, row, bonuses, id, formulas, invalidateItem);
        }
        /** 槽 */
        private static void RegisterAdvancedUISlots()
        {
            if (advancedSlotsUi.HasValue) return;

            Type itemData = AccessTools.TypeByName("AdvancedUI.Prototype.ItemData");
            if (itemData == null) return;

            MethodInfo read = AccessTools.Method("AdvancedUI.Prototype.NativeDetails:ReadProcessSlots", new[] { typeof(GameItem), itemData, typeof(bool) });
            MethodInfo inventory = AccessTools.Method("AdvancedUI.Prototype.NativeDetails:Inventory", new[] { itemData, typeof(GameInventory), typeof(string), typeof(bool) });
            MethodInfo slot = AccessTools.Method("AdvancedUI.Prototype.NativeDetails:Slot", new[] { itemData, typeof(GameItem), typeof(string), typeof(bool), typeof(double) });

            FieldInfo contents = AccessTools.Field("AdvancedUI.Prototype.ItemData:contents");
            FieldInfo entryId = AccessTools.Field("AdvancedUI.Prototype.Entry:id");

            if (read == null || inventory == null || slot == null || contents == null || entryId == null) return;

            MethodInfo postfix = AccessTools.Method(typeof(RecipeMachine), nameof(AppendAdvancedUISlots));
            advancedQualityHarmony.Patch(read, postfix: new HarmonyMethod(postfix));
            advancedSlotsUi = (read, postfix, inventory, slot, contents, entryId);
        }
        
        /** 实际取值 */
        private static void AppendAdvancedUIQuality(GameItem __0, object __1)
        {
            // 获取 RecipeMachine
            if (!advancedQualityUi.HasValue || __0 == null || !qualityTooltipMachines.TryGetValue(__0, out RecipeMachine owner))
                return;

            if (owner.moduleBay == null)
                return;

            IList bonuses = (IList)advancedQualityUi.Value.bonuses.GetValue(__1);
            
            // 清理 AdvancedUI 自动补全的模块加成条目
            for (int i = bonuses.Count - 1; i >= 0; i--)
            {
                string entryId = (string)advancedQualityUi.Value.id.GetValue(bonuses[i]);
                if (entryId == "machine-energy" && (owner.Battery == null || !owner.efficiencyModuleEnabled))
                {
                    bonuses.RemoveAt(i);
                }
                if ((entryId == "machine-speed" || entryId == "machine-performance") && !owner.performanceModuleEnabled)
                {
                    bonuses.RemoveAt(i);
                }
                if (entryId == "machine-quality" && (!owner.qualityModuleEnabled || owner.qualityTooltip.labelKey != null))
                {
                    bonuses.RemoveAt(i);
                }
            }
            
            // 写条目
            if (owner.qualityModuleEnabled && owner.qualityTooltip.labelKey != null && bonuses.Cast<object>().All(entry => (string)advancedQualityUi.Value.id.GetValue(entry) != Utils.ModId + ".machine-quality"))
            {
                int qualityPercent = __0.GetTagReadonly("TOTAL_PERCENTAGE_QUALITY_BONUS_INT").GetInt();

                bonuses.Add(advancedQualityUi.Value.row.Invoke(null, new object[]
                {
                    Utils.ModId + ".machine-quality",
                    "质量",
                    qualityPercent,
                    (double)owner.GetEffectiveQuality(__0),
                    owner.baseBaseQuality,
                    owner.qualityTooltip.unit,
                    Utils.Text(owner.qualityTooltip.labelKey)
                }));
            }

            // 写提示
            if (owner.Battery != null && owner.efficiencyModuleEnabled && owner.efficiencyTooltipFormulas != null)
            {
                int efficiencyPercent = __0.GetTagReadonly("TOTAL_PERCENTAGE_POWER_BONUS_INT").GetInt();
                ReplaceBonusFormulas(bonuses, "machine-energy", owner.efficiencyTooltipFormulas(owner.powerPerCycle, efficiencyPercent, owner.GetEffectivePower(__0)));
            }
            if (owner.performanceModuleEnabled && owner.performanceTooltipFormulas != null)
            {
                int performancePercent = __0.GetTagReadonly("TOTAL_PERCENTAGE_PERFORMANCE_BONUS_INT").GetInt();
                ReplaceBonusFormulas(bonuses, "machine-speed", owner.performanceTooltipFormulas(owner.workPerCycle, performancePercent, owner.GetEffectiveWork(__0)));
            }
            if (owner.qualityModuleEnabled && owner.qualityTooltip.labelKey != null)
            {
                int qualityPercent = __0.GetTagReadonly("TOTAL_PERCENTAGE_QUALITY_BONUS_INT").GetInt();
                ReplaceBonusFormulas(bonuses, Utils.ModId + ".machine-quality", owner.qualityTooltip.formulas?.Invoke(owner.baseQuality, qualityPercent, owner.GetEffectiveQuality(__0)));
            }
        }
        private static void AppendAdvancedUISlots(GameItem __0, object __1, bool __2)
        {
            if (!advancedSlotsUi.HasValue || __0 == null || !qualityTooltipMachines.TryGetValue(__0, out RecipeMachine owner)) 
                return;

            (MethodInfo read, MethodInfo postfix, MethodInfo inventory, MethodInfo slot, FieldInfo contents, FieldInfo entryId) ui = advancedSlotsUi.Value;
            IList contents = (IList)ui.contents.GetValue(__1);
            List<(int index, string id, string name, GameInventory inventory, bool isGas)> slots = new List<(int index, string id, string name, GameInventory inventory, bool isGas)>();

            foreach (KeyValuePair<string, (int index, string name, bool isInput, GameGridInventory inventory)> slot in owner.itemSlots)
                slots.Add((slot.Value.index, slot.Key, slot.Value.name, slot.Value.inventory, false));
            
            foreach (KeyValuePair<string, (int index, string name, bool isInput, GameSlotInventory inventory)> slot in owner.liquidSlots)
                slots.Add((slot.Value.index, slot.Key, slot.Value.name, slot.Value.inventory, false));

            foreach (KeyValuePair<string, (int index, string name, bool isInput, GameSlotInventory inventory)> slot in owner.gasSlots)
                slots.Add((slot.Value.index, slot.Key, slot.Value.name, slot.Value.inventory, true));

            slots.Sort((left, right) => left.index.CompareTo(right.index));

            foreach ((int index, string id, string name, GameInventory inventory, bool isGas) slot in slots)
            {
                string entryId = Utils.ModId + ".machine-slot." + slot.id;
                int firstNewEntry = contents.Count;

                if (slot.inventory is GameSlotInventory singleSlot)
                {
                    GameItem child = singleSlot.childItem;

                    if (slot.isGas && AdvancedUIGasTooltip.TryAppendMachineSlot(child, __1, entryId, slot.name))
                    {
                        continue;
                    }

                    ui.slot.Invoke(null, new[] { __1, child, slot.name, __2, 0d });
                }
                else
                {
                    ui.inventory.Invoke(null, new[] { __1, slot.inventory, slot.name, __2 });
                }

                if (contents.Count > firstNewEntry)
                    ui.entryId.SetValue(contents[firstNewEntry], entryId);
            }
        }
        private static void ReplaceBonusFormulas(IList bonuses, string entryId, IEnumerable<string> lines)
        {
            if (lines == null)
                return;

            foreach (object entry in bonuses)
            {
                if ((string)advancedQualityUi.Value.id.GetValue(entry) != entryId)
                    continue;

                advancedQualityUi.Value.formulas.SetValue(entry, new List<string>(lines));
                return;
            }
        }
    }
}

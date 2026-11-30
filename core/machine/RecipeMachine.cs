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
        private readonly Dictionary<string, (int index,GameGridInventory inventory)> itemSlots = new Dictionary<string, (int index,GameGridInventory inventory)>();
        private readonly Dictionary<string, (int index,GameSlotInventory inventory)> liquidSlots = new Dictionary<string, (int index,GameSlotInventory inventory)>();
        private readonly Dictionary<string, (int index,GameSlotInventory inventory)> gasSlots = new Dictionary<string, (int index,GameSlotInventory inventory)>();
        private readonly List<(int index, MachineryPanel panel)> customPanels = new List<(int index, MachineryPanel panel)>();
        private readonly int powerPerCycle;
        private readonly int workPerCycle;
        private int baseQuality;
        private readonly List<MachineRecipe> machineRecipe = new List<MachineRecipe>();
        private bool repeatUntilBlocked = false;
        
        private GameGridInventory moduleBay;
        private bool efficiencyModuleEnabled = true;
        private bool performanceModuleEnabled = true;
        private bool qualityModuleEnabled = false;
        private Func<int, int, int> efficiencyModuleConverter = (basePower, percent) => basePower - basePower * percent / 100;
        private Func<int, int, int> performanceModuleConverter = (baseWork, percent) => baseWork + baseWork * percent / 100;
        private Func<int, int, int> qualityModuleConverter = (baseQuality, percent) => baseQuality;
        private Func<int, int, int, IEnumerable<string>> efficiencyTooltipFormulas;
        private Func<int, int, int, IEnumerable<string>> performanceTooltipFormulas;
        private (string labelKey, string unit, Func<int, int, int, IEnumerable<string>> formulas) qualityTooltip;
        private bool hasAdvancedUITooltip => qualityTooltip.labelKey != null || efficiencyTooltipFormulas != null || performanceTooltipFormulas != null;
                                                                                                                                                                 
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

        public RecipeMachine addModuleBay(string[] shape, int levels, int width = 7)
        {
            if (moduleBay != null) return this;

            if (shape == null || levels < 0 || levels >= shape.Length)
                throw new System.ArgumentException("错误的输入值", nameof(shape));

            moduleBay = new GameGridInventory(shape[0], width);
            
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
        private int GetEffectivePower(GameItem machine)
        {
            if (Battery == null) return 0;
            if (moduleBay == null || !efficiencyModuleEnabled) return powerPerCycle;

            int percent = machine.GetTagReadonly("TOTAL_PERCENTAGE_POWER_BONUS_INT").GetInt();
            return Math.Max(1, efficiencyModuleConverter(powerPerCycle, percent));
        }
        private int GetEffectiveWork(GameItem machine)
        {
            if (moduleBay == null || !performanceModuleEnabled) return workPerCycle;

            int percent = machine.GetTagReadonly("TOTAL_PERCENTAGE_PERFORMANCE_BONUS_INT").GetInt();
            return Math.Max(1, performanceModuleConverter(workPerCycle, percent));
        }
        private int GetEffectiveQuality(GameItem machine)
        {
            if (moduleBay == null || !qualityModuleEnabled) return baseQuality;

            int percent = machine.GetTagReadonly("TOTAL_PERCENTAGE_QUALITY_BONUS_INT").GetInt();
            return Math.Max(1, qualityModuleConverter(baseQuality, percent));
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
                panels.Add(MachineHelper.Panel(Utils.Text("machine_module"), moduleBay, "module"));
            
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
            
            if (moduleBay != null)
            {
                MachineHelper.SetupModuleBay(
                    moduleBay, machine, () => RefreshModuleDisplay(machine));

                machine.EnableTag("STANDARD_MACHINE_TAG");
                machine.onLoaded += loaded =>
                {
                    ModuleEffectHelper.ComputeAllModuleTempStat(moduleBay.childItems);
                    ModuleHelper.ComputeModuleEffect(moduleBay.childItems, loaded);
                    RefreshModuleDisplay(loaded);
                };

                RefreshModuleDisplay(machine);
            }
            
            machine.onCycleEndSlotItemFunc = (item, _, __) => Advance(item);
            ModHelper.SetSource(machine, Utils.ModId, Utils.ModName);
            
            if (hasAdvancedUITooltip) qualityTooltipMachines.Add(machine, this);
            return machine;
        }
        private void Advance(GameItem machine)
        {
            while (RunRecipe(machine) && repeatUntilBlocked) { }
        }
        private bool RunRecipe(GameItem machine)
        {
            getInventory();
            
            int effectivePower = GetEffectivePower(machine);
            int effectiveWork = GetEffectiveWork(machine);
            int EffectiveQuality = GetEffectiveQuality(machine);
            
            GameItem battery = Battery?.childItem;
            if (Battery != null && (battery == null || !PowerHelper.CanDrawPowerSource(battery, effectivePower)))
                return false;
            
            string activeId = machine.state.GetTag(RecipeTag).GetString();
            if (!string.IsNullOrEmpty(activeId))
            {
                MachineRecipe activeRecipe = machineRecipe.Find(recipe => recipe.id == activeId);
                bool matches = activeRecipe != null && activeRecipe.matchRecipe(itemInventory);
                if (matches)
                {
                    int progress = machine.state.GetTag(ProgressTag).GetInt() + effectiveWork;
                    machine.ModifyTag(ProgressTag, tag => tag.Enable().SetInt(progress), true);
                    if (progress < activeRecipe.workload) return true;
                    if(!activeRecipe.Process(this)) return false;
                }

                machine.ModifyTag(RecipeTag, tag => tag.Enable().SetString(string.Empty), true);
                machine.ModifyTag(ProgressTag, tag => tag.Enable().SetInt(0), true);
                if (matches) return Battery == null || PowerHelper.DrawPowerSource(battery, effectivePower);
            }

            foreach (MachineRecipe recipe in machineRecipe)
            {
                if (!recipe.matchRecipe(itemInventory)) continue;
                if (effectiveWork >= recipe.workload)
                {
                    if (!recipe.Process(this)) continue;
                    return Battery == null || PowerHelper.DrawPowerSource(battery, effectivePower);
                }
                machine.ModifyTag(RecipeTag, tag => tag.Enable().SetString(recipe.id), true);
                machine.ModifyTag(ProgressTag, tag => tag.Enable().SetInt(effectiveWork), true);
                return true;
            }
            
            return false;
        }
        
        // ---- AdvancedUI ----
        private static readonly Harmony advancedQualityHarmony = new Harmony(Utils.ModId + ".machine-quality-tooltip");
        private static (MethodInfo read, MethodInfo postfix, MethodInfo row, FieldInfo bonuses, FieldInfo id, FieldInfo formulas, Action<GameItem> invalidate)? advancedQualityUi;
        internal static void RegisterAdvancedUIQualityTooltip()
        {
            // 找到AdvancedUi取得类型
            if (advancedQualityUi.HasValue) return;

            LoadedMod Lmod = ModLoader.Mods.Find(mod => mod.IsEnabled && mod.Manifest?.ID == "tinyblack.advancedui.prototype");

            if (Lmod?.Assembly == null) return;

            Assembly assembly = Lmod.Assembly;
            Type captureType = assembly.GetType("AdvancedUI.Prototype.Capture");
            Type readType = assembly.GetType("AdvancedUI.Prototype.NativeDetails");
            Type rowsType = assembly.GetType("AdvancedUI.Prototype.BonusRows");
            Type apiType = assembly.GetType("AdvancedUI.Api.AUIProperties");
            
            if (captureType == null || readType == null || rowsType == null || apiType == null) return;
            // chapter 1

            Type itemDataType = AccessTools.Method(captureType, "ReadItem")?.ReturnType;
            if (itemDataType == null) return;
            // chapter 2

            MethodInfo read = AccessTools.Method(readType, "Read", new[] { typeof(GameItem), itemDataType });

            MethodInfo row = AccessTools.Method(rowsType, "Row", new[]
            {
                typeof(string), typeof(string), typeof(int),
                typeof(double), typeof(double), typeof(string), typeof(string)
            });

            FieldInfo bonuses = AccessTools.Field(itemDataType, "bonuses");
            FieldInfo formulas = row == null ? null : AccessTools.Field(row.ReturnType, "formulas");
            FieldInfo id = row == null ? null : AccessTools.Field(row.ReturnType, "id");

            MethodInfo invalidate = AccessTools.Method(apiType, "Invalidate", new[] { typeof(GameItem) });

            if (read == null || row == null || bonuses == null || formulas == null || id == null || invalidate == null) return;
            // chapter 3

            MethodInfo postfix = AccessTools.Method(typeof(RecipeMachine), nameof(AppendAdvancedUIQuality));

            Action<GameItem> invalidateItem = (Action<GameItem>)invalidate.CreateDelegate(typeof(Action<GameItem>));

            advancedQualityHarmony.Patch(read, postfix: new HarmonyMethod(postfix));
            advancedQualityUi = (read, postfix, row, bonuses, id, formulas, invalidateItem);
            // chapter 4
        }

        internal static void UnregisterAdvancedUIQualityTooltip()
        {
            if (!advancedQualityUi.HasValue) return;

            advancedQualityHarmony.Unpatch(advancedQualityUi.Value.read, advancedQualityUi.Value.postfix);

            advancedQualityUi = null;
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
                    (double)owner.baseQuality,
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

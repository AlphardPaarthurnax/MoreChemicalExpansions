using System;
using System.Collections.Generic;
using System.Globalization;
using MoreChemicalExpansions.core;
using MoreChemicalExpansions.core.chem;
using MoreChemicalExpansions.core.data;
using MoreChemicalExpansions.core.machine;
using MoreChemicalExpansions.core.ui;
using UnityEngine;
using UnityEngine.EventSystems;
using Light = MoreChemicalExpansions.core.ui.Light;

namespace MoreChemicalExpansions.main.machines
{
    public sealed class PyrolyzingFurnace : RealTimeRecipeMachine
    {
        private const double AMBIENT_TEMPERATURE = ChemicalHelper.AMBIENT_TEMPERATURE;
        private const double HEATING_PER_SECOND = 40d;
        private const double FURNACE_HEAT_CAPACITY = 12d;
        private const double FEED_HEAT_CAPACITY = 4d;
        private const double HEAT_CONDUCTANCE = 0.5d;
        private const string FURNACE_TEMP_TAG = "MCE_PYROLYZING_FURNACE_TEMP";
        private const string FEED_TEMP_TAG = "MCE_PYROLYZING_FEED_TEMP";
        private const string TARGET_TEMP_TAG = "MCE_PYROLYZING_TARGET_TEMP";
        private const string RUN_TAG = "MCE_PYROLYZING_RUN";
        private const string LOCK_TAG = "MCE_PYROLYZING_LOCK";

        private static readonly System.Random CoolingRandom = new System.Random();
        private readonly double coolingVariation = (CoolingRandom.NextDouble() - 0.5d) * 0.04d;

        private double furnaceTemperature = AMBIENT_TEMPERATURE;
        private double? feedTemperature;
        private long previousSolidUnits;
        private bool chartOpen;
        
        private readonly RingBuffer<(double furnace, double? feed)> temperatureHistory = new RingBuffer<(double furnace, double? feed)>(31);
        
        private readonly LineChart temperatureChart;
        
        private readonly NumberText targetReadout = new NumberText(3, 10, false, 0d, 1);
        private readonly NumberText furnaceReadout = new NumberText(3, 10, false, 0d, 1);
        private readonly NumberText feedReadout = new NumberText(3, 10, false, 0d, 1);
        
        private readonly KnobGroup targetKnobs;
        private double TargetTemperature => targetKnobs.Value;
        
        private readonly Light runningLight;
        private readonly Light lockedLight;
        private readonly ToggleButton runSwitch;
        private readonly ToggleButton lockSwitch;
        
        private PyrolyzingFurnace() : base(0)
        {
            temperatureChart = new LineChart(128, 64, 4).SetXAxis(Axis.Fixed(-30, 0, 10, 1, "s"));
            temperatureChart.SetYAxis(Axis.DynamicWithFixedStep(0d, temperatureChart.GetHighestY, 100d, 1, "℃", "F1", 8));
            
            GridPixelElement l1 = new GridPixelElement(1, 3);
            l1.AttachPos(new MachineryStack(true, -3).SetAlign(MachineryStack.Align.Start)
                    .Add(new MachineryText(Utils.Text("mce.pyrolyzing_furnace.target_temperature")).SetMinHeight(6).SetFillWidth(false))
                    .Add(targetReadout.Element.SetFillWidth(false)), 0, 0);
            l1.AttachPos(new MachineryStack(true, -3).SetAlign(MachineryStack.Align.Start)
                    .Add(new MachineryText(Utils.Text("mce.pyrolyzing_furnace.furnace_temperature")).SetMinHeight(6).SetFillWidth(false))
                    .Add(furnaceReadout.Element.SetFillWidth(false)), 0, 1);
            l1.AttachPos(new MachineryStack(true, -3).SetAlign(MachineryStack.Align.Start)
                    .Add(new MachineryText(Utils.Text("mce.pyrolyzing_furnace.feed_temperature")).SetMinHeight(6).SetFillWidth(false))
                    .Add(feedReadout.Element.SetFillWidth(false)), 0, 2);
            
            targetKnobs = new KnobGroup(Resources.Knob10Frame, 0d, 900d);
            targetReadout.SetValue(TargetTemperature);

            Line targetLine = new Line(new Color32(63, 169, 245, 255), dashed: true);
            PCHIPLine furnaceLine = new PCHIPLine(new Color32(255, 90, 54, 255));
            PCHIPLine feedLine = new PCHIPLine(new Color32(61, 220, 132, 255));
            
            temperatureChart.AddLine((xMin, xMax) => {
                    double target = TargetTemperature;
                    return new (double x, double? y)[] { (xMin, target), (xMax, target) };
                }, targetLine.Draw);
            temperatureChart.AddLine((_, xMax) => GetTemperatureHistory(xMax, false), furnaceLine.Draw);
            temperatureChart.AddLine((_, xMax) => GetTemperatureHistory(xMax, true), feedLine.Draw);

            targetKnobs.ValueChanged += value =>
            {
                targetReadout.SetValue(value);
                temperatureChart.dirty = true;
                temperatureChart.Refresh();
            };

            runningLight = new Light(Resources.shilka_lightOff, Resources.shilka_lightOn);
            lockedLight = new Light(Resources.shilka_lightOff, Resources.shilka_lightOn);
            runSwitch = new ToggleButton(Resources.shilka_buttonOff, Resources.shilka_buttonOn);
            lockSwitch = new ToggleButton(Resources.shilka_buttonOff, Resources.shilka_buttonOn);
                
            runSwitch.Toggled += OnRunToggled;
            lockSwitch.Toggled += OnLockToggled;

            GridPixelElement l3 = new GridPixelElement(2, 4, true).SetSpacing(2, 2);
            l3.AttachPos(runningLight.Element, 0, 0);
            l3.AttachPos(lockedLight.Element, 1, 0);
            l3.AttachPos(new MachineryText(Utils.Text("mce.pyrolyzing_furnace.running"), 8), 0, 1);
            l3.AttachPos(new MachineryText(Utils.Text("mce.pyrolyzing_furnace.locked"), 8), 1, 1);
            l3.AttachPos(runSwitch.Element, 0, 2);
            l3.AttachPos(lockSwitch.Element, 1, 2);
            l3.AttachPos(new MachineryText(Utils.Text("mce.pyrolyzing_furnace.run_switch"), 8), 0, 3);
            l3.AttachPos(new MachineryText(Utils.Text("mce.pyrolyzing_furnace.lock_switch"), 8), 1, 3);
            
            GridPixelElement controlLayout = new GridPixelElement(4, 1,true).SetSpacing(2, 2);
            controlLayout.AttachPos(temperatureChart.Element, 0, 0);
            controlLayout.AttachPos(l1, 1, 0);
            controlLayout.AttachPos(targetKnobs.Element, 2, 0);
            controlLayout.AttachPos(l3, 3, 0);

            this.addItemSlot(1, "item_input", Utils.Text("mce.pyrolyzing_furnace.item_input"), true, 4, 4)
                .addLiquidSlot(2, "liquid_input", Utils.Text("mce.pyrolyzing_furnace.liquid_input"), true, 2, 4)
                .addCustomPanel(3,
                    MachineHelper.Panel(Utils.Text("mce.pyrolyzing_furnace.control"), controlLayout, "control"))
                .addItemSlot(4, "item_output", Utils.Text("mce.pyrolyzing_furnace.item_output"), false, 4, 4)
                .addLiquidSlot(5, "liquid_output", Utils.Text("mce.pyrolyzing_furnace.liquid_output"), false, 2, 4)
                .addGasSlot(6, "gas_output", Utils.Text("mce.pyrolyzing_furnace.gas_output"), false, 2, 4)
                .SetEfficiencyModule(false)
                .SetPerformanceModule(false)
                .SetQualityModule(false)
                .RegisterRecipes(pyrolyzePolyolefin);
            
            BindFeedSlots();
            furnaceReadout.SetValue(furnaceTemperature);
            temperatureHistory.Add((furnaceTemperature, feedTemperature));
        }
        internal static GameItem Create()
        {
            PyrolyzingFurnace pyrolyzingFurnace = new PyrolyzingFurnace();
            GameItem item = pyrolyzingFurnace.OnCreateItem("MCE_PyrolyzingFurnace", Utils.Text("mce.pyrolyzing_furnace.name"), 
                    Utils.Text("mce.pyrolyzing_furnace.description"), "Items/items_tool2", "furnace")
                .SetSpriteAndShapeFromMod(Utils.ModId, "pyrolyzing_furnace")
                .SetShape(new GridShapeBuilder().SetDataFill(4, 2).Build())
                .SetValue(350);

            item.contentWindow.openCallback += () =>
            {
                pyrolyzingFurnace.chartOpen = true;
                pyrolyzingFurnace.temperatureChart.Refresh();
            };

            item.contentWindow.closeCallback += () => pyrolyzingFurnace.chartOpen = false;
            
            return item;
        }
        private IEnumerable<(double x, double? y)> GetTemperatureHistory(double xMax, bool feed)
        {
            int count = temperatureHistory.Count;
            for (int i = 0; i < count; i++)
            {
                (double furnace, double? material) = temperatureHistory[i];
                yield return (xMax + i - (count - 1), feed ? material : furnace);
            }
        }
        // 按钮控件
        private void OnRunToggled(bool running)
        {
            if (running && !lockSwitch.IsOn)
            {
                runSwitch.SetState(false);
                return;
            }
            runningLight.SetState(running);
        }
        private void OnLockToggled(bool requested)
        {
            if (!requested && runSwitch.IsOn)
            {
                lockSwitch.SetState(true);
                return;
            }

            GameInventory[] ports =
            {
                getItemSlot("item_input"),
                getLiquidSlot("liquid_input"),
                getItemSlot("item_output"),
                getLiquidSlot("liquid_output"),
                getGasSlot("gas_output")
            };
            foreach (GameInventory port in ports)
            {
                if (requested)
                    port.LockInv();
                else
                    port.UnlockInv();
            }

            lockedLight.SetState(requested);
        }
        // 逻辑
        private void BindFeedSlots()
        {
            GameGridInventory solidInput = getItemSlot("item_input");
            GameSlotInventory liquidInput = getLiquidSlot("liquid_input");

            solidInput.onSlotAddItemEndFunc += (_, __, ___) => UpdateFeedFromSlots(true);
            solidInput.onSlotRemoveItemEndFunc += (_, __, ___) => UpdateFeedFromSlots(false);
            solidInput.onSlotChangeAmountItemFunc += (_, __, ___) => UpdateFeedFromSlots(false);

            liquidInput.onSlotAddItemEndFunc += (_, __, ___) => UpdateFeedFromSlots(true);
            liquidInput.onSlotRemoveItemEndFunc += (_, __, ___) => UpdateFeedFromSlots(false);
        }
        private void UpdateFeedFromSlots(bool resetTemperature)
        {
            long solidUnits = 0;
            double minimum = double.PositiveInfinity;
            foreach (GameItem solid in getItemSlot("item_input").childItems)
            {
                if (solid == null || solid.unitCount <= 0)
                    continue;

                solidUnits += solid.unitCount;
                minimum = Math.Min(minimum, ReadInputTemperature(solid));
            }
            GameItem liquid = getLiquidSlot("liquid_input").childItem;
            if (liquid != null && !WaterHelper.IsEmpty(liquid))
                minimum = Math.Min(minimum, ReadInputTemperature(liquid));

            bool addedToStack = solidUnits > previousSolidUnits;
            previousSolidUnits = solidUnits;
            if (double.IsPositiveInfinity(minimum))
                feedTemperature = null;
            else if (resetTemperature || addedToStack || !feedTemperature.HasValue)
                feedTemperature = minimum;
            
            feedReadout.SetValue(feedTemperature ?? 0d);
        }
        private static double ReadInputTemperature(GameItem item)
        {
            if (!item.IsTag(ChemicalHelper.CONTAINER_TEMP_TAG))
                return AMBIENT_TEMPERATURE;
            double value = item.GetTagReadonly(ChemicalHelper.CONTAINER_TEMP_TAG).GetDouble();
            return double.IsNaN(value) || double.IsInfinity(value) ? AMBIENT_TEMPERATURE : value;
        }
        // On Tick
        protected override void preCheck()
        {
            onRun = runSwitch.IsOn && lockSwitch.IsOn;
            
            AdvanceThermal(onRun, TargetTemperature);

            furnaceReadout.SetValue(furnaceTemperature);
            feedReadout.SetValue(feedTemperature ?? 0d);

            temperatureHistory.Add((furnaceTemperature, feedTemperature));
            temperatureChart.dirty = true;

            if (chartOpen)
                temperatureChart.Refresh();
        }
        private void AdvanceThermal(bool running, double target)
        {
            if (feedTemperature.HasValue)
            {
                double feed = feedTemperature.Value;
                double inverseCapacity = 1d / FURNACE_HEAT_CAPACITY + 1d / FEED_HEAT_CAPACITY;
                double exchange = (furnaceTemperature - feed) * (1d - Math.Exp(-HEAT_CONDUCTANCE * inverseCapacity)) / inverseCapacity;
                furnaceTemperature -= exchange / FURNACE_HEAT_CAPACITY;
                feedTemperature = feed + exchange / FEED_HEAT_CAPACITY;
            }
            double setpoint = Math.Max(AMBIENT_TEMPERATURE, target);
            if (running && furnaceTemperature <= setpoint)
            {
                furnaceTemperature = Math.Min(setpoint, furnaceTemperature + HEATING_PER_SECOND);
                return;
            }
            double ambientDelta = Math.Abs(furnaceTemperature - AMBIENT_TEMPERATURE);
            double ratio = 0.40d + 0.30d * Math.Min(1d, ambientDelta / 500d) + coolingVariation;
            ratio = Math.Max(0.40d, Math.Min(0.70d, ratio));
            double maxStep = HEATING_PER_SECOND * ratio * Math.Min(1d, ambientDelta / 50d);
            double coolingTarget = running ? setpoint : AMBIENT_TEMPERATURE;
            double delta = coolingTarget - furnaceTemperature;
            furnaceTemperature += Math.Sign(delta) * Math.Min(Math.Abs(delta), maxStep);
        }
        // 存读档
        protected override void Save()
        {
            TagSystem state = machineItem.state;
            state.GetTag(FURNACE_TEMP_TAG).Enable().SetDouble(furnaceTemperature);
            state.GetTag(FEED_TEMP_TAG).SetEnabled(feedTemperature.HasValue).SetDouble(feedTemperature.GetValueOrDefault());
            state.GetTag(TARGET_TEMP_TAG).Enable().SetDouble(TargetTemperature);
            state.GetTag(RUN_TAG).SetEnabled(runSwitch.IsOn);
            state.GetTag(LOCK_TAG).SetEnabled(lockSwitch.IsOn);
        }
        protected override void Load(GameItem item)
        {
            // 恢复存档
            TagSystem state = item.state;
            furnaceTemperature = state.GetTag(FURNACE_TEMP_TAG).GetDouble();
            feedTemperature = state.IsTag(FEED_TEMP_TAG) ? state.GetTag(FEED_TEMP_TAG).GetDouble() : (double?)null;
            targetKnobs.SetKnobs(state.GetTag(TARGET_TEMP_TAG).GetDouble());
            lockSwitch.SetState(state.IsTag(LOCK_TAG));
            runSwitch.SetState(state.IsTag(RUN_TAG));
            
            OnLockToggled(lockSwitch.IsOn);
            OnRunToggled(runSwitch.IsOn);

            // 恢复固体数量
            previousSolidUnits = 0;
            foreach (GameItem solid in getItemSlot("item_input").childItems)
            {
                if (solid != null && solid.unitCount > 0)
                    previousSolidUnits += solid.unitCount;
            }

            // 恢复数字
            targetReadout.SetValue(TargetTemperature);
            furnaceReadout.SetValue(furnaceTemperature);
            feedReadout.SetValue(feedTemperature ?? 0d);

            // 初始化曲线
            temperatureHistory.Clear();
            temperatureHistory.Add((furnaceTemperature, feedTemperature));
            
            temperatureChart.dirty = true;
        }
        
        private static readonly MachineRecipe pyrolyzePolyolefin = new MachineRecipe("mce_pyrolyze_polyolefin", 100, 0,
                new[]
                {
                    ("liquid_input", MachineRecipe.MaterialKind.Liquid, "mce_mixed_polyolefin_powder", 1, 1f)
                },
                new[]
                {
                    ("liquid_output", MachineRecipe.MaterialKind.Liquid, "mce_pyrolysis_oil", 1, 1f)
                })
            .setProcess(machine => {
                PyrolyzingFurnace furnace = (PyrolyzingFurnace)machine;
                if (furnace.feedTemperature.Value < 450 || furnace.feedTemperature.Value >= 500)
                    return false;

                GameItem input = machine.getLiquidSlot("liquid_input").childItem;
                GameItem output = machine.getLiquidSlot("liquid_output").childItem;
                
                if (output == null) return false;
                
                int polyolefin = input.GetTagReadonly(Liquid.GetCurrentPartFromId("mce_mixed_polyolefin_powder")).GetInt();
                int pyrolysis = output.GetTagReadonly(Liquid.GetCurrentPartFromId("mce_pyrolysis_oil")).GetInt();
                
                int consume = Math.Min(polyolefin / 5 * 5, 100_000);
                if (consume < 5) return false;
                int produce = Math.Min(consume / 5 * 2, WaterHelper.GetFreeCapacity(output));
                
                input.ModifyTag(Liquid.GetCurrentPartFromId("mce_mixed_polyolefin_powder"), tag => tag.Enable().SetInt(polyolefin - consume));
                output.ModifyTag(Liquid.GetCurrentPartFromId("mce_pyrolysis_oil"), tag => tag.Enable().SetInt(pyrolysis + produce));

                WaterFeatureHelper.UpdateWaterFeature(input, false);
                WaterFeatureHelper.UpdateWaterFeature(output, false);
                SpriteHelper.UpdateWaterContainerSprite(input);
                SpriteHelper.UpdateWaterContainerSprite(output);

                furnace.UpdateFeedFromSlots(false);
                return true;
            });
        // TODO : 开炉将所有输入转移至输出
    }
}
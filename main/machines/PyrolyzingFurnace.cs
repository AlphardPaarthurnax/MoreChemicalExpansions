using System;
using System.Globalization;
using MoreChemicalExpansions.core;
using MoreChemicalExpansions.core.machine;
using MoreChemicalExpansions.core.ui;
using UnityEngine.EventSystems;

namespace MoreChemicalExpansions.main.machines
{
    public sealed class PyrolyzingFurnace : RecipeMachine
    {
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
        
        private PyrolyzingFurnace() : base(0, 1,0)
        {
            temperatureChart = new LineChart(128, 64, resolutionScale: 4)
                .SetXAxis(Axis.Fixed(-30, 0, 10, suffix: "s"))
                .SetYAxis(Axis.DynamicWithFixedStep(0d, () => 900d, 100d, 2, "℃", "F1"));
            
            GridPixelElement l1 = new GridPixelElement(1, 3);
            l1.AttachPos(new MachineryStack(vertical: true, gap: -3).SetAlign(MachineryStack.Align.Start)
                    .Add(new MachineryText(Utils.Text("mce.pyrolyzing_furnace.target_temperature")).SetMinHeight(6).SetFillWidth(false))
                    .Add(targetReadout.Element.SetFillWidth(false)), 0, 0);
            l1.AttachPos(new MachineryStack(vertical: true, gap: -3).SetAlign(MachineryStack.Align.Start)
                    .Add(new MachineryText(Utils.Text("mce.pyrolyzing_furnace.furnace_temperature")).SetMinHeight(6).SetFillWidth(false))
                    .Add(furnaceReadout.Element.SetFillWidth(false)), 0, 1);
            l1.AttachPos(new MachineryStack(vertical: true, gap: -3).SetAlign(MachineryStack.Align.Start)
                    .Add(new MachineryText(Utils.Text("mce.pyrolyzing_furnace.feed_temperature")).SetMinHeight(6).SetFillWidth(false))
                    .Add(feedReadout.Element.SetFillWidth(false)), 0, 2);
            
            targetKnobs = new KnobGroup(Resources.Knob10Frame, 0d, 900d);
            targetReadout.SetValue(TargetTemperature);
            targetKnobs.ValueChanged += targetReadout.SetValue;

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
                .addCustomPanel(3, MachineHelper.Panel(Utils.Text("mce.pyrolyzing_furnace.control"), controlLayout, "control"))
                .addItemSlot(4, "item_output", Utils.Text("mce.pyrolyzing_furnace.item_output"), false, 4, 4)
                .addLiquidSlot(5, "liquid_output", Utils.Text("mce.pyrolyzing_furnace.liquid_output"), false, 2, 4)
                .addGasSlot(6, "gas_output", Utils.Text("mce.pyrolyzing_furnace.gas_output"), false, 2, 4)
                .SetEfficiencyModule(false)
                .SetPerformanceModule(false)
                .SetQualityModule(false);
        }
        internal static GameItem Create()
        {
            PyrolyzingFurnace pyrolyzingFurnace = new PyrolyzingFurnace();
            GameItem item = pyrolyzingFurnace.OnCreateItem("MCE_PyrolyzingFurnace", Utils.Text("mce.pyrolyzing_furnace.name"), 
                    Utils.Text("mce.pyrolyzing_furnace.description"), "Items/items_tool2", "furnace")
                .SetSpriteAndShapeFromMod(Utils.ModId, "pyrolyzing_furnace")
                .SetShape(new GridShapeBuilder().SetDataFill(4, 2).Build())
                .SetValue(350);
            
            item.contentWindow.openCallback += pyrolyzingFurnace.temperatureChart.Refresh;
            
            return item;
        }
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
    }
}
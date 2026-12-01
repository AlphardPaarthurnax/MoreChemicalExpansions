using MoreChemicalExpansions.core;
using MoreChemicalExpansions.core.machine;
using UnityEngine.EventSystems;

namespace MoreChemicalExpansions.main.machines
{
    public sealed class PyrolyzingFurnace : RecipeMachine
    {
        private readonly MachineryButton[] knob = new MachineryButton[4];
        private readonly int[] knobIndex = new int[4];
        private PyrolyzingFurnace() : base(0, 1,0)
        {
            GridPixelElement knobLayout = new GridPixelElement(2, 2);

            for (int i = 0; i < knobIndex.Length; i++)
            {
                int knobSlot = i;
                knob[i] = new MachineryButton(Resources.Knob10Frame[0], null, null, null);
                knob[i].SetSize(32, 32);
                TreeNodeRender knobFace = knob[i].handler.transform.GetChild(0).GetComponent<TreeNodeRender>();
                knobFace.eventHandler.mouseClickFunc.Add(eventData => OnKnobClick(eventData, knobSlot, knob[knobSlot]));
                knobLayout.AttachPos(knob[i], i % 2, i / 2);
            }
            
            this.addItemSlot(1, "item_input", Utils.Text("mce.pyrolyzing_furnace.item_input"), true, 4, 4)
                .addLiquidSlot(2, "liquid_input", Utils.Text("mce.pyrolyzing_furnace.liquid_input"), true, 2, 4)
                .addCustomPanel(3, MachineHelper.Panel(Utils.Text("mce.pyrolyzing_furnace.control"), knobLayout, "control"))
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

            return item;
        }
        private bool OnKnobClick(PointerEventData eventData, int knobSlot, MachineryButton knob)
        {
            int nextIndex = knobIndex[knobSlot];
            switch (eventData.button)
            {
                case PointerEventData.InputButton.Left:
                    nextIndex++;
                    break;
                case PointerEventData.InputButton.Right:
                    nextIndex--;
                    break;
                default:
                    return false;
            }
            if (nextIndex < 0 || nextIndex >= Resources.Knob10Frame.Length)
                return true;
            knobIndex[knobSlot] = nextIndex;
            knob.SetFaceSprites(Resources.Knob10Frame[nextIndex]);
            return true;
        }
    }
}
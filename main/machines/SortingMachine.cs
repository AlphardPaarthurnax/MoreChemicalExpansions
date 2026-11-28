using MoreChemicalExpansions.core;
using MoreChemicalExpansions.core.machine;

namespace MoreChemicalExpansions.machines
{
    public sealed class SortingMachine : RecipeMachine
    {

        private SortingMachine() : base(powerPerCycle: 6, workPerCycle: 1)
        {
            this.addItemSlot(0, "item_input", 6, 6)
                .addItemSlot(1, "item_output", 6, 6)
                .RegisterRecipes(new MachineRecipe(
                id: "mce_sort_junk",
                priority: 0,
                workload: 0,
                materials: new[]
                {
                    ("item_input", MachineRecipe.MaterialKind.Item, "junk", 1, 1.1f)
                },
                outcomes: new[]
                {
                    ("item_output", MachineRecipe.MaterialKind.Item, "MCE_RubbishPlastic", 1, 0.5f),
                    ("item_output", MachineRecipe.MaterialKind.Item, "MCE_CIRubbishPlastic", 1, 0.5f)
                }))
                .canRepeatUntilBlocked(true);
        }

        internal static GameItem Create() => new SortingMachine() .OnCreateItem(
                "MCE_SortingMachine", Utils.Text("mce.sorting_machine.name"), Utils.Text("mce.sorting_machine.description"),
                "Items/items_tool2", "furnace")
            .SetSpriteAndShapeFromMod(Utils.ModId, "sorting_machine")
            .SetShape(new GridShapeBuilder().SetDataFill(3,3).Build())
            .SetValue(200);
    }
}
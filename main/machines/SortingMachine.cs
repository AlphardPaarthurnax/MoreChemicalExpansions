using MoreChemicalExpansions.core;
using MoreChemicalExpansions.core.machine;

namespace MoreChemicalExpansions.main.machines
{
    public sealed class SortingMachine : RecipeMachine
    {

        private SortingMachine() : base(6, 1,1)
        {
            this.addModuleBay(
                    shape: new[]
                    {
                        MachineHelper.DEFAULT_MODULE_BAY_CONFIG,
                        MachineHelper.MODULE_BAY_1_CONFIG,
                        MachineHelper.MODULE_BAY_2_CONFIG
                    },
                    levels: 2,
                    width: MachineHelper.DEFAULT_MODULE_BAY_WIDTH)
                .addItemSlot(1, "item_input", 6, 6)
                .addItemSlot(2, "item_output", 6, 6)
                .SetEfficiencyModule(true)
                .SetPerformanceModule(true)
                .SetQualityModuleConverter((basis, percent) => basis + percent / 25)
                .setEfficiencyTooltip((basis, percent, current) => new[]
                {
                    Utils.Text("mce.sorting_machine.tooltip.efficiency", basis, percent, current)
                })
                .setPerformanceTooltip((basis, percent, current) => new[]
                {
                    Utils.Text("mce.sorting_machine.tooltip.performance", basis, percent, current)
                })
                .setQualityTooltip(
                    "配方概率 +",
                    "%",
                    (basis, percent, current) => new[]
                    {
                        Utils.Text("mce.sorting_machine.tooltip.quality", basis, percent, current)
                    })
                .RegisterRecipes(new MachineRecipe(
                id: "mce_sort_junk",
                priority: 0,
                workload: 3,
                materials: new[]
                {
                    ("item_input", MachineRecipe.MaterialKind.Item, "junk", 1, 1.1f)
                },
                outcomes: new[]
                {
                    ("item_output", MachineRecipe.MaterialKind.Item, "MCE_RubbishPlastic", 1, 0.5f),
                    ("item_output", MachineRecipe.MaterialKind.Item, "MCE_CIRubbishPlastic", 1, 0.5f)
                }))
                .canRepeatUntilBlocked(false);
        }

        internal static GameItem Create() => new SortingMachine() .OnCreateItem(
                "MCE_SortingMachine", Utils.Text("mce.sorting_machine.name"), Utils.Text("mce.sorting_machine.description"),
                "Items/items_tool2", "furnace")
            .SetSpriteAndShapeFromMod(Utils.ModId, "sorting_machine")
            .SetShape(new GridShapeBuilder().SetDataFill(3,3).Build())
            .SetValue(200);
    }
}
using MoreChemicalExpansions.core;
using MoreChemicalExpansions.core.machine;

namespace MoreChemicalExpansions.machines
{
    public sealed class SortingMachine : RecipeMachine
    {
        internal const string ItemId = Utils.ModId + ".sorter";
        internal const string ShreddedPlasticId = Utils.ModId + ".shredded_plastic";
        internal const string ChlorinatedPlasticId = Utils.ModId + ".chlorinated_plastic";

        private SortingMachine() : base(powerPerCycle: 6, workPerCycle: 1)
        {
            this.addItemSlot(0, "item_input", 6, 6)
                .addItemSlot(1, "item_output", 6, 6)
                .RegisterRecipes(new MachineRecipe(
                id: "sort_junk",
                priority: 0,
                workload: 0,
                materials: new[]
                {
                    ("item_input", MachineRecipe.MaterialKind.Item, "junk", 1, 1.1f)
                },
                outcomes: new[]
                {
                    ("item_output", MachineRecipe.MaterialKind.Item, ShreddedPlasticId, 1, 0.4f),
                    ("item_output", MachineRecipe.MaterialKind.Item, ChlorinatedPlasticId, 1, 0.4f)
                }))
                .canRepeatUntilBlocked(true);
        }

        internal static GameItem Create() => new SortingMachine().OnCreateItem(
            ItemId, Utils.Text("sorter_name"), Utils.Text("sorter_description"),
            "Items/items_tool2", "furnace");
    }
}
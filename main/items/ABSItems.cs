using MoreChemicalExpansions.core;
using MoreChemicalExpansions.core.items;
using MoreChemicalExpansions.machines;

namespace MoreChemicalExpansions.main.items
{
    public class ABSItems
    {
        internal static void PrepareSprites(LoadedMod mod)
        {
            Utils.FitSpriteToGrid(mod, "rubbish_plastic", 2, 2);
            Utils.FitSpriteToGrid(mod, "rubbish_cl_plastic", 2, 2);
            
            Utils.FitSpriteToGrid(mod, "sorting_machine", 3, 3);
        }

        internal static void RegisterItems(ModItemDirectory directory)
        {
            ItemRegistry.Register(directory, "RubbishPlastic", RubbishPlastic);
            ItemRegistry.Register(directory, "CIRubbishPlastic", CIRubbishPlastic);
            
            ItemRegistry.Register(directory, "SortingMachine", SortingMachine.Create);
        }
        
        private static GameItem RubbishPlastic()
        {
            GameItem item = ItemDirectory.CreateEmptyItem("RubbishPlastic")
                .SetSpriteAndShapeFromMod(Utils.ModId, "rubbish_plastic")
                .SetShape(new GridShapeBuilder().SetDataFill(2, 2).Build())
                .SetValue(10)
                .SetName(Utils.Text("rubbish_plastic_name"));
            
            item.SetGameItemType("MATERIAL");
            
            ChemicalHelper.InitChemItem(item, isBlendable: true);
            ChemicalHelper.SetChemContentML(item, "coffee_mush", 100d);

            ModHelper.SetSource(item, Utils.ModId, Utils.ModName);
            return item;
        }
        private static GameItem CIRubbishPlastic()
        {
            GameItem item = ItemDirectory.CreateEmptyItem("CIRubbishPlastic")
                .SetSpriteAndShapeFromMod(Utils.ModId, "rubbish_cl_plastic")
                .SetShape(new GridShapeBuilder().SetDataFill(2, 2).Build())
                .SetValue(7)
                .SetName(Utils.Text("rubbish_cl_plastic_name"));
            
            item.SetGameItemType("MATERIAL");
            
            ChemicalHelper.InitChemItem(item, isBlendable: true);
            ChemicalHelper.SetChemContentML(item, "coffee_mush", 100d);

            ModHelper.SetSource(item, Utils.ModId, Utils.ModName);
            return item;
        }
    }
}

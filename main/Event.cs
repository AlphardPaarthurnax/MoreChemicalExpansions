using MoreChemicalExpansions.core.machine;
using MoreChemicalExpansions.main.items;
using MoreChemicalExpansions.main.liquids;
using MoreChemicalExpansions.main.recipes;

namespace MoreChemicalExpansions.main
{
    public static class Event
    {
        public static void Init(ModManifest manifest) {
            
        }

        public static void OnEnable() {
            // Reg Gas
            // Reg Item
            ModHook.OnModItemDirectoryInit += ABSItems.RegisterItems;
            
        }

        public static void OnDisable() {
            ModHook.OnModItemDirectoryInit -= ABSItems.RegisterItems;
            
            RecipeMachine.UnregisterAdvancedUIQualityTooltip();
        }
        
        public static void OnModAssetsLoaded(LoadedMod mod)
        {
            RecipeMachine.RegisterAdvancedUITooltip();
            // Reg Liquid
            ABSLiquids.RegisterLiquids();
            ABSItems.PrepareSprites(mod);
            Resources.LoadSprites(mod);
        }
        
        public static void OnLootTablesLoaded()
        {
            
        }

        public static void OnChemRecipeRegister()
        {
            ChemRecipes.RegisterRecipes();
        }
    }
}

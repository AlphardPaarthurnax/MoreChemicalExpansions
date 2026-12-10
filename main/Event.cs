using MoreChemicalExpansions.core.machine;
using MoreChemicalExpansions.main.gas;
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
            VanillaExtGas.RegisterGases();
            ABSGas.RegisterGases();
            // Reg Item
            ModHook.OnModItemDirectoryInit += ABSItems.RegisterItems;
            ModHook.OnModItemDirectoryInit += TestItems.RegisterItems;
            ModHook.OnModItemDirectoryInit += GasTanks.RegisterItems;
            
        }

        public static void OnDisable() {
            ModHook.OnModItemDirectoryInit -= ABSItems.RegisterItems;
            ModHook.OnModItemDirectoryInit -= TestItems.RegisterItems;
            ModHook.OnModItemDirectoryInit -= GasTanks.RegisterItems;
            
            RecipeMachine.UnregisterAdvancedUIQualityTooltip();
        }
        
        public static void OnModAssetsLoaded(LoadedMod mod)
        {
            RecipeMachine.RegisterAdvancedUITooltip();
            // Reg Liquid
            ABSLiquids.RegisterLiquids();
            VanillaExtLiquids.RegisterLiquids();
            
            ABSItems.PrepareSprites(mod);
            GasTanks.PrepareSprites(mod);
            
            Resources.LoadSprites(mod);
        }
        
        public static void OnLootTablesLoaded()
        {
            
        }

        public static void OnChemRecipeRegister()
        {
            ABSRecipes.RegisterRecipes();
        }
    }
}

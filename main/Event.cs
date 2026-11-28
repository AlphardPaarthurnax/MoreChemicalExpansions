using MoreChemicalExpansions.main.items;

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
        }
        
        public static void OnModAssetsLoaded(LoadedMod mod) {
            ABSItems.PrepareSprites(mod);
            // Reg Liquid
            //Examples.RegisterLiquids();
            //Examples.PrepareTankSprites(mod);
        }
        
        public static void OnLootTablesLoaded()
        {
            
        }
    }
}

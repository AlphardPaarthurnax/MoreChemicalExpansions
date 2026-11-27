using MoreChemicalExpansions.core.chem;
using MoreChemicalExpansions.core.gas;
using MoreChemicalExpansions.core.items;
using MoreChemicalExpansions.machines;

namespace MoreChemicalExpansions
{
    public sealed class MoreChemicalExpansions : IMod
    {
        private bool itemDirectoriesReady;
        private bool liquidsReady;

        public void Init(ModManifest manifest) {
            
        }

        public void OnEnable() {
            Examples.RegisterGases();
            ModHook.OnModAssetsLoaded += OnModAssetsLoaded;
            //ModHook.OnModItemDirectoryInit += MachineContent.RegisterItems;
            ModHook.OnModItemDirectoryInit += Examples.RegisterItems;
            if (ItemRegistry.Offset == 0) ModHook.OnLootTablesLoaded += OnLootTablesLoaded;
            ModHook.OnCreateTooltipLate += GasTooltip.Append;
        }

        public void OnDisable() {
            ModHook.OnModAssetsLoaded -= OnModAssetsLoaded;
            //ModHook.OnModItemDirectoryInit -= MachineContent.RegisterItems;
            ModHook.OnModItemDirectoryInit -= Examples.RegisterItems;
            ModHook.OnLootTablesLoaded -= OnLootTablesLoaded;
            ModHook.OnCreateTooltipLate -= GasTooltip.Append;
            AdvancedUIGasTooltip.Unregister();
            
            ModHelper.RemoveDebugFunctions(MachineContent.ModId);
        }
        
        private void OnModAssetsLoaded(LoadedMod mod) {
            if (!ReferenceEquals(mod.Instance, this)) return;
            
            ModHook.OnModAssetsLoaded -= OnModAssetsLoaded;
            Examples.RegisterLiquids();
            ChemLiquid.RegisterAllLiquidBit();
            liquidsReady = true;
            TryRegisterMaterialIds();
            Examples.PrepareTankSprites(mod);
            ChemRecipe.RegisterVanillaRecipes();
            MachineContent.RegisterDebugActions();
            AdvancedUIGasTooltip.Register();
        }
        
        private void OnLootTablesLoaded()
        {
            itemDirectoriesReady = true;
            TryRegisterMaterialIds();
        }
        private void TryRegisterMaterialIds()
        {
            if (!itemDirectoriesReady || !liquidsReady || ItemRegistry.Offset != 0) return;

            Gas.endRegisterPhase();
            ChemLiquid.Offset = Gas.GasCount + 1;
            ItemRegistry.RegisterAllItems();
            ItemRegistry.Offset = ChemLiquid.Offset + ChemLiquid.LiquidCount;
            ModHook.OnLootTablesLoaded -= OnLootTablesLoaded;
        }
    }
}

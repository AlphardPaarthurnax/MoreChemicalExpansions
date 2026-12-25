using MoreChemicalExpansions.core.chem;
using MoreChemicalExpansions.core.gas;
using MoreChemicalExpansions.core.items;
using MoreChemicalExpansions.main;

namespace MoreChemicalExpansions
{
    public sealed class MoreChemicalExpansions : IMod
    {
        private bool itemDirectoriesReady;
        private bool modAssetsLoaded;

        public void Init(ModManifest manifest) {
            Event.Init(manifest);
        }

        public void OnEnable()
        {
            Event.OnEnable();
            
            ModHook.OnModAssetsLoaded += OnModAssetsLoaded;
            if (ItemRegistry.Offset == 0) ModHook.OnLootTablesLoaded += OnLootTablesLoaded;
            ModHook.OnCreateTooltipLate += GasTooltip.Append;
        }

        public void OnDisable() {
            Event.OnDisable();
            
            ModHook.OnModAssetsLoaded -= OnModAssetsLoaded;
            ModHook.OnLootTablesLoaded -= OnLootTablesLoaded;
            ModHook.OnCreateTooltipLate -= GasTooltip.Append;
            VanillaItemLocalization.Unregister();
            AdvancedUIGasTooltip.Unregister();
        }
        
        private void OnModAssetsLoaded(LoadedMod mod) {
            if (!ReferenceEquals(mod.Instance, this)) return;
            
            ModHook.OnModAssetsLoaded -= OnModAssetsLoaded;
            Event.OnModAssetsLoaded(mod);
            VanillaItemLocalization.Register(mod);
            modAssetsLoaded = true;
            
            TryRegisterMaterialIds();
            VCECompat.Register();
            AdvancedUIGasTooltip.Register();
        }
        
        private void OnLootTablesLoaded()
        {
            Event.OnLootTablesLoaded();
            
            itemDirectoriesReady = true;
            TryRegisterMaterialIds();
        }
        private void TryRegisterMaterialIds()
        {
            if (!itemDirectoriesReady || !modAssetsLoaded || ItemRegistry.Offset != 0) return;

            ChemLiquid.RegisterAllLiquidBit();
            ChemRecipe.RegisterVanillaRecipes();
            Event.OnChemRecipeRegister();
            Gas.endRegisterPhase();
            ChemLiquid.Offset = Gas.GasCount + 1;
            ItemRegistry.RegisterAllItems();
            ItemRegistry.Offset = ChemLiquid.Offset + ChemLiquid.LiquidCount;
            ModHook.OnLootTablesLoaded -= OnLootTablesLoaded;
        }
    }
}

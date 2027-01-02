using MoreChemicalExpansions.core;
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
            ModHook.OnLootTablesLoaded += OnLootTablesLoaded;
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
            
            VCECompat.Register();
            TryRegisterMaterialIds();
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
            if (!itemDirectoriesReady || !modAssetsLoaded || ChemRecipeMatch.Ready) return;

            // 注册所有材料
            if (!Materials.Locked)
            {
                Event.OnMaterialsRegister();
                Materials.Lock();
            }

            ItemRegistry.Offset = Materials.MaxId + 1;
            ItemRegistry.RegisterAllItems();

            ChemRecipe.RegisterVanillaRecipes();
            Event.OnChemRecipeRegister();

            ChemRecipeMatch.Ready = true;
            ModHook.OnLootTablesLoaded -= OnLootTablesLoaded;
        }
    }
}

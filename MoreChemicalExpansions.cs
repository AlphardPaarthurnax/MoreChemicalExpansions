using MoreChemicalExpansions.core.chem;
using MoreChemicalExpansions.core.gas;
using MoreChemicalExpansions.core.items;
using MoreChemicalExpansions.machines;

namespace MoreChemicalExpansions
{
    public sealed class MoreChemicalExpansions : IMod
    {
        private bool itemDirectoriesReady;

        public void Init(ModManifest manifest) {
            
        }

        public void OnEnable() {
            Examples.RegisterGases();
            ModHook.OnModAssetsLoaded += OnModAssetsLoaded;
            //ModHook.OnModItemDirectoryInit += MachineContent.RegisterItems;
            ModHook.OnModItemDirectoryInit += Examples.RegisterItems;
            ModHook.OnCreateTooltipLate += GasTooltip.Append;
        }

        public void OnDisable() {
            ModHook.OnModAssetsLoaded -= OnModAssetsLoaded;
            //ModHook.OnModItemDirectoryInit -= MachineContent.RegisterItems;
            ModHook.OnModItemDirectoryInit -= Examples.RegisterItems;
            ModHook.OnCreateTooltipLate -= GasTooltip.Append;
            AdvancedUIGasTooltip.Unregister();
            
            ModHelper.RemoveDebugFunctions(MachineContent.ModId);
        }
        
        private void OnModAssetsLoaded(LoadedMod mod) {
            if (!ReferenceEquals(mod.Instance, this)) return;
            
            ModHook.OnModAssetsLoaded -= OnModAssetsLoaded;
            Examples.PrepareTankSprites(mod);
            Examples.RegisterLiquids();
            ChemLiquid.RegisterAllLiquidBit();
            ChemRecipe.RegisterVanillaRecipes();
            MachineContent.RegisterDebugActions();
            AdvancedUIGasTooltip.Register();
        }
    }
}

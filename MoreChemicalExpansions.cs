using MoreChemicalExpansions.core.chem;
using MoreChemicalExpansions.gas;
using MoreChemicalExpansions.machines;

namespace MoreChemicalExpansions
{
    public sealed class MoreChemicalExpansions : IMod
    {
        public void Init(ModManifest manifest) {
            
        }

        public void OnEnable() {
            Examples.RegisterGases();
            ModHook.OnModAssetsLoaded += OnModAssetsLoaded;
            ModHook.OnModItemDirectoryInit += MachineContent.RegisterItems;
            ModHook.OnModItemDirectoryInit += Examples.RegisterItems;
            ModHook.OnCreateTooltipLate += Examples.AddPackTooltip;
        }

        public void OnDisable() {
            ModHook.OnModAssetsLoaded -= OnModAssetsLoaded;
            ModHook.OnModItemDirectoryInit -= MachineContent.RegisterItems;
            ModHook.OnModItemDirectoryInit -= Examples.RegisterItems;
            ModHook.OnCreateTooltipLate -= Examples.AddPackTooltip;
            AdvancedUIGasTooltip.Unregister();
            ModHelper.RemoveDebugFunctions(MachineContent.ModId);
        }
        
        private void OnModAssetsLoaded(LoadedMod mod) {
            if (!ReferenceEquals(mod.Instance, this)) return;
            
            ModHook.OnModAssetsLoaded -= OnModAssetsLoaded;
            Examples.RegisterLiquids();
            ChemLiquid.RegisterAllLiquidBit();
            ChemRecipe.RegisterVanillaRecipes();
            MachineContent.RegisterDebugActions();
            AdvancedUIGasTooltip.Register();
        }
    }
}

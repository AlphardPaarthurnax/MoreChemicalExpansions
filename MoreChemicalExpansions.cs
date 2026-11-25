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
            GasSamples.RegisterGases();
            ModHook.OnModAssetsLoaded += OnModAssetsLoaded;
            ModHook.OnModItemDirectoryInit += MachineContent.RegisterItems;
            ModHook.OnCreateTooltipLate += GasSamples.AddPackTooltip;
        }

        public void OnDisable() {
            ModHook.OnModAssetsLoaded -= OnModAssetsLoaded;
            ModHook.OnModItemDirectoryInit -= MachineContent.RegisterItems;
            ModHook.OnCreateTooltipLate -= GasSamples.AddPackTooltip;
            AdvancedUIGasTooltip.Unregister();
            ModHelper.RemoveDebugFunctions(MachineContent.ModId);
        }
        
        private void OnModAssetsLoaded(LoadedMod mod) {
            if (!ReferenceEquals(mod.Instance, this)) return;
            
            ModHook.OnModAssetsLoaded -= OnModAssetsLoaded;
            ChemLiquid.RegisterAllLiquidBit();
            ChemRecipe.RegisterVanillaRecipes();
            MachineContent.RegisterDebugActions();
            AdvancedUIGasTooltip.Register();
        }
    }
}

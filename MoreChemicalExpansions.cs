using MoreChemicalExpansions.core;

namespace MoreChemicalExpansions
{
    public sealed class MoreChemicalExpansions : IMod
    {
        public void Init(ModManifest manifest) {
            
        }

        public void OnEnable() {
            ModHook.OnModAssetsLoaded += OnModAssetsLoaded;
        }

        public void OnDisable() {
            ModHook.OnModAssetsLoaded -= OnModAssetsLoaded;
        }
        
        private void OnModAssetsLoaded(LoadedMod mod) {
            if (!ReferenceEquals(mod.Instance, this)) return;
            
            ModHook.OnModAssetsLoaded -= OnModAssetsLoaded;
            ChemLiquid.RegisterAllLiquidBit();
            ChemRecipe.RegisterVanillaRecipes();
        }
    }
}

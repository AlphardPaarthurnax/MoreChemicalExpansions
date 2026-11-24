using System;

namespace MoreChemicalExpansions
{
    public sealed class MoreChemicalExpansions : IMod
    {
        internal const string ModId = "more_chemical_expansions";
        internal static bool Active { get; private set; }

        public void Init(ModManifest manifest) { }

        public void OnEnable()
        {
            ModHelper.Expose(ModId, nameof(ChemRegistry.RegisterSimple),
                new Func<string, int, string, Func<GameItem, bool>, Func<GameItem, int>, bool>(ChemRegistry.RegisterSimple));
            ModHelper.Expose(ModId, nameof(ChemRegistry.RegisterLiquid),
                new Func<Liquid, string, bool>(ChemRegistry.RegisterLiquid));
            ModHelper.Expose(ModId, nameof(ChemRegistry.UnregisterOwner),
                new Action<string>(ChemRegistry.UnregisterOwner));
            Active = true;
        }

        public void OnDisable()
        {
            Active = false;
            ModHelper.Expose(ModId, nameof(ChemRegistry.RegisterSimple), null);
            ModHelper.Expose(ModId, nameof(ChemRegistry.RegisterLiquid), null);
            ModHelper.Expose(ModId, nameof(ChemRegistry.UnregisterOwner), null);
            ChemRegistry.Reset();
        }
    }
}

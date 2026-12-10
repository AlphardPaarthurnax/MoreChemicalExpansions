using MoreChemicalExpansions.core;
using MoreChemicalExpansions.core.gas;

namespace MoreChemicalExpansions.main.items
{
    public class GasTanks
    {
        private static readonly BaseGasTank MiddleTank = new MiddleGasTank();
        private sealed class MiddleGasTank : BaseGasTank
        {
            internal MiddleGasTank() : base(
                Utils.ModId + ".middle_gas_tank",
                (1, 4),
                (32, 128),
                "gas",
                200_000_000,
                () => Utils.Text("mce.middle_gas_tank.name"))
            {
            }
        }
        internal static void PrepareSprites(LoadedMod mod)
        {
            MiddleTank.PrepareSprites(mod);
        }
        internal static void RegisterItems(ModItemDirectory directory)
        {
            MiddleTank.Register(directory, Utils.ModId, Utils.ModName);
        }
        
    }
}
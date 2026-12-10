using MoreChemicalExpansions.core;
using MoreChemicalExpansions.core.gas;

namespace MoreChemicalExpansions.main.gas
{
    public class ABSGas
    {
        internal static void RegisterGases()
        {
            // 甲烷
            Gas.RegisterGas(new Gas(
                "mce_methane",
                "#FF0078",
                () => Utils.Text("mce.methane.name")
            ));

            // 氢气
            Gas.RegisterGas(new Gas(
                "mce_hydrogen",
                "#0000B5",
                () => Utils.Text("mce.hydrogen.name")
            ));
        }
    }
}
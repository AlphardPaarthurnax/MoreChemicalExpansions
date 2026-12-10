using MoreChemicalExpansions.core;
using MoreChemicalExpansions.core.gas;

namespace MoreChemicalExpansions.main.gas
{
    public class VanillaExtGas
    {
        internal static void RegisterGases()
        {
            // 水蒸气
            Gas.RegisterGas(new Gas(
                "mce_vapour",
                "#BEE8FA",
                () => Utils.Text("mce.vapour.name")
            ));

            // 乙醇蒸汽
            Gas.RegisterGas(new Gas(
                "mce_ethanol_vapor",
                "#D0C1F5",
                () => Utils.Text("mce.ethanol_vapor.name")
            ));

            // 脂合剂蒸汽
            Gas.RegisterGas(new Gas(
                "mce_lipobond_agent_vapor",
                "#F7D89D",
                () => Utils.Text("mce.lipobond_agent_vapor.name")
            ));
        }
    }
}
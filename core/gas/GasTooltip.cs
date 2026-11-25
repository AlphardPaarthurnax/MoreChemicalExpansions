using static MoreChemicalExpansions.machines.MachineContent;

namespace MoreChemicalExpansions.core.gas
{
    internal static class GasTooltip
    {
        internal static void Append(RichTextBuilder tooltip, GameItem item)
        {
            int capacity = GasStorage.GetCapacity(item);
            if (capacity <= 0 || AdvancedUIGasTooltip.IsActive) return;

            foreach (var part in GasStorage.GetContents(item))
                tooltip.AddLine(Text("gas_contents_amount", Gas.GetGasName(part.Id), part.Amount / 1_000d));

            double used = (capacity - GasStorage.GetFreeCapacity(item)) / 1_000d;
            tooltip.AddLine(Text("gas_contents_volume", used, capacity / 1_000d));
        }
    }
}

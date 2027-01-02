// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
namespace MoreChemicalExpansions.core.gas
{
    internal static class GasTooltip
    {
        internal static void Append(RichTextBuilder tooltip, GameItem item)
        {
            int capacity = GasStorage.GetCapacity(item);
            if (capacity <= 0 || AdvancedUIGasTooltip.IsActive) return;

            foreach ((int Id, int Amount) part in GasStorage.GetContents(item))
                tooltip.AddLine(Utils.Text("gas_contents_amount", Materials.GetMaterial(part.Id).gas.getDisplayName(), part.Amount / 1_000d));

            double used = (capacity - GasStorage.GetFreeCapacity(item)) / 1_000d;
            tooltip.AddLine(Utils.Text("gas_contents_volume", used, capacity / 1_000d));
        }
    }
}

// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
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
// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using HarmonyLib;

namespace MoreChemicalExpansions.core.machine
{
    [HarmonyPatch(typeof(ChemicalHelper), nameof(ChemicalHelper.RunNightlyChemicalSimulation))]
    public static class hMachineSkipNight
    {
        public static bool IsActive { get; private set; }

        [HarmonyPrefix]
        private static void Prefix(out bool __state)
        {
            __state = IsActive;
            IsActive = true;
        }

        [HarmonyFinalizer]
        private static void Finalizer(bool __state)
        {
            IsActive = __state;
        }
    }
}
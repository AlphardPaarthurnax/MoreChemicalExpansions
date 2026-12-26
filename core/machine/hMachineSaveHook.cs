// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using System;
using System.Runtime.CompilerServices;
using HarmonyLib;

namespace MoreChemicalExpansions.core.machine
{
    [HarmonyPatch(typeof(SaveManager), "EncodeNode", typeof(GameItem))]
    public static class hMachineSaveHook
    {
        private static readonly ConditionalWeakTable<GameItem, Action> callbacks = new ConditionalWeakTable<GameItem, Action>();
        
        public static void Register(GameItem item, Action save)
        {
            callbacks.Add(item, save);
        }
        
        [HarmonyPrefix]
        private static void Prefix(GameItem __0)
        {
            if (callbacks.TryGetValue(__0, out Action save))
                save();
        }
    }
}
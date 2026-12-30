// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using System;
using System.Collections.Generic;
using HarmonyLib;

namespace MoreChemicalExpansions.core.chem
{
    public static class VCECompat
    {
        public const string AceticAcidId = "ia_acetic_acid";
        
        private static LoadedMod source;
        public static bool IsActive => source != null && source.IsEnabled;
        
        public static Func<GameItem, GameItem> StillOf;
        public static Action<GameItem, Dictionary<string, int>> AddVapour;

        internal static void Register()
        {
            source = ModLoader.Mods.Find(mod => mod.IsEnabled && mod.Manifest?.ID == "vanilla_chem_ext");
            if (IsActive)
            {
                StillOf = (Func<GameItem, GameItem>)AccessTools.Method("VanillaChemExt.Condenser:StillOf", new[] { typeof(GameItem) }).CreateDelegate(typeof(Func<GameItem, GameItem>));
                AddVapour = (Action<GameItem, Dictionary<string, int>>)AccessTools.Method("VanillaChemExt.Condenser:AddVapour", new[] { typeof(GameItem), typeof(Dictionary<string, int>) }).CreateDelegate(typeof(Action<GameItem, Dictionary<string, int>>));
            }
        }
    }
}
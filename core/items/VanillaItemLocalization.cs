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
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

namespace MoreChemicalExpansions.core.items
{
    public class VanillaItemLocalization
    {
        private static readonly string[] itemKeys =
        {
            "item_med_bottle_red_name",
            "item_med_bottle_blue_name"
        };
        private static readonly string [] liquidKeys =
        {
            "liquid_acid",
            "liquid_base"
        };
        
        private static readonly Action refreshLiquidNames = (Action)AccessTools.Method(typeof(Liquid), "RefreshLocalizedText").CreateDelegate(typeof(Action));
        private static LoadedMod mce;

        public static void Register(LoadedMod mod)
        {
            mce = mod;
            Apply(ModHelper.GetCurrentLocale());
            LocalizationSettings.SelectedLocaleChanged += Apply;
        }
        public static void Unregister()
        {
            LocalizationSettings.SelectedLocaleChanged -= Apply;
            mce = null;
        }

        private static void Apply(Locale locale)
        {
            if (!mce.Localization.TryGetValue(locale.Identifier.Code, out Dictionary<string, string> texts)) return;

            // 物品
            StringTable items = LocalizationSettings.StringDatabase.GetTable("Item", locale);
            foreach (string key in itemKeys)
            {
                if (!texts.TryGetValue(key, out string text)) continue;

                StringTableEntry entry = items.GetEntry(key);
                if (entry != null) entry.Value = text;
            }

            // 流体
            StringTable mechanics = LocalizationSettings.StringDatabase.GetTable("Mechanic", locale);
            foreach (string key in liquidKeys)
            {
                if (!texts.TryGetValue(key, out string text)) continue;

                StringTableEntry entry = mechanics.GetEntry(key);
                if (entry != null) entry.Value = text;
            } 
            refreshLiquidNames();
        }
    }
}
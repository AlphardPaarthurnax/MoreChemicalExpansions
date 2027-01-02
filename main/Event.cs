// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using MoreChemicalExpansions.core.machine;
using MoreChemicalExpansions.main.gas;
using MoreChemicalExpansions.main.items;
using MoreChemicalExpansions.main.liquids;
using MoreChemicalExpansions.main.recipes;

namespace MoreChemicalExpansions.main
{
    public static class Event
    {
        public static void Init(ModManifest manifest) {
            
        }

        public static void OnEnable() {
            // Reg Gas
            ABSGas.RegisterGases();
            // Reg Item
            ModHook.OnModItemDirectoryInit += ABSItems.RegisterItems;
            ModHook.OnModItemDirectoryInit += GasTanks.RegisterItems;
            
        }

        public static void OnDisable() {
            ModHook.OnModItemDirectoryInit -= ABSItems.RegisterItems;
            ModHook.OnModItemDirectoryInit -= GasTanks.RegisterItems;
            
            RecipeMachine.UnregisterAdvancedUIQualityTooltip();
        }
        
        public static void OnModAssetsLoaded(LoadedMod mod)
        {
            RecipeMachine.RegisterAdvancedUITooltip();
            // Reg Liquid
            ABSLiquids.RegisterLiquids();
            
            ABSItems.PrepareSprites(mod);
            GasTanks.PrepareSprites(mod);
            
            Resources.LoadSprites(mod);
        }
        
        public static void OnMaterialsRegister()
        {
            
        }
        
        public static void OnLootTablesLoaded()
        {
            
        }

        public static void OnChemRecipeRegister()
        {
            ABSRecipes.RegisterRecipes();
        }
    }
}

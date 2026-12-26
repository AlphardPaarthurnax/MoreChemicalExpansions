// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using MoreChemicalExpansions.core;
using MoreChemicalExpansions.core.items;
using MoreChemicalExpansions.main.machines;

namespace MoreChemicalExpansions.main.items
{
    public class ABSItems
    {
        internal static void PrepareSprites(LoadedMod mod)
        {
            Utils.FitSpriteToGrid(mod, "rubbish_plastic", 2, 2);
            Utils.FitSpriteToGrid(mod, "rubbish_cl_plastic", 2, 2);
            
            Utils.FitSpriteToGrid(mod, "sorting_machine", 3, 3);
            Utils.FitSpriteToGrid(mod, "pyrolyzing_furnace", 4, 2);
        }

        internal static void RegisterItems(ModItemDirectory directory)
        {
            ItemRegistry.Register(directory, "MCE_RubbishPlastic", RubbishPlastic);
            ItemRegistry.Register(directory, "MCE_CIRubbishPlastic", CIRubbishPlastic);
            
            ItemRegistry.Register(directory, "MCE_SortingMachine", SortingMachine.Create);
            ItemRegistry.Register(directory, "MCE_PyrolyzingFurnace", PyrolyzingFurnace.Create);
        }
        
        private static GameItem RubbishPlastic()
        {
            GameItem item = ItemDirectory.CreateEmptyItem("MCE_RubbishPlastic")
                .SetSpriteAndShapeFromMod(Utils.ModId, "rubbish_plastic")
                .SetShape(new GridShapeBuilder().SetDataFill(2, 2).Build())
                .SetValue(10)
                .SetName(Utils.Text("mce.rubbish_plastic.name"));
            
            item.SetGameItemType("MATERIAL");
            
            ChemicalHelper.InitChemItem(item, isBlendable: true);
            

            int mixedPolyolefinPowderUL = 2 * RNG.GetRandomInt(18_750, 21_250);
            int impurityUL = (50_000 - mixedPolyolefinPowderUL - 1_500) / 2;
            int[] p1 = Utils.RandomNSection(3, impurityUL);
            int[] p2 = Utils.RandomNSection(3, impurityUL);
            
            ChemicalHelper.SetChemContentUL(item, "mce_mixed_polyolefin_powder", mixedPolyolefinPowderUL);
            ChemicalHelper.SetChemContentUL(item, "water", 1_500);
            ChemicalHelper.SetChemContentUL(item, "chemical_contaminant", p1[0]);
            ChemicalHelper.SetChemContentUL(item, "physical_contaminant", p1[1]);
            ChemicalHelper.SetChemContentUL(item, "heavy_metal", p1[2]);
            ChemicalHelper.SetChemContentUL(item, "mce_cl_chemical_contaminant", p2[0]);
            ChemicalHelper.SetChemContentUL(item, "mce_basic_sediment", p2[1]);
            ChemicalHelper.SetChemContentUL(item, "mce_metal_salt", p2[2]);

            ModHelper.SetSource(item, Utils.ModId, Utils.ModName);
            return item;
        }
        private static GameItem CIRubbishPlastic()
        {
            GameItem item = ItemDirectory.CreateEmptyItem("MCE_CIRubbishPlastic")
                .SetSpriteAndShapeFromMod(Utils.ModId, "rubbish_cl_plastic")
                .SetShape(new GridShapeBuilder().SetDataFill(2, 2).Build())
                .SetValue(7)
                .SetName(Utils.Text("mce.rubbish_cl_plastic.name"));
            
            item.SetGameItemType("MATERIAL");

            ModHelper.SetSource(item, Utils.ModId, Utils.ModName);
            return item;
        }
    }
}

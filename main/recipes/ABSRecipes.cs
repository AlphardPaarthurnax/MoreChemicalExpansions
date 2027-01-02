// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using MoreChemicalExpansions.core.chem;

namespace MoreChemicalExpansions.main.recipes
{
    public class ABSRecipes
    {
        /*
        internal static void RegisterRecipes()
        {
            ChemRecipe.Register(neutralizeClChemContam);
            ChemRecipe.Register(neutralizeBasicSediment);
            ChemRecipe.Register(precipitateMetalSalt);
        }
        private static readonly BaseRecipe neutralizeClChemContam = new BaseRecipe(
            priority: 1810,
            requiredLiquidIds: new[] { "base", "mce_cl_chemical_contaminant"},
            affectedLiquidIds: new[] { "base", "mce_cl_chemical_contaminant", "water", "physical_contaminant"},
            process: container =>
            {
                int baseUL = container.GetTagReadonly(Liquid.GetCurrentPartFromId("base")).GetInt();
                int cccUL = container.GetTagReadonly(Liquid.GetCurrentPartFromId("mce_cl_chemical_contaminant")).GetInt();
                int waterUL = container.GetTagReadonly(Liquid.GetCurrentPartFromId("water")).GetInt();
                int pcUL = container.GetTagReadonly(Liquid.GetCurrentPartFromId("physical_contaminant")).GetInt();
                    
                int availableUL = System.Math.Min(baseUL, cccUL);
                int reactedUL = System.Math.Min(availableUL, System.Math.Max(100, availableUL / 10));

                container.ModifyTag(Liquid.GetCurrentPartFromId("base"), tag => tag.Enable().SetInt(baseUL - reactedUL), skipValidate: true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("mce_cl_chemical_contaminant"), tag => tag.Enable().SetInt(cccUL - reactedUL), skipValidate: true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("water"), tag => tag.Enable().SetInt(waterUL + reactedUL), skipValidate: true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("physical_contaminant"), tag => tag.Enable().SetInt(pcUL + reactedUL));
            });
        
        private static readonly BaseRecipe neutralizeBasicSediment = new BaseRecipe(
            priority: 1820,
            requiredLiquidIds: new[] { "acid", "mce_basic_sediment"},
            affectedLiquidIds: new[] { "acid", "mce_basic_sediment", "water", "physical_contaminant"},
            process: container =>
            {
                int acidUL = container.GetTagReadonly(Liquid.GetCurrentPartFromId("acid")).GetInt();
                int bsUL = container.GetTagReadonly(Liquid.GetCurrentPartFromId("mce_basic_sediment")).GetInt();
                int waterUL = container.GetTagReadonly(Liquid.GetCurrentPartFromId("water")).GetInt();
                int pcUL = container.GetTagReadonly(Liquid.GetCurrentPartFromId("physical_contaminant")).GetInt();
                    
                int availableUL = System.Math.Min(acidUL, bsUL);
                int reactedUL = System.Math.Min(availableUL, System.Math.Max(100, availableUL / 10));

                container.ModifyTag(Liquid.GetCurrentPartFromId("acid"), tag => tag.Enable().SetInt(acidUL - reactedUL), skipValidate: true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("mce_basic_sediment"), tag => tag.Enable().SetInt(bsUL - reactedUL), skipValidate: true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("water"), tag => tag.Enable().SetInt(waterUL + reactedUL), skipValidate: true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("physical_contaminant"), tag => tag.Enable().SetInt(pcUL + reactedUL));
            });
        
        private static readonly BaseRecipe precipitateMetalSalt = new BaseRecipe(
            priority: 1830,
            requiredLiquidIds: new[] { "base", "mce_metal_salt"},
            affectedLiquidIds: new[] { "base", "mce_metal_salt", "mce_metal_hydroxide"},
            process: container =>
            {
                int baseUL = container.GetTagReadonly(Liquid.GetCurrentPartFromId("base")).GetInt();
                int msUL = container.GetTagReadonly(Liquid.GetCurrentPartFromId("mce_metal_salt")).GetInt();
                int mhUL = container.GetTagReadonly(Liquid.GetCurrentPartFromId("mce_metal_hydroxide")).GetInt();
                    
                int availableUL = System.Math.Min(msUL, baseUL / 2);
                int reactedUL = System.Math.Min(availableUL, System.Math.Max(50, availableUL / 10));

                container.ModifyTag(Liquid.GetCurrentPartFromId("base"), tag => tag.Enable().SetInt(baseUL - reactedUL * 2), skipValidate: true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("mce_metal_salt"), tag => tag.Enable().SetInt(msUL - reactedUL), skipValidate: true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("mce_metal_hydroxide"), tag => tag.Enable().SetInt(mhUL + reactedUL));
            });*/
    }
}
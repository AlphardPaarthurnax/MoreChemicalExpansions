using MoreChemicalExpansions.core.chem;

namespace MoreChemicalExpansions.main.recipes
{
    public class ChemRecipes
    {
        internal static void RegisterRecipes()
        {
            ChemRecipe.Register(neutralizeClChemContam);
            ChemRecipe.Register(neutralizeBasicSediment);
            ChemRecipe.Register(dissolutionMetalSalt);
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
            priority: 1810,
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
        
        private static readonly BaseRecipe dissolutionMetalSalt = new BaseRecipe(
            priority: 1810,
            requiredLiquidIds: new[] { "acid", "mce_metal_salt"},
            affectedLiquidIds: new[] { "acid", "mce_metal_salt", "water", "heavy_metal"},
            process: container =>
            {
                int acidUL = container.GetTagReadonly(Liquid.GetCurrentPartFromId("acid")).GetInt();
                int msUL = container.GetTagReadonly(Liquid.GetCurrentPartFromId("mce_metal_salt")).GetInt();
                int waterUL = container.GetTagReadonly(Liquid.GetCurrentPartFromId("water")).GetInt();
                int hmUL = container.GetTagReadonly(Liquid.GetCurrentPartFromId("heavy_metal")).GetInt();
                    
                int availableUL = System.Math.Min(msUL, acidUL / 2);
                int reactedUL = System.Math.Min(availableUL, System.Math.Max(50, availableUL / 10));

                container.ModifyTag(Liquid.GetCurrentPartFromId("acid"), tag => tag.Enable().SetInt(acidUL - reactedUL * 2), skipValidate: true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("mce_metal_salt"), tag => tag.Enable().SetInt(msUL - reactedUL), skipValidate: true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("water"), tag => tag.Enable().SetInt(waterUL + reactedUL), skipValidate: true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("heavy_metal"), tag => tag.Enable().SetInt(hmUL + reactedUL));
            });
    }
}
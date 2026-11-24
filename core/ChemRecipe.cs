using System;
using System.Collections.Generic;

namespace MoreChemicalExpansions.core
{
    public static class ChemRecipe
    {
        public static readonly List<BaseRecipe> recipes = new List<BaseRecipe>();

        public static void Register(BaseRecipe recipe)
        {
            if (recipe == null || recipes.Contains(recipe)) return;

            int index = recipes.FindIndex(existing => existing.priority > recipe.priority);
            recipes.Insert(index < 0 ? recipes.Count : index, recipe);
        }

        public static void RegisterVanillaRecipes()
        {
            Register(coffeeSolventExtraction);
        }
        
        private static readonly BaseRecipe coffeeSolventExtraction = new BaseRecipe(1,
            new[] { "coffee_mush", "alcohol" }, 
            new[] { "coffee_mush", "caffeine", "plant_matter" },
            container =>
            {
                if (container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble() < 50.0) return;
                    
                int coffee_mush = container.modifiedState.dict[Liquid.GetCurrentPartFromId("coffee_mush")].GetInt();
                int alcohol = container.modifiedState.dict[Liquid.GetCurrentPartFromId("alcohol")].GetInt();
                    
                int mushToProcess = Math.Max(1, (int) Math.Round(coffee_mush * 0.15d));
                    
                double productivity = Math.Min(1, (double) alcohol /  mushToProcess / 5.0) * 0.75;
                    
                int extractAmount = (int) Math.Round(mushToProcess * productivity);
                int plantMatterAmount = mushToProcess - extractAmount;
                    
                container.ModifyTag(Liquid.GetCurrentPartFromId("coffee_mush"), state => state.Enable().SetInt(coffee_mush - mushToProcess), true);
                int currentExtract = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("caffeine")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("caffeine"), state => state.Enable().SetInt(currentExtract + extractAmount), true);
                int currentPlantMatter = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("plant_matter")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("plant_matter"), state => state.Enable().SetInt(currentPlantMatter + plantMatterAmount), true);
            });

    }
}

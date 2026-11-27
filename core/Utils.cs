using System;
using MoreChemicalExpansions.core.chem;
using MoreChemicalExpansions.core.items;
using MoreChemicalExpansions.core.machine;

namespace MoreChemicalExpansions.core
{
    public static class Utils
    {
        public const string ModId = "more_chemical_expansions";
        public const string ModName = "更多化学扩展 | More Chemical Expansions";
        
        public static string Text(string key, params object[] args)
        {
            return ModHelper.GetLocalized(ModId, key, args);
        }
        public static int WeightRandom(float probability, int amount)
        {
            int result = 0;
            for (int i = 0; i < amount; i++)
            {
                if (UnityEngine.Random.value < probability) result++;
            }
            return result;
        }
        public static int SimRandom(float probability, int amount)
        {
            float randomFactor =  UnityEngine.Random.value * 2f - 1f;
            float probabilityFactor = randomFactor * 0.1f * probability + probability;
            return (int)Math.Floor(amount * probabilityFactor);
        }
        public static MachineRecipe.MaterialKind GetMaterialKind(int uid)
        {
            if (uid > 0 && uid < ChemLiquid.Offset) return MachineRecipe.MaterialKind.Gas;
            if (uid >= ChemLiquid.Offset && uid < ItemRegistry.Offset) return MachineRecipe.MaterialKind.Liquid;
            if (uid >= ItemRegistry.Offset) return MachineRecipe.MaterialKind.Item;
            return MachineRecipe.MaterialKind.ERROR;
        }
    }
}
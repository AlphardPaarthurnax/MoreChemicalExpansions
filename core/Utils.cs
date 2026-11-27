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
    }
}
using System;

namespace MoreChemicalExpansions.core.chem
{
    public class BaseRecipe
    { 
        public int priority { get; }
        public readonly Func<GameItem, int> process;
        internal readonly string[] keys;
        public BaseRecipe(int priority, Func<GameItem, int> process, params int[] requiredIds)
        {
            this.priority = priority;
            this.process = process;

            keys = new string[requiredIds.Length];

            for (int i = 0; i < requiredIds.Length; i++)
            {
                int id = requiredIds[i];
                Material m = Materials.GetMaterial(id);
                
                Liquid phase = Materials.IsSolid(id) ? m.solid : m.liquid;
                keys[i] = phase.currentPart;
            }
        }
    }
}
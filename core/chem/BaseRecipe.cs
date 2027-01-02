using System;

namespace MoreChemicalExpansions.core.chem
{
    public class BaseRecipe
    { 
        public int priority { get; }
        public readonly Action<GameItem> process;
        private readonly string[] keys;
        public BaseRecipe(int priority, string[] requiredLiquidIds, Action<GameItem> process)
        {
            this.priority = priority;
            this.process = process;
            keys = new string[requiredLiquidIds.Length];
            for (int i = 0; i < keys.Length; i++)
            {
                string id = requiredLiquidIds[i];
                int index = ChemLiquid.GetIndexByLiquidId(id);

                if (index < 0) throw new ArgumentException($"Unknown liquid '{id}'.");
                keys[i] = ChemLiquid.GetLiquidById(index).currentPart;
            }
        }
        /** 兼容旧版配方声明 */
        public BaseRecipe(int priority, string[] requiredLiquidIds, string[] affectedLiquidIds, Action<GameItem> process) : this(priority, requiredLiquidIds, process) { }
        /** 匹配并执行配方 */
        internal void Execute(GameItem item)
        {
            foreach (string key in keys)
            {
                if (item.ReadTagInt(key) <= 0) return;
            }
            process(item);
        }
    }
}
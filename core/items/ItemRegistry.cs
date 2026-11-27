using System;

namespace MoreChemicalExpansions.core.items
{
    public static class ItemRegistry
    {
        public static bool Register(ModItemDirectory directory, string id, Func<GameItem> factory)
        {
            if (!DirectoryMaster.Has<GameItem>(id) && directory.Add(id, factory))
                return true;

            UnityEngine.Debug.LogWarning("[More Chemical Expansions] Duplicate item ID: " + id);
            return false;
        }
        
    }
}

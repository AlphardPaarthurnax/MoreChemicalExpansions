using System;
using System.Collections.Generic;

namespace MoreChemicalExpansions.core.items
{
    public static class ItemRegistry
    {
        private static List<GameItem> items = new List<GameItem>();
        private static readonly Dictionary<string, int> indexByItemId = new Dictionary<string, int>(StringComparer.Ordinal);
        public static int Offset { get; internal set; }
        public static int getIDfromUID(int uid) => uid-Offset;
        public static int getUIDfromID(int id) => id+Offset;
        public static GameItem getGameItemfromID(int id) => items[id];
        public static int getIndexfromItemId(string id) => indexByItemId[id];
        public static bool Register(ModItemDirectory directory, string id, Func<GameItem> factory)
        {
            if (!DirectoryMaster.Has<GameItem>(id) && directory.Add(id, factory))
                return true;

            UnityEngine.Debug.LogWarning("[More Chemical Expansions] Duplicate item ID: " + id);
            return false;
        }
        
    }
}

using System;
using System.Collections.Generic;

namespace MoreChemicalExpansions.core.items
{
    public static class ItemRegistry
    {
        private static readonly List<string> items = new List<string>();
        private static readonly Dictionary<string, int> indexByItemId = new Dictionary<string, int>(StringComparer.Ordinal);
        public static int Offset { get; internal set; }
        public static int getIDfromUID(int uid) => uid-Offset;
        public static int getUIDfromID(int id) => id+Offset;
        public static GameItem getGameItemfromID(int id) => DirectoryMaster.Item(items[id]);

        public static int getIndexfromItemId(string id)
        {
            if (!indexByItemId.ContainsKey(id)) return -1;
            return indexByItemId[id];
        }
        public static bool Register(ModItemDirectory directory, string id, Func<GameItem> factory)
        {
            if (!DirectoryMaster.Has<GameItem>(id) && directory.Add(id, factory))
                return true;

            UnityEngine.Debug.LogWarning("[More Chemical Expansions] Duplicate item ID: " + id);
            return false;
        }
        internal static void RegisterAllItems()
        {
            foreach (string id in DirectoryMaster.GetIdentifierList<GameItem>())
            {
                if (indexByItemId.ContainsKey(id)) continue;

                indexByItemId.Add(id, items.Count);
                items.Add(id);
            }
        }
    }
}

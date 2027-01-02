// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using System;
using System.Collections.Generic;

namespace MoreChemicalExpansions.core.items
{
    public static class ItemRegistry
    {
        private static readonly List<string> items = new List<string>();
        private static readonly Dictionary<string, int> indexByItemId = new Dictionary<string, int>(StringComparer.Ordinal);
        public static int Offset { get; internal set; }
        
        public static bool IsItem(int uid) => Offset > 0 && uid >= Offset && uid - Offset < items.Count;
        public static int GetId(string key)
        {
            int index = getIndexfromItemId(key);
            return index < 0 ? 0 : getUIDfromID(index);
        }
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

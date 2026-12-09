using System;
using System.Runtime.CompilerServices;
using HarmonyLib;

namespace MoreChemicalExpansions.core.machine
{
    [HarmonyPatch(typeof(SaveManager), "EncodeNode", typeof(GameItem))]
    public static class hMachineSaveHook
    {
        private static readonly ConditionalWeakTable<GameItem, Action> callbacks = new ConditionalWeakTable<GameItem, Action>();
        
        public static void Register(GameItem item, Action save)
        {
            callbacks.Add(item, save);
        }
        
        [HarmonyPrefix]
        private static void Prefix(GameItem __0)
        {
            if (callbacks.TryGetValue(__0, out Action save))
                save();
        }
    }
}
using System;
using System.Collections.Generic;
using HarmonyLib;

namespace MoreChemicalExpansions.core.chem
{
    public static class VCECompat
    {
        private static LoadedMod source;
        public static bool IsActive => source != null && source.IsEnabled;
        
        public static Func<GameItem, GameItem> StillOf;
        public static Action<GameItem, Dictionary<string, int>> AddVapour;

        internal static void Register()
        {
            source = ModLoader.Mods.Find(mod => mod.IsEnabled && mod.Manifest?.ID == "vanilla_chem_ext");
            if (IsActive)
            {
                StillOf = (Func<GameItem, GameItem>)AccessTools
                    .Method("VanillaChemExt.Condenser:StillOf", new[] { typeof(GameItem) })
                    .CreateDelegate(typeof(Func<GameItem, GameItem>));
                AddVapour = (Action<GameItem, Dictionary<string, int>>)AccessTools
                    .Method("VanillaChemExt.Condenser:AddVapour",
                        new[] { typeof(GameItem), typeof(Dictionary<string, int>) })
                    .CreateDelegate(typeof(Action<GameItem, Dictionary<string, int>>));
            }
        }
    }
}
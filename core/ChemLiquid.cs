using System;
using System.Collections;
using System.Collections.Generic;

namespace MoreChemicalExpansions.core
{
    public static class ChemLiquid
    {
        private static readonly List<Liquid> liquids = new List<Liquid>();

        public static void RegisterLiquid(Liquid liquid)
        {
            if (liquid == null || string.IsNullOrWhiteSpace(liquid.identifier) || Liquid.)
                return false;

            string suffix = liquid.identifier.ToUpperInvariant();
            if (string.IsNullOrEmpty(liquid.part)) liquid.part = "PART_" + suffix;
            if (string.IsNullOrEmpty(liquid.currentPart)) liquid.currentPart = "CURRENT_PART_" + suffix;

            Liquid.LiquidDict.Add(liquid.identifier, liquid);
            Liquid.Liquids.Add(liquid);
            if (liquid.metabolismRatePerDay > 0) Liquid.IngestableLiquids.Add(liquid);

            Registrations.Add(liquid);
            RefreshCatalog();
            return true;
        }

        public static bool TryGetBitIndex(string liquidId, out int index)
        {
            RefreshCatalog();
            if (liquidId != null && BitIndices.TryGetValue(liquidId, out index) && LiquidsByBit[index] != null)
                return true;

            index = -1;
            return false;
        }

        public static void FillPresentMask(GameItem container, BitArray destination)
        {
            if (container == null) throw new ArgumentNullException(nameof(container));
            if (destination == null) throw new ArgumentNullException(nameof(destination));

            RefreshCatalog();
            if (destination.Length != LiquidsByBit.Count)
                destination.Length = LiquidsByBit.Count;

            var tags = container.modifiedState?.dict;
            for (int bit = 0; bit < LiquidsByBit.Count; bit++)
            {
                string currentPart = LiquidsByBit[bit]?.currentPart;
                destination[bit] = tags != null && !string.IsNullOrEmpty(currentPart) &&
                    tags.TryGetValue(currentPart, out TagState tag) && tag.GetInt() > 0;
            }
        }

        public static void UnregisterOwner(string ownerModId)
        {
            if (!string.IsNullOrWhiteSpace(ownerModId))
                RemoveRegistrations(ownerModId);
        }

        internal static void Reset() => RemoveRegistrations(null);

        private static void RemoveRegistrations(string ownerModId)
        {
            for (int i = Registrations.Count - 1; i >= 0; i--)
            {
                var entry = Registrations[i];
                if (ownerModId != null && ownerModId != entry.Owner) continue;

                var liquidDict = Liquid.LiquidDict;
                if (liquidDict != null && liquidDict.TryGetValue(entry.Id, out Liquid current) &&
                    ReferenceEquals(current, entry.Liquid))
                    liquidDict.Remove(entry.Id);

                Liquid.Liquids?.Remove(entry.Liquid);
                Liquid.IngestableLiquids?.Remove(entry.Liquid);
                Registrations.RemoveAt(i);
            }
            RefreshCatalog();
        }

        private static void RefreshCatalog()
        {
            var liquids = Liquid.Liquids;
            int count = liquids?.Count ?? 0;
            if (count == ObservedLiquids.Count)
            {
                int i = 0;
                while (i < count && ReferenceEquals(liquids[i], ObservedLiquids[i])) i++;
                if (i == count) return;
            }

            // Other mods can also update Liquid.Liquids. Keep existing bit assignments on catalog changes.
            ObservedLiquids.Clear();
            for (int i = 0; i < LiquidsByBit.Count; i++)
                LiquidsByBit[i] = null;

            for (int i = 0; i < count; i++)
            {
                Liquid liquid = liquids[i];
                ObservedLiquids.Add(liquid);
                if (liquid == null || string.IsNullOrEmpty(liquid.identifier)) continue;

                if (!BitIndices.TryGetValue(liquid.identifier, out int bit))
                {
                    bit = LiquidsByBit.Count;
                    BitIndices.Add(liquid.identifier, bit);
                    LiquidsByBit.Add(liquid);
                }
                else
                {
                    LiquidsByBit[bit] = liquid;
                }
            }
            catalogVersion++;
        }
    }
}

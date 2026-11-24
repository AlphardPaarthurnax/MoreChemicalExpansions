using System;
using System.Linq;

namespace MoreChemicalExpansions.gas
{
    public static class GasStorage
    {
        private const string CapacityTag = "MCE_GAS_CAPACITY";
        private const string AmountTagPrefix = "MCE_GAS_AMOUNT_";

        // Gas ports accept items with a positive capacity in microliters.
        public static bool IsContainer(GameItem item) => GetTagAmount(item, CapacityTag) > 0;

        public static void SetCapacity(GameItem item, int capacity)
        {
            if (capacity <= 0 || capacity < GetTotal(item))
                throw new ArgumentOutOfRangeException(nameof(capacity));

            item.ModifyTag(CapacityTag, tag => tag.Enable().SetInt(capacity), true);
            item.mayThisTargetItemFunc -= MayTransfer;
            item.mayThisTargetItemFunc += MayTransfer;
            item.canThisTargetItemFunc -= CanTransfer;
            item.canThisTargetItemFunc += CanTransfer;
            item.onThisTargetItemFunc -= TransferOnDrop;
            item.onThisTargetItemFunc += TransferOnDrop;
        }
        
        public static int GetAmount(GameItem item, string gasId) => item.state.GetTag(Gas.GetAmountTagFromId(gasId)).GetInt();

        public static int GetFreeCapacity(GameItem item) => GetTagAmount(item, CapacityTag) - GetTotal(item);

        public static void SetAmount(GameItem item, string gasId, int amount)
        {
            if (amount < 0 || amount - GetAmount(item, gasId) > GetFreeCapacity(item) || !IsContainer(item))
                throw new ArgumentOutOfRangeException(nameof(amount));

            SetTagAmount(item, Gas.GetAmountTagFromId(gasId), amount);
        }

        private static bool MayTransfer(GameItem source, GameItem target) =>
            source != target && IsContainer(source) && IsContainer(target) &&
            GeneralHelper.IsItemOwned(source) && GeneralHelper.IsItemOwned(target);

        private static bool CanTransfer(GameItem source, GameItem target) =>
            PlanTransfer(source, target, out _, out _) > 0;

        private static int PlanTransfer(GameItem source, GameItem target, out string sourceTag, out string targetTag)
        {
            sourceTag = null;
            targetTag = null;
            if (!MayTransfer(source, target) ||
                !TryGetSingleGas(source, out sourceTag, out int sourceAmount) || sourceAmount == 0 ||
                !TryGetSingleGas(target, out targetTag, out _) ||
                (targetTag != null && !IsSameGas(sourceTag, targetTag)))
                return 0;

            return Math.Min(sourceAmount, GetFreeCapacity(target));
        }

        private static void TransferOnDrop(GameItem source, GameItem target)
        {
            int amount = PlanTransfer(source, target, out string sourceTag, out string targetTag);
            if (amount <= 0) return;

            string gasId = sourceTag.Substring(AmountTagPrefix.Length);
            targetTag = targetTag ?? Gas.GetAmountTagFromId(gasId) ?? sourceTag;
            var sourceParts = source.state.dict
                .Where(entry => IsAmountTag(entry.Key) && IsSameGas(entry.Key, sourceTag))
                .ToArray();

            // Older and newer tags may differ in case while representing the same gas.
            int remaining = amount;
            foreach (var part in sourceParts)
            {
                int stored = part.Value.GetInt();
                if (stored <= 0) continue;

                int moved = Math.Min(stored, remaining);
                SetTagAmount(source, part.Key, stored - moved);
                remaining -= moved;
                if (remaining == 0) break;
            }

            SetTagAmount(target, targetTag, GetTagAmount(target, targetTag) + amount);
            source.Validate();
            target.Validate();
        }

        private static bool TryGetSingleGas(GameItem item, out string gasTag, out int amount)
        {
            gasTag = null;
            amount = 0;
            foreach (var entry in item.state.dict)
            {
                int stored = entry.Value.GetInt();
                if (stored <= 0 || !IsAmountTag(entry.Key)) continue;
                if (gasTag != null && !IsSameGas(gasTag, entry.Key)) return false;

                gasTag = entry.Key;
                amount += stored;
            }

            return true;
        }

        private static int GetTotal(GameItem item)
        {
            int total = 0;
            foreach (var entry in item.state.dict)
            {
                if (IsAmountTag(entry.Key))
                    total += entry.Value.GetInt();
            }
            return total;
        }

        private static bool IsAmountTag(string tag) => tag.StartsWith(AmountTagPrefix, StringComparison.Ordinal);

        private static bool IsSameGas(string first, string second) =>
            string.Equals(first, second, StringComparison.OrdinalIgnoreCase);

        private static int GetTagAmount(GameItem item, string tag) =>
            item != null && item.state.dict.TryGetValue(tag, out TagState state) ? state.GetInt() : 0;

        private static void SetTagAmount(GameItem item, string tag, int amount) =>
            item.ModifyTag(tag, state => state.Enable().SetInt(amount), true);
    }
}

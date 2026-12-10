using System;
using MoreChemicalExpansions.core;
using MoreChemicalExpansions.core.gas;
using MoreChemicalExpansions.core.items;

namespace MoreChemicalExpansions.main.items
{
    public class TestItems
    {
        internal static void RegisterItems(ModItemDirectory directory)
        {
            RegisterPack(directory, "mce_chloro_dream_cap_extract", 2000);
            RegisterPack(directory, "mce_7_8_dichlorocaffeine", 2000);
            RegisterPack(directory, "mce_amanitine", 2000);
            RegisterPack(directory, "mce_nightcapine", 2000);
            RegisterPack(directory, "mce_dephospho_dream_cap_extract", 2000);
            RegisterPack(directory, "mce_starch_monochloride", 2000);
            RegisterPack(directory, "mce_chlorinated_lignin", 2000);
            
            for (int i = 0; i < Gas.GasCount; i++)
            {
                RegisterGasPack(directory, Gas.getGasfromID(i), 200);
            }
        }
        private static void RegisterPack(ModItemDirectory directory, string liquidId, int ml)
        {
            if (ml <= 0 || ml > int.MaxValue / 1000)
                throw new ArgumentOutOfRangeException(nameof(ml));

            string itemId = $"MCE_TestPack_{liquidId}_{ml}ml";

            ItemRegistry.Register(directory, itemId, () =>
            {
                string name = Liquid.LiquidDict.TryGetValue(
                    liquidId, out Liquid liquid)
                    ? liquid.displayName : liquidId;

                GameItem pack = ItemDirectory.CreateEmptyItem(itemId)
                    .SetSpriteAndShape("Items/items_food", "water_ration_small")
                    .SetName($"[测试] {name}补给包（{ml} mL）")
                    .SetValue(1);

                pack.SetGameItemType("WATER_RATION");

                AudioHelper.InitSoftPlasticItem(pack);
                ModHelper.SetSource(pack, Utils.ModId, Utils.ModName);

                // 允许选取物品
                pack.maySelectSlotItemFunc = (_, __, ___) => true;
                pack.canSelectSlotItemFunc = (_, __, ___) => true;

                // 判断目标容器是否可以容纳整包液体
                Func<GameItem, GameItem, bool> canPour = (source, target) =>
                    target != null
                    && GeneralHelper.IsItemOwned(source, target)
                    && !target.IsTag(WineHelper.WINE_CONTAINER_TAG)
                    && WaterHelper.CanPourVolume(target, ml);

                pack.mayThisTargetItemFunc = canPour;
                pack.canThisTargetItemFunc = canPour;

                // 向目标容器注入液体
                pack.onThisTargetItemFunc = (source, target) =>
                {
                    if (!canPour(source, target)
                        || Liquid.GetLiquidFromId(liquidId) == null)
                        return;

                    WaterHelper.AddLiquid(target, liquidId, ml * 1000);

                    AudioHelper.PourWater();
                    source.Destroy();
                };

                return pack;
            });
        }
        private static void RegisterGasPack(ModItemDirectory directory, Gas gas, int liters)
        {
            if (liters <= 0 || liters > int.MaxValue / 1_000_000)
                throw new ArgumentOutOfRangeException(nameof(liters));

            int amount = liters * 1_000_000;
            string itemId = $"MCE_TestGasPack_{gas.id}_{liters}L";

            ItemRegistry.Register(directory, itemId, () =>
            {
                GameItem pack = ItemDirectory.CreateEmptyItem(itemId)
                    .SetSpriteAndShape("Items/items_food", "water_ration_small")
                    .SetName($"[测试] {gas.displayName}补给包（{liters} L）")
                    .SetValue(1);

                pack.SetGameItemType("TOOL");

                AudioHelper.InitSoftPlasticItem(pack);
                ModHelper.SetSource(pack, Utils.ModId, Utils.ModName);

                // 允许选取物品
                pack.maySelectSlotItemFunc = (_, __, ___) => true;
                pack.canSelectSlotItemFunc = (_, __, ___) => true;

                // 判断目标气罐是否可以容纳整包气体
                Func<GameItem, GameItem, bool> canFill = (source, target) =>
                    target != null
                    && source != target
                    && GeneralHelper.IsItemOwned(source, target)
                    && GasStorage.IsContainer(target)
                    && GasStorage.GetFreeCapacity(target) >= amount;

                pack.mayThisTargetItemFunc = canFill;
                pack.canThisTargetItemFunc = canFill;

                // 向目标气罐注入气体
                pack.onThisTargetItemFunc = (source, target) =>
                {
                    if (!canFill(source, target))
                        return;

                    int current = GasStorage.GetAmount(target, gas.id);

                    GasStorage.SetAmount(target, gas.id, current + amount);

                    target.Validate();
                    AudioHelper.PourWater();
                    source.Destroy();
                };

                return pack;
            });
        }
    }
}
using MoreChemicalExpansions.core.chem;
using MoreChemicalExpansions.core.gas;
using MoreChemicalExpansions.core.items;
using static MoreChemicalExpansions.machines.MachineContent;

namespace MoreChemicalExpansions
{
    public static class Examples
    {
        private const string SampleItemId = ModId + ".example_plastic";
        private const string AmberLiquidId = "mce_example_amber_liquid";
        private const string BlueLiquidId = "mce_example_blue_liquid";
        private const string AmberPackId = ModId + ".example_amber_pack";
        private const string BluePackId = ModId + ".example_blue_pack";
        private const string NitrogenId = "nitrogen";
        private const string OxygenId = "oxygen";
        private const string NitrogenPackId = ModId + ".example_nitrogen_pack";
        private const string OxygenPackId = ModId + ".example_oxygen_pack";
        private const string GasSamplePackId = ModId + ".gas_sample_pack";
        private const int PackCapacityMl = 100;
        private const int SampleAmount = 50_000; // 微升
        private static readonly BaseGasTank Tank = new GasTank();

        private sealed class GasTank : BaseGasTank
        {
            internal GasTank() : base(
                ModId + ".gas_tank",
                (1, 4),
                (32, 128),
                "gas",
                150_000_000,
                () => Text("gas_tank_name"))
            {
            }
        }

        internal static void PrepareTankSprites(LoadedMod mod) => Tank.PrepareSprites(mod);

        internal static void RegisterLiquids()
        {
            ChemLiquid.RegisterLiquid(new Liquid
            {
                identifier = AmberLiquidId,
                displayName = Text("example_amber_liquid_name")
            }, "E7A43A");
            ChemLiquid.RegisterLiquid(new Liquid
            {
                identifier = BlueLiquidId,
                displayName = Text("example_blue_liquid_name")
            }, "26A7D9");
        }

        internal static void RegisterGases()
        {
            Gas.RegisterGas(new Gas(NitrogenId, "#82B9F4", () => Text("gas_nitrogen_name")));
            Gas.RegisterGas(new Gas(OxygenId, "#A9D986", () => Text("gas_oxygen_name")));
        }

        internal static void RegisterItems(ModItemDirectory directory)
        {
            ItemRegistry.Register(directory, SampleItemId, CreateSampleItem);
            ItemRegistry.Register(directory, AmberPackId, () => CreateLiquidPack(AmberPackId, "example_amber_pack_name", AmberLiquidId));
            ItemRegistry.Register(directory, BluePackId, () => CreateLiquidPack(BluePackId, "example_blue_pack_name", BlueLiquidId));
            ItemRegistry.Register(directory, NitrogenPackId, () => CreateGasPack(NitrogenPackId, "example_nitrogen_pack_name", NitrogenId));
            ItemRegistry.Register(directory, OxygenPackId, () => CreateGasPack(OxygenPackId, "example_oxygen_pack_name", OxygenId));
            ItemRegistry.Register(directory, GasSamplePackId, () => CreateGasPack(GasSamplePackId, "gas_sample_pack_name"));
            Tank.Register(directory, ModId, ModName);
        }

        private static GameItem CreateSampleItem()
        {
            GameItem item = ItemDirectory.CreateEmptyItem(SampleItemId);
            item.SetSpriteAndShape("Items/items_material", "printer_plastic");
            item.name = Text("example_plastic_name");
            item.SetGameItemType("MATERIAL");
            item.SetGameItemType("BASIC_MATERIAL");
            AudioHelper.InitSoftPlasticItem(item);
            ModHelper.SetSource(item, ModId, ModName);
            return item;
        }

        private static GameItem CreateLiquidPack(string id, string nameKey, string liquidId)
        {
            GameItem pack = CreatePack(id, nameKey, "example_liquid_pack_description");
            WaterHelper.InitLiquidContainerItem(pack, PackCapacityMl, 0, isGraduated: true);
            WaterHelper.AddLiquid(pack, liquidId, SampleAmount);
            return pack;
        }

        private static GameItem CreateGasPack(string id, string nameKey, string gasId = null)
        {
            GameItem pack = CreatePack(id, nameKey, "gas_sample_pack_description");
            GasStorage.SetCapacity(pack, 10_000_000);
            if (gasId != null) GasStorage.SetAmount(pack, gasId, 10_000_000);
            return pack;
        }

        private static GameItem CreatePack(string id, string nameKey, string descriptionKey)
        {
            GameItem pack = ItemDirectory.CreateEmptyItem(id);
            if (id == GasSamplePackId)
                pack.SetSpriteAndShape("Items/items_container", "bag");
            else
                pack.SetSpriteAndShape("Items/items_food", "water_ration_small");
            pack.name = Text(nameKey);
            pack.shortDescription = Text(descriptionKey);
            pack.SetGameItemType("TOOL");
            AudioHelper.InitSoftPlasticItem(pack);
            ModHelper.SetSource(pack, ModId, ModName);
            return pack;
        }
    }
}

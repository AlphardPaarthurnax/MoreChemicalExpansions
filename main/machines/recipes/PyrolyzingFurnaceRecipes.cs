using System;
using MoreChemicalExpansions.core.gas;
using MoreChemicalExpansions.core.machine;

namespace MoreChemicalExpansions.main.machines.recipes
{
    public static class PyrolyzingFurnaceRecipes
    {
        public static readonly MachineRecipe pyrolyzePolyolefin = new MachineRecipe("mce_pyrolyze_polyolefin", 100, 0,
                new[]
                {
                    ("liquid_slot", MachineRecipe.MaterialKind.Liquid, "mce_mixed_polyolefin_powder", 1, 1f)
                },
                new[]
                {
                    ("liquid_slot", MachineRecipe.MaterialKind.Liquid, "mce_pyrolysis_oil", 1, 1f)
                })
            .setProcess(machine => {
                PyrolyzingFurnace furnace = (PyrolyzingFurnace)machine;
                if (furnace.feedTemperature < 450 || furnace.feedTemperature >= 500)
                    return false;

                GameItem liquid = machine.getLiquidSlot("liquid_slot").childItem;
                
                int polyolefin = liquid.GetTagReadonly(Liquid.GetCurrentPartFromId("mce_mixed_polyolefin_powder")).GetInt();
                int pyrolysis = liquid.GetTagReadonly(Liquid.GetCurrentPartFromId("mce_pyrolysis_oil")).GetInt();
                
                int consume = Math.Min(polyolefin, Math.Min(100_000, Math.Max(2_000, (int)(polyolefin * 0.1))));
                if (consume >= 5) consume -= consume % 5;
                int produce = consume * 2 / 5;
                
                liquid.ModifyTag(Liquid.GetCurrentPartFromId("mce_mixed_polyolefin_powder"), tag => tag.Enable().SetInt(polyolefin - consume));
                liquid.ModifyTag(Liquid.GetCurrentPartFromId("mce_pyrolysis_oil"), tag => tag.Enable().SetInt(pyrolysis + produce));

                WaterFeatureHelper.UpdateWaterFeature(liquid, false);
                SpriteHelper.UpdateWaterContainerSprite(liquid);
                return true;
            });
        
        public static readonly MachineRecipe overheatPyrolyzePolyolefin = new MachineRecipe("mce_overheat_pyrolyze_polyolefin", 200, 0,
                new[]
                {
                    ("liquid_slot", MachineRecipe.MaterialKind.Liquid, "mce_mixed_polyolefin_powder", 1, 1f)
                },
                new[]
                {
                    ("gas_slot", MachineRecipe.MaterialKind.Gas, "mce_methane", 1, 1f),
                    ("gas_slot", MachineRecipe.MaterialKind.Gas, "mce_hydrogen", 1, 1f),
                    ("liquid_slot", MachineRecipe.MaterialKind.Liquid, "mce_polyaromatic_hydrocarbon", 1, 1f)
                })
            .setProcess(machine => {
                PyrolyzingFurnace furnace = (PyrolyzingFurnace)machine;
                if (furnace.feedTemperature < 500)
                    return false;

                GameItem liquid = machine.getLiquidSlot("liquid_slot").childItem;
                GameItem gas = machine.getGasSlot("gas_slot").childItem;
                
                int polyolefin = liquid.GetTagReadonly(Liquid.GetCurrentPartFromId("mce_mixed_polyolefin_powder")).GetInt();
                int phc = liquid.GetTagReadonly(Liquid.GetCurrentPartFromId("mce_polyaromatic_hydrocarbon")).GetInt();
                
                int phcUL = Math.Min(polyolefin, Math.Min(100_000, Math.Max(10_000, polyolefin / 10)));
                if (phcUL >= 10) phcUL -= phcUL % 10;
                
                liquid.ModifyTag(Liquid.GetCurrentPartFromId("mce_mixed_polyolefin_powder"), tag => tag.Enable().SetInt(polyolefin - phcUL));
                liquid.ModifyTag(Liquid.GetCurrentPartFromId("mce_polyaromatic_hydrocarbon"), tag => tag.Enable().SetInt(phc + phcUL / 10));
                
                if (gas != null)
                {
                    int storedGasUL = Math.Min(phcUL * 18_000, GasStorage.GetFreeCapacity(gas));
                    if (storedGasUL > 0)
                    {
                        int ch4UL = storedGasUL / 6;
                        if (ch4UL > 0)
                        {
                            int ch4 = GasStorage.GetAmount(gas, "mce_methane");
                            GasStorage.SetAmount(gas, "mce_methane", ch4 + ch4UL);
                        }
                        int h2 = GasStorage.GetAmount(gas, "mce_hydrogen");
                        GasStorage.SetAmount(gas, "mce_hydrogen", h2 + storedGasUL - ch4UL);
                    }
                }

                WaterFeatureHelper.UpdateWaterFeature(liquid, false);
                SpriteHelper.UpdateWaterContainerSprite(liquid);
                return true;
            });
        
        // 蒸发
        public static readonly MachineRecipe waterEvaporation = new MachineRecipe("mce_water_evaporation", 100, 0,
                new[]
                {
                    ("liquid_slot", MachineRecipe.MaterialKind.Liquid, "water", 1, 1f)
                },
                new[]
                {
                    ("gas_slot", MachineRecipe.MaterialKind.Gas, "mce_vapour", 1, 1f)
                })
            .setProcess(machine => {
                PyrolyzingFurnace furnace = (PyrolyzingFurnace)machine;
                if (furnace.feedTemperature < 100)
                    return false;

                GameItem liquid = machine.getLiquidSlot("liquid_slot").childItem;
                GameItem gas = machine.getGasSlot("gas_slot").childItem;
                
                int water = liquid.GetTagReadonly(Liquid.GetCurrentPartFromId("water")).GetInt();
                int eva = Math.Min(water, Math.Min(1_000_000, Math.Max(20_000, water / 10)));
                
                liquid.ModifyTag(Liquid.GetCurrentPartFromId("water"), tag => tag.Enable().SetInt(water - eva));
                if (gas != null)
                {
                    int stored = Math.Min(eva * 1240, GasStorage.GetFreeCapacity(gas));
                    if (stored > 0)
                    {
                        int vapour = GasStorage.GetAmount(gas, "mce_vapour");
                        GasStorage.SetAmount(gas, "mce_vapour", vapour + stored);
                    }
                }
                WaterFeatureHelper.UpdateWaterFeature(liquid, false);
                SpriteHelper.UpdateWaterContainerSprite(liquid);
                return true;
            });
        public static readonly MachineRecipe alcoholEvaporation = new MachineRecipe("mce_alcohol_evaporation", 100, 0,
                new[]
                {
                    ("liquid_slot", MachineRecipe.MaterialKind.Liquid, "alcohol", 1, 1f)
                },
                new[]
                {
                    ("gas_slot", MachineRecipe.MaterialKind.Gas, "mce_ethanol_vapor", 1, 1f)
                })
            .setProcess(machine => {
                PyrolyzingFurnace furnace = (PyrolyzingFurnace)machine;
                if (furnace.feedTemperature < 78.37)
                    return false;

                GameItem liquid = machine.getLiquidSlot("liquid_slot").childItem;
                GameItem gas = machine.getGasSlot("gas_slot").childItem;
                
                int alcohol = liquid.GetTagReadonly(Liquid.GetCurrentPartFromId("alcohol")).GetInt();
                int eva = Math.Min(alcohol, Math.Min(1_000_000, Math.Max(20_000, alcohol / 10)));
                
                liquid.ModifyTag(Liquid.GetCurrentPartFromId("alcohol"), tag => tag.Enable().SetInt(alcohol - eva));
                if (gas != null)
                {
                    int stored = Math.Min(eva * 380, GasStorage.GetFreeCapacity(gas));
                    if (stored > 0)
                    {
                        int ethanol = GasStorage.GetAmount(gas, "mce_ethanol_vapor");
                        GasStorage.SetAmount(gas, "mce_ethanol_vapor", ethanol + stored);
                    }
                }
                WaterFeatureHelper.UpdateWaterFeature(liquid, false);
                SpriteHelper.UpdateWaterContainerSprite(liquid);
                return true;
            });
        public static readonly MachineRecipe lipobondAgentEvaporation = new MachineRecipe("mce_lipobond_agent_evaporation", 100, 0,
                new[]
                {
                    ("liquid_slot", MachineRecipe.MaterialKind.Liquid, "lipobond_agent", 1, 1f)
                },
                new[]
                {
                    ("gas_slot", MachineRecipe.MaterialKind.Gas, "mce_lipobond_agent_vapor", 1, 1f)
                })
            .setProcess(machine => {
                PyrolyzingFurnace furnace = (PyrolyzingFurnace)machine;
                if (furnace.feedTemperature < 55)
                    return false;

                GameItem liquid = machine.getLiquidSlot("liquid_slot").childItem;
                GameItem gas = machine.getGasSlot("gas_slot").childItem;
                
                int lipobond_agent = liquid.GetTagReadonly(Liquid.GetCurrentPartFromId("lipobond_agent")).GetInt();
                int eva = Math.Min(lipobond_agent, Math.Min(1_000_000, Math.Max(20_000, lipobond_agent / 10)));
                
                liquid.ModifyTag(Liquid.GetCurrentPartFromId("lipobond_agent"), tag => tag.Enable().SetInt(lipobond_agent - eva));
                if (gas != null)
                {
                    int stored = Math.Min(eva * 62, GasStorage.GetFreeCapacity(gas));
                    if (stored > 0)
                    {
                        int vapor = GasStorage.GetAmount(gas, "mce_lipobond_agent_vapor");
                        GasStorage.SetAmount(gas, "mce_lipobond_agent_vapor", vapor + stored);
                    }
                }
                WaterFeatureHelper.UpdateWaterFeature(liquid, false);
                SpriteHelper.UpdateWaterContainerSprite(liquid);
                return true;
            });
    }
}
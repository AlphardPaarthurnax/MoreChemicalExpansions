using MoreChemicalExpansions.core;
using MoreChemicalExpansions.core.chem;

namespace MoreChemicalExpansions.main.liquids
{
    public class ABSLiquids
    {
        internal static void RegisterLiquids()
        {
            ChemLiquid.RegisterLiquid(new Liquid { 
                identifier = "mce_cl_chemical_contaminant",
                displayName = Utils.Text("mce.cl_chemical_contaminant.name"),
                particleSize = 3,
                filterVolumeRemoved = 1_000,
                filterDurabilityUsage = 2,
                filterMinimumPurity = 0.0
            }, "C7D18A",6);
            
            ChemLiquid.RegisterLiquid(new Liquid { 
                identifier = "mce_basic_sediment",
                displayName = Utils.Text("mce.basic_sediment.name"),
                particleSize = 10,
                filterVolumeRemoved = 1_000,
                filterDurabilityUsage = 2,
                filterMinimumPurity = 0.0
            }, "7A8A82",4);
            
            ChemLiquid.RegisterLiquid(new Liquid { 
                identifier = "mce_metal_salt",
                displayName = Utils.Text("mce.metal_salt.name"),
                particleSize = 20,
                filterVolumeRemoved = 1_000,
                filterDurabilityUsage = 2,
                filterMinimumPurity = 0.0
            }, "601A12",4);
            
            ChemLiquid.RegisterLiquid(new Liquid { 
                identifier = "mce_mixed_polyolefin_powder",
                displayName = Utils.Text("mce.mixed_polyolefin_powder.name"),
                particleSize = 17,
                filterVolumeRemoved = 1_000,
                filterDurabilityUsage = 2,
                filterMinimumPurity = 0.0
            }, "D8D6CC",1);
            
            ChemLiquid.RegisterLiquid(new Liquid {
                identifier = "mce_pyrolysis_oil",
                displayName = Utils.Text("mce.pyrolysis_oil.name"),
                particleSize = 5,
                filterVolumeRemoved = 1_000,
                filterDurabilityUsage = 2,
                filterMinimumPurity = 0d
            }, "FE7800", 3);
        }
    }
}
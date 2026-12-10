using MoreChemicalExpansions.core;
using MoreChemicalExpansions.core.chem;

namespace MoreChemicalExpansions.main.liquids
{
    public class VanillaExtLiquids
    {
        internal static void RegisterLiquids()
        {
            // 氯代梦帽菇素
            ChemLiquid.RegisterLiquid(new Liquid { 
                identifier = "mce_chloro_dream_cap_extract",
                displayName = Utils.Text("mce.chloro_dream_cap_extract.name"),
                particleSize = 5
            }, "FFFFFF",1);
            
            // 7,8-二氯咖啡因
            ChemLiquid.RegisterLiquid(new Liquid { 
                identifier = "mce_7_8_dichlorocaffeine",
                displayName = Utils.Text("mce.7_8_dichlorocaffeine.name"),
                particleSize = 5
            }, "FFE6C1",1);
            
            // 蝇蕈素
            ChemLiquid.RegisterLiquid(new Liquid { 
                identifier = "mce_amanitine",
                displayName = Utils.Text("mce.amanitine.name"),
                particleSize = 5
            }, "E3D0A6",1);
            
            // 梦魇帽碱
            ChemLiquid.RegisterLiquid(new Liquid { 
                identifier = "mce_nightcapine",
                displayName = Utils.Text("mce.nightcapine.name"),
                particleSize = 5
            }, "EDED7B",1);
            
            // 脱磷酸梦帽菇素
            ChemLiquid.RegisterLiquid(new Liquid { 
                identifier = "mce_dephospho_dream_cap_extract",
                displayName = Utils.Text("mce.dephospho_dream_cap_extract.name"),
                particleSize = 5
            }, "BFE0FF",1);
            
            // 淀粉单氯化物
            ChemLiquid.RegisterLiquid(new Liquid { 
                identifier = "mce_starch_monochloride",
                displayName = Utils.Text("mce.starch_monochloride.name"),
                particleSize = 5
            }, "FEFCBE",1);
            
            // 氯代木质素
            ChemLiquid.RegisterLiquid(new Liquid { 
                identifier = "mce_chlorinated_lignin",
                displayName = Utils.Text("mce.chlorinated_lignin.name"),
                particleSize = 5
            }, "C68E3D",1);
        }
    }
}
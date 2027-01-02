using System;
using System.Collections.Generic;
using MoreChemicalExpansions.core.gas;

namespace MoreChemicalExpansions.core
{
    public class Material
    {
        public readonly Liquid liquid;
        public readonly Liquid solid;
        public readonly Gas gas;

        public readonly double melt;
        public readonly double boil;

        private readonly int id;
        private readonly string tagid;

        /** 是否作为固体导入 */
        private readonly bool importIsSolid;

        public int getSolidId() => id + 1;
        public int getLiquidId() => id;
        public int getGasId() => id + 2;

        public string getSolidTag() => importIsSolid ? tagid : "mce.solid." + tagid;
        public string getLiquidTag() => importIsSolid ? "mce.liquid." + tagid : tagid;
        public string getGasTag() => "mce.gas." + tagid;

        
        public Material(string tagid, double melt, double boil, string liquidColor, string solidColor, string gasColor, int liquidPSize, int solidPSize, Liquid original, bool isSolid)
        {
            if (Materials.Locked) throw new InvalidOperationException("In Locked");
            
            this.tagid = tagid;
            this.melt = melt;
            this.boil = boil;

            importIsSolid = isSolid;

            liquid = original != null && !isSolid ? original : new Liquid {
                    identifier = getLiquidTag(),
                    part = getLiquidTag(),
                    currentPart = getLiquidTag(),
                    displayName = Utils.Text("mce.liquid." + tagid + ".name"),
                    particleSize = liquidPSize,
                    color = liquidColor,
                    isEvaporative = !double.IsNaN(boil),
                    boilingPoint = boil
                };
            solid = isSolid ? original : new Liquid {
                    identifier = getSolidTag(),
                    part = getSolidTag(),
                    currentPart = getSolidTag(),
                    displayName = Utils.Text("mce.solid." + tagid + ".name"),
                    particleSize = solidPSize,
                    color = solidColor
                };
            gas = new Gas(getGasTag(), gasColor, () => Utils.Text("mce.gas." + tagid + ".name"));
            
            if (original == null || isSolid)
            {
                Liquid.LiquidDict.Add(liquid.identifier, liquid);
                Liquid.Liquids.Add(liquid);
            }
            if (original == null || !isSolid)
            {
                Liquid.LiquidDict.Add(solid.identifier, solid);
                Liquid.Liquids.Add(solid);
            }
            
            id = Materials.MaxId + 1;
            Materials.Add(this);
        }
        public Material(string tagid, double melt, double boil, string liquidColor, string solidColor, string gasColor, int liquidPSize, int solidPSize)
            : this(tagid, melt, boil, liquidColor, solidColor, gasColor, liquidPSize, solidPSize, null, false) { }
        public Material(string tagid, double melt, double boil, string color, int liquidPSize, int solidPSize)
            : this(tagid, melt, boil, color, color, color, liquidPSize, solidPSize) { }
        /** 从已有原版流体创建材料 */
        public Material(Liquid liquid, double melt, double boil, bool isSolid, string otherColor, string gasColor, int? otherPSize)
            : this(liquid.identifier, melt, boil, otherColor ?? liquid.color, otherColor ?? liquid.color, gasColor ?? liquid.color, otherPSize ?? liquid.particleSize, otherPSize ?? liquid.particleSize, liquid, isSolid) { }
        public Material(Liquid liquid, double melt, double boil, bool isSolid, int? otherPSize)
            : this(liquid, melt, boil, isSolid, null,null, otherPSize) { }
        public Material(Liquid liquid, double melt, double boil, bool isSolid, string otherColor, string gasColor)
            : this(liquid, melt, boil, isSolid, otherColor, gasColor, null) { }
        public Material(Liquid liquid, double melt, double boil, bool isSolid)
            : this(liquid, melt, boil, isSolid, null) { }
    }

    public class Materials
    {
        private static readonly List<Material> materials = new List<Material>();
        public static readonly IReadOnlyList<Material> ROMaterials = materials.AsReadOnly();
        
        private static readonly Dictionary<string, int> ids = new Dictionary<string, int>(StringComparer.Ordinal);
        
        public static int MaxId => materials.Count * 3;
        public static bool Locked { get; private set; }
        
        internal static void Add(Material material) { 
            ids.Add(material.liquid.identifier, material.getLiquidId());
            ids.Add(material.solid.identifier, material.getSolidId());
            ids.Add(material.gas.tag, material.getGasId());
            if (material.liquid.currentPart != material.liquid.identifier) 
                ids.Add(material.liquid.currentPart, material.getLiquidId());
            if (material.solid.currentPart != material.solid.identifier)
                ids.Add(material.solid.currentPart, material.getSolidId());
            materials.Add(material);
        }

        public static int GetId(string key) => ids.TryGetValue(key, out int id) ? id : 0;
        public static Material GetMaterial(int id) => id > 0 && id <= MaxId ? materials[(id - 1) / 3] : null;
        public static Material GetMaterial(string key) => GetMaterial(GetId(key));
        
        public static bool IsLiquid(int id) => id > 0 && id <= MaxId && id % 3 == 1;
        public static bool IsSolid(int id) => id > 0 && id <= MaxId && id % 3 == 2;
        public static bool IsGas(int id) => id > 0 && id <= MaxId && id % 3 == 0;
        
        public static void Lock() => Locked = true;
    }
}
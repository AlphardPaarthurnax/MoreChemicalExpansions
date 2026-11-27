using System;
using System.Collections.Generic;
using MoreChemicalExpansions.core.chem;
using MoreChemicalExpansions.core.gas;
using MoreChemicalExpansions.core.items;

namespace MoreChemicalExpansions.core.machine
{
    public class MachineRecipe : IEquatable<MachineRecipe>
    {
        public enum MaterialKind { Item, Liquid, Gas, ERROR}
        
        public string id { get; }
        public int priority { get; private set; }
        public int workload { get; private set; }
        private readonly List<(string slot, int id, int amount, float probability)> materials = new List<(string slot, int id, int amount, float probability)>();
        private readonly List<(string slot, int id, int amount, float probability)> outcomes =  new List<(string slot, int id, int amount, float probability)>();
        
        public MachineRecipe(string id, int priority, int workload, 
            (string slot, MaterialKind kind, string id, int amount, float probability)[] materials, 
            (string slot, MaterialKind kind, string id, int amount, float probability)[] outcomes)
        {
            if (string.IsNullOrWhiteSpace(id) || workload < 0 || outcomes.Length == 0)
                throw new ArgumentException("A recipe needs an ID, positive work and at least one outcome.");

            this.id = id;
            this.workload = workload;
            this.priority = priority;

            foreach ((string slot, MaterialKind kind, string id, int amount, float probability) material in materials)
            {
                if (material.kind == MaterialKind.Item) {
                    int itemId = ItemRegistry.getIndexfromItemId(material.id);
                    if (itemId <= -1) throw new ArgumentException($"Recipe '{id}' cannot resolve {material.kind} ID '{material.id ?? "<null>"}' in slot '{material.slot}'.");
                    this.materials.Add((material.slot, ItemRegistry.getUIDfromID(itemId), material.amount, material.probability));
                } else if (material.kind == MaterialKind.Liquid) {
                    int liquidId = ChemLiquid.GetIndexByLiquidId(material.id);
                    if (liquidId < 0) throw new ArgumentException($"Recipe '{id}' cannot resolve {material.kind} ID '{material.id ?? "<null>"}' in slot '{material.slot}'.");
                    this.materials.Add((material.slot, ChemLiquid.getUIDfromID(liquidId), material.amount, material.probability));
                } else if (material.kind == MaterialKind.Gas) {
                    int gasId = Gas.getIDfromStringId(material.id);
                    if (gasId <= -1) throw new ArgumentException($"Recipe '{id}' cannot resolve {material.kind} ID '{material.id ?? "<null>"}' in slot '{material.slot}'.");
                    this.materials.Add((material.slot, Gas.getUIDfromID(gasId), material.amount, material.probability));
                }
            }
            foreach ((string slot, MaterialKind kind, string id, int amount, float probability) outcome in outcomes)
            {
                if (outcome.kind == MaterialKind.Item) {
                    int itemId = ItemRegistry.getIndexfromItemId(outcome.id);
                    if (itemId <= -1) throw new ArgumentException($"Recipe '{id}' cannot resolve {outcome.kind} ID '{outcome.id ?? "<null>"}' in slot '{outcome.slot}'.");
                    this.outcomes.Add((outcome.slot, ItemRegistry.getUIDfromID(itemId), outcome.amount, outcome.probability));
                } else if (outcome.kind == MaterialKind.Liquid) {
                    int liquidId = ChemLiquid.GetIndexByLiquidId(outcome.id);
                    if (liquidId < 0) throw new ArgumentException($"Recipe '{id}' cannot resolve {outcome.kind} ID '{outcome.id ?? "<null>"}' in slot '{outcome.slot}'.");
                    this.outcomes.Add((outcome.slot, ChemLiquid.getUIDfromID(liquidId), outcome.amount, outcome.probability));
                } else if (outcome.kind == MaterialKind.Gas) {
                    int gasId = Gas.getIDfromStringId(outcome.id);
                    if (gasId <= -1) throw new ArgumentException($"Recipe '{id}' cannot resolve {outcome.kind} ID '{outcome.id ?? "<null>"}' in slot '{outcome.slot}'.");
                    this.outcomes.Add((outcome.slot, Gas.getUIDfromID(gasId), outcome.amount, outcome.probability));
                }
            }
        }

        public bool matchRecipe(Dictionary<string, Dictionary<int, int>> inventory)
        {
            foreach ((string slot, int id, int amount, float probability) material in materials)
            {
                
            }
        }
        
        
        
        public bool Equals(MachineRecipe other)
        {
            return other != null && string.Equals(id, other.id, StringComparison.Ordinal);
        }
    }
}

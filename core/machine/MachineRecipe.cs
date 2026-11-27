using System;
using System.Collections.Generic;
using MoreChemicalExpansions.core.gas;

namespace MoreChemicalExpansions.core.machine
{
    public class MachineRecipe : IEquatable<MachineRecipe>
    {
        public enum MaterialKind { Item, Liquid, Gas }
        
        public string id { get; }
        public int priority { get; private set; }
        public int workload { get; private set; }
        private readonly (string slot, MaterialKind kind, string id, int amount, float probability)[] materials;
        private readonly (string slot, MaterialKind kind, string id, int amount, float probability)[] outcomes;
        
        public MachineRecipe(string id, int priority, int workload, 
            (string slot, MaterialKind kind, string id, int amount, float probability)[] materials, 
            (string slot, MaterialKind kind, string id, int amount, float probability)[] outcomes)
        {
            if (string.IsNullOrWhiteSpace(id) || workload < 0 || outcomes.Length == 0)
                throw new ArgumentException("A recipe needs an ID, positive work and at least one outcome.");

            this.id = id;
            this.workload = workload;
            this.priority = priority;
            this.materials = materials;
            this.outcomes = outcomes;

            new MachineRecipe("id", 1, 10, 
                new[] { ("a", MaterialKind.Item, "a", 10, 1.1f) },
                new[] { ("a", MaterialKind.Item, "a", 10, 1.1f) });
        }

        public bool matchRecipe(Dictionary<string, Dictionary<string, int>> inventory)
        {
            
        }
        
        
        
        public bool Equals(MachineRecipe other)
        {
            return other != null && string.Equals(id, other.id, StringComparison.Ordinal);
        }
    }
}

using System;
using System.Collections.Generic;

namespace MoreChemicalExpansions.gas
{
    public sealed class Gas
    {
        private static readonly Dictionary<string, Gas> gasById = new Dictionary<string, Gas>(StringComparer.Ordinal);
        public string id { get; }
        public string tag { get; }
        
        public Gas(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("A gas needs an id.", nameof(id));
            
            this.id = id;
            tag = "MCE_GAS_AMOUNT_" + id;
        }

        public static bool RegisterGas(Gas gas)
        {
            if (gas == null) return false;

            string id = gas.id.ToUpperInvariant();
            if (gasById.ContainsKey(id)) return false;
            
            gasById.Add(id, gas);
            return true;
        }

        public static Gas GetGasFromId(string gasId)
        {
            if(gasId == null) return null;
            return gasById.TryGetValue(gasId.ToUpperInvariant(), out Gas result) ? result : null;
        }

        public static string GetAmountTagFromId(string gasId)
        {
            return GetGasFromId(gasId)?.tag;
        }
    }
}

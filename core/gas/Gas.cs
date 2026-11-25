using System;
using System.Collections.Generic;

namespace MoreChemicalExpansions.gas
{
    public sealed class Gas
    {
        /** 气体集 */
        private static readonly Dictionary<string, Gas> gasById = new Dictionary<string, Gas>(StringComparer.Ordinal);
        public string id { get; }
        public string tag { get; }
        public string color { get; }
        
        /** <para>容器中TagSystem承载数值</para>
         * <para>因此有Tag MCE_GAS_CAPACITY 标志其为气体容器且记录大小</para>
         * <para>气体为容器所携带的Tag-数量</para>
         * <para>气体定义记录 id、tag 和可选的显示颜色</para>
         */ 
        public Gas(string id, string color)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("A gas needs an id.", nameof(id));
            this.id = id.ToUpperInvariant();
            tag = "MCE_GAS_AMOUNT_" + this.id;
            this.color = color;
        }
        /** 注册 */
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

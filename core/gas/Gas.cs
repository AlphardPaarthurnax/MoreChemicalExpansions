// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using System;
using System.Collections.Generic;

namespace MoreChemicalExpansions.core.gas
{
    public sealed class Gas
    {
        /** 气体集 */
        private static readonly List<Gas> gases = new List<Gas>();
        private static readonly Dictionary<string, int> indexByGasId = new Dictionary<string, int>(StringComparer.Ordinal);
        private static bool registrationLocked;
        internal static int GasCount => gases.Count;
        private readonly Func<string> getDisplayName;
        public string id { get; }
        public string tag { get; }
        public string color { get; }
        public string displayName => getDisplayName?.Invoke() ?? id;
        public static int getIDfromUID(int uid) => uid - 1;
        public static int getUIDfromID(int id) => id + 1;
        public static Gas getGasfromID(int id) => gases[id];
        public static int getIDfromStringId(string id)
        {
            if (!indexByGasId.ContainsKey(id.ToUpperInvariant())) return -1;
            return indexByGasId[id.ToUpperInvariant()];
        }
        /** <para>容器中TagSystem承载数值</para>
         * <para>因此有Tag MCE_GAS_CAPACITY 标志其为气体容器且记录大小</para>
         * <para>气体为容器所携带的Tag-数量</para>
         * <para>气体定义记录 id、tag、显示颜色和显示名称</para>
         */ 
        public Gas(string id, string color, Func<string> getDisplayName)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("A gas needs an id.", nameof(id));
            this.id = id.ToUpperInvariant();
            tag = "MCE_GAS_AMOUNT_" + this.id;
            this.color = color;
            this.getDisplayName = getDisplayName;
        }
        /** 注册 */
        public static bool RegisterGas(Gas gas)
        {
            if (registrationLocked || gas == null) return false;

            if (indexByGasId.ContainsKey(gas.id)) return false;

            indexByGasId.Add(gas.id, gases.Count);
            gases.Add(gas);
            return true;
        }
        public static Gas GetGasFromId(string gasId)
        {
            if(gasId == null) return null;
            return indexByGasId.TryGetValue(gasId.ToUpperInvariant(), out int result) ? gases[result] : null;
        }
        internal static string GetGasName(string gasId) => GetGasFromId(gasId)?.displayName ?? gasId;

        public static string GetAmountTagFromId(string gasId)
        {
            return GetGasFromId(gasId)?.tag;
        }
        public static void endRegisterPhase() { registrationLocked = true; }
    }
}

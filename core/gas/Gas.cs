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
        public readonly string tag;
        public readonly string color;
        public readonly Func<string> getDisplayName;
        public Gas(string tag, string color, Func<string> getDisplayName)
        {
            this.tag = tag;
            this.color = "#" + color;
            this.getDisplayName = getDisplayName;
        }
    }
}

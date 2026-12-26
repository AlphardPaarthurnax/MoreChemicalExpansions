// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using System;
using System.Globalization;

namespace MoreChemicalExpansions.core.ui
{
    public sealed class NumberText
    {
        private const int MaxDisplayDigits = 15;
        private readonly double min;
        private readonly double max;
        private readonly string format;

        public MachineryText Element { get; }
        public int Digits { get; }
        public int DecimalPlaces { get; }
        public double Value { get; private set; }

        public NumberText(int digits, int fontSize = 12, bool negativity = false, double initialValue = 0d, int decimalPlaces = 0)
        {
            if (digits <= 0 || digits > MaxDisplayDigits) throw new ArgumentOutOfRangeException(nameof(digits));
            if (decimalPlaces < 0 || decimalPlaces > MaxDisplayDigits - digits) throw new ArgumentOutOfRangeException(nameof(decimalPlaces));

            Digits = digits;
            DecimalPlaces = decimalPlaces;
            max = Math.Pow(10d, Digits) - Math.Pow(10d, -DecimalPlaces);
            min = negativity ? -max : 0d;
            format = new string('0', Digits);
            if (DecimalPlaces > 0)
                format += "." + new string('0', DecimalPlaces);

            Element = new MachineryText(string.Empty, fontSize);
            SetValue(initialValue);
        }

        public void SetValue(double value)
        {
            Value = double.IsNaN(value) ? 0d : Math.Max(min, Math.Min(max, value));
            double rounded = Math.Round(Value, DecimalPlaces);
            string text = (rounded == 0d ? 0d : rounded).ToString(format, CultureInfo.InvariantCulture);
            if (Element.GetText() != text)
                Element.SetText(text);
        }
    }
}

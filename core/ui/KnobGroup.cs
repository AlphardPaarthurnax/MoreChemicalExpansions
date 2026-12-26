// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using System;
using System.Globalization;
using UnityEngine;

namespace MoreChemicalExpansions.core.ui
{
    public sealed class KnobGroup
    {
        private const int MaxDigits = 15;
        private readonly Knob[] knobs;
        private readonly double scale;
        private readonly double min;
        private readonly double max;
        private readonly string displayFormat;

        public GridPixelElement Element { get; }
        public int KnobCount => knobs.Length;

        public double Value
        {
            get
            {
                double digits = 0d;
                foreach (Knob knob in knobs)
                    digits = digits * 10d + knob.Value;
                return digits / scale;
            }
        }
        public string DisplayText => Value.ToString(displayFormat, CultureInfo.InvariantCulture);
        public event Action<double> ValueChanged;
        public KnobGroup(Sprite[] frames, double min, double max, int integerDigits = 3, int decimalPlaces = 1, int columns = 2)
        {
            if (frames == null || frames.Length != 10)
                throw new ArgumentException("Ten digit sprites are required.", nameof(frames));
            if (integerDigits < 0 || integerDigits > MaxDigits)
                throw new ArgumentOutOfRangeException(nameof(integerDigits));
            if (decimalPlaces < 0 || decimalPlaces > MaxDigits - integerDigits)
                throw new ArgumentOutOfRangeException(nameof(decimalPlaces));
            if (columns < 1)
                throw new ArgumentOutOfRangeException(nameof(columns));

            int knobCount = integerDigits + decimalPlaces;
            if (knobCount == 0)
                throw new ArgumentException("At least one digit is required.", nameof(integerDigits));

            scale = Math.Pow(10d, decimalPlaces);
            double representableMax = (Math.Pow(10d, knobCount) - 1d) / scale;
            ValidateLimit(min, representableMax, nameof(min));
            ValidateLimit(max, representableMax, nameof(max));
            if (min > max)
                throw new ArgumentOutOfRangeException(nameof(max));

            this.min = min;
            this.max = max;

            displayFormat = new string('0', Math.Max(1, integerDigits));
            if (decimalPlaces > 0)
                displayFormat += "." + new string('0', decimalPlaces);

            knobs = new Knob[knobCount];
            int columnCount = Math.Min(knobCount, columns);
            int rowCount = (knobCount + columnCount - 1) / columnCount;
            Element = new GridPixelElement(columnCount, rowCount);

            for (int i = 0; i < knobCount; i++)
            {
                Knob knob = new Knob(frames);
                knobs[i] = knob;
                knob.ValueChanged += _ => OnKnobChanged();
                Element.AttachPos(knob.Element, i % columnCount, i / columnCount);
            }

            SetKnobs(min);
        }
        private void OnKnobChanged()
        {
            double value = Value;
            double clamped = Math.Max(min, Math.Min(max, value));
            if (clamped != value)
                SetKnobs(clamped);

            ValueChanged?.Invoke(Value);
        }
        public void SetKnobs(double value)
        {
            double digits = Math.Round(value * scale);
            for (int i = knobs.Length - 1; i >= 0; i--)
            {
                knobs[i].SetValue((int)(digits % 10d));
                digits = Math.Floor(digits / 10d);
            }
        }
        private void ValidateLimit(double value, double representableMax, string parameter)
        {
            if (!(value >= 0d && value <= representableMax)
                || Math.Round(value * scale) / scale != value)
                throw new ArgumentOutOfRangeException(parameter);
        }
    }
}
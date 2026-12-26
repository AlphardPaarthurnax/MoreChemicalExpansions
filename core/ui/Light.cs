// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using System;
using UnityEngine;

namespace MoreChemicalExpansions.core.ui
{
    public class Light
    {
        private readonly Sprite offSprite;
        private readonly Sprite onSprite;
        public SpritePixelElement Element { get; }
        public bool IsOn { get; private set; }

        public Light(Sprite offSprite, Sprite onSprite, bool initiallyOn = false)
        {
            if (offSprite == null) throw new ArgumentNullException(nameof(offSprite));
            if (onSprite == null) throw new ArgumentNullException(nameof(onSprite));

            this.offSprite = offSprite;
            this.onSprite = onSprite;
            Element = new SpritePixelElement("Window/machinery", "radio_off");

            IsOn = initiallyOn;
            Element.SetSprite(IsOn ? onSprite : offSprite);
            Element.Validate();
        }

        public void SetState(bool on)
        {
            IsOn = on;
            Element.SetSprite(IsOn ? onSprite : offSprite);
        }
    }
}
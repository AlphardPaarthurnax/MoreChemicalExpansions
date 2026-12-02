using System;
using UnityEngine;

namespace MoreChemicalExpansions.core.ui
{
    public sealed class ToggleButton
    {
        private readonly Sprite offSprite;
        private readonly Sprite onSprite;
        public MachineryButton Element { get; }
        public bool IsOn { get; private set; }
        public event Action<bool> Toggled;
        
        public ToggleButton(Sprite offSprite, Sprite onSprite, int size = 16, bool initiallyOn = false)
        {
            if (offSprite == null) throw new ArgumentNullException(nameof(offSprite));
            if (onSprite == null) throw new ArgumentNullException(nameof(onSprite));
            
            this.offSprite = offSprite;
            this.onSprite = onSprite;
            IsOn = initiallyOn;

            Element = new MachineryButton(initiallyOn ? onSprite : offSprite, null, null, null, OnClick);
            Element.SetSize(size, size);
        }
        private void OnClick()
        {
            SetState(!IsOn);
            Toggled?.Invoke(IsOn);
        }
        public void SetState(bool on)
        {
            IsOn = on;
            Element.SetFaceSprites(on ? onSprite : offSprite);
        }
    }
}
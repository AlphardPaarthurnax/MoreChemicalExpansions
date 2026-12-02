using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MoreChemicalExpansions.core.ui
{
    public sealed class Knob
    {
        private readonly Sprite[] frames;
        public MachineryButton Element { get; }
        public int Value { get; private set; }
        public event Action<int> ValueChanged;

        public Knob(Sprite[] frames, int size = 32, int initialValue = 0)
        {
            if (frames == null || frames.Length == 0) throw new ArgumentException("At least 1 frame is required.", nameof(frames));

            this.frames = frames;
            Element = new MachineryButton(frames[0], null, null, null);
            Element.SetSize(size, size);
            SetValue(initialValue);

            TreeNodeRender face = Element.handler.transform.GetChild(0).GetComponent<TreeNodeRender>();
            face.eventHandler.mouseClickFunc.Add(OnPointerClick);
        }

        public void SetValue(int value)
        {
            int next = Math.Max(0, Math.Min(frames.Length - 1, value));
            if (next == Value) return;

            Value = next;
            Element.SetFaceSprites(frames[Value]);
        }

        private bool OnPointerClick(PointerEventData data)
        {
            if (Element.isDisabled) return false;

            int step = 0;
            switch (data.button)
            {
                case PointerEventData.InputButton.Left:
                    step = 1;
                    break;
                case PointerEventData.InputButton.Right:
                    step = -1;
                    break;
            }

            int previous = Value;
            SetValue(previous + step);
            if (Value != previous)
                ValueChanged?.Invoke(Value);

            return true;
        }
    }
}
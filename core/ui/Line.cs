using System;
using UnityEngine;

namespace MoreChemicalExpansions.core.ui
{
    public sealed class Line
    {
        private readonly Color32 color;
        private readonly int thickness;
        private readonly bool dashed;

        public Line(Color32 color, int thickness = 1, bool dashed = false)
        {
            if (thickness < 1)
                throw new ArgumentOutOfRangeException(nameof(thickness));

            this.color = color;
            this.thickness = thickness;
            this.dashed = dashed;
        }

        public void Draw(PixelCanvas canvas, Vector2[] points, RectInt? clip = null)
        {
            int dashLength = dashed ? 5 : 0;
            int gapLength = dashed ? 3 : 0;

            for (int i = 1; i < points.Length; i++)
            {
                canvas.DrawLine(points[i - 1], points[i], color, thickness, clip, dashLength, gapLength);
            }
        }
    }
}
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
    public sealed class PCHIPLine
    {
        private readonly Color32 color;
        private readonly int thickness;

        public PCHIPLine(Color32 color, int thickness = 1)
        {
            if (thickness < 1)
                throw new ArgumentOutOfRangeException(nameof(thickness));

            this.color = color;
            this.thickness = thickness;
        }
        public void Draw(PixelCanvas canvas, Vector2[] points, RectInt? clip = null)
        {
            if (canvas == null)
                throw new ArgumentNullException(nameof(canvas));
            if (points == null)
                throw new ArgumentNullException(nameof(points));
            if (points.Length < 2)
                return;

            for (int i = 0; i < points.Length; i++)
            {
                Vector2 point = points[i];
                if (float.IsNaN(point.x) || float.IsInfinity(point.x) ||
                    float.IsNaN(point.y) || float.IsInfinity(point.y))
                    throw new ArgumentException("Point coordinates must be finite.", nameof(points));
                if (i > 0 && point.x <= points[i - 1].x)
                    throw new ArgumentException("Point X coordinates must be strictly increasing.", nameof(points));
            }

            if (points.Length == 2)
            {
                canvas.DrawLine(points[0], points[1], color, thickness, clip);
                return;
            }

            double startSlope = GetTangent(points, 0);
            for (int i = 0; i < points.Length - 1; i++)
            {
                double endSlope = GetTangent(points, i + 1);
                DrawSegment(canvas, points[i], points[i + 1], startSlope, endSlope, clip);
                startSlope = endSlope;
            }
        }
        private static double GetTangent(Vector2[] points, int index)
        {
            int last = points.Length - 1;
            if (index == 0)
                return GetEndTangent(points[0], points[1], points[2]);
            if (index == last)
                return GetEndTangent(points[last], points[last - 1], points[last - 2]);

            Vector2 left = points[index - 1];
            Vector2 middle = points[index];
            Vector2 right = points[index + 1];
            double h0 = (double)middle.x - left.x;
            double h1 = (double)right.x - middle.x;
            double d0 = ((double)middle.y - left.y) / h0;
            double d1 = ((double)right.y - middle.y) / h1;

            // 平台和局部极值的切线为水平。
            if (d0 == 0d || d1 == 0d || Math.Sign(d0) != Math.Sign(d1))
                return 0d;

            double w0 = 2d * h1 + h0;
            double w1 = h1 + 2d * h0;
            return (w0 + w1) / (w0 / d0 + w1 / d1);
        }
        private static double GetEndTangent(Vector2 end, Vector2 adjacent, Vector2 next)
        {
            double dx0 = (double)adjacent.x - end.x;
            double dx1 = (double)next.x - adjacent.x;
            double d0 = ((double)adjacent.y - end.y) / dx0;
            double d1 = ((double)next.y - adjacent.y) / dx1;
            double h0 = Math.Abs(dx0);
            double h1 = Math.Abs(dx1);

            double tangent = ((2d * h0 + h1) * d0 - h0 * d1) / (h0 + h1);
            if (Math.Sign(tangent) != Math.Sign(d0))
                return 0d;
            if (Math.Sign(d0) != Math.Sign(d1) && Math.Abs(tangent) > 3d * Math.Abs(d0))
                return 3d * d0;

            return tangent;
        }
        private void DrawSegment(PixelCanvas canvas, Vector2 start, Vector2 end, double startSlope, double endSlope, RectInt? clip)
        {
            double width = (double)end.x - start.x;
            double height = (double)end.y - start.y;
            double secant = height / width;
            if (startSlope == secant && endSlope == secant)
            {
                canvas.DrawLine(start, end, color, thickness, clip);
                return;
            }

            double extent = Math.Max(width, Math.Abs(height));
            int steps = (int)Math.Max(2d, Math.Min(256d, Math.Ceiling(extent / 2d)));
            double m0 = width * startSlope;
            double m1 = width * endSlope;

            Vector2 previous = start;
            for (int step = 1; step < steps; step++)
            {
                double t = step / (double)steps;
                double u = 1d - t;
                double x = start.x + width * t;
                double y = start.y + t * t * (3d - 2d * t) * height
                    + t * u * (u * m0 - t * m1);

                Vector2 current = new Vector2((float)x, (float)y);
                canvas.DrawLine(previous, current, color, thickness, clip);
                previous = current;
            }

            canvas.DrawLine(previous, end, color, thickness, clip);
        }
    }
}
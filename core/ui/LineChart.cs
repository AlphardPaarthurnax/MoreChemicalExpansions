// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MoreChemicalExpansions.core.ui
{
    public sealed class LineChart : IDisposable
    {
        private sealed class Series
        {
            public Func<double, double, IEnumerable<(double x, double? y)>> GetPoints;
            public Action<PixelCanvas, Vector2[], RectInt?> Draw;
        }
        
        private readonly List<Series> series = new List<Series>();
        
        private const int LeftMargin = 26;
        private const int RightMargin = 4;
        private const int TopMargin = 4;
        private const int BottomMargin = 10;

        private readonly PixelCanvas canvas;
        private readonly RectInt plotArea;
        private Axis xAxis = Axis.Fixed(0, 1, 0.25);
        private Axis yAxis = Axis.Fixed(0, 1, 0.25);
        private double lastXMax = double.NaN;
        private double lastYMax = double.NaN;

        private Color32 backgroundColor = new Color32(21, 28, 32, 255);
        private Color32 axisColor = new Color32(145, 160, 165, 255);
        public bool dirty = true;
        private bool disposed;
        
        public GridPixelElement Element => canvas.Element;

        public LineChart(int width, int height, int resolutionScale = 1)
        {
            if (width < LeftMargin + RightMargin + 2)
                throw new ArgumentOutOfRangeException(nameof(width));
            if (height < TopMargin + BottomMargin + 2)
                throw new ArgumentOutOfRangeException(nameof(height));

            canvas = new PixelCanvas(width, height, resolutionScale);
            plotArea = new RectInt(LeftMargin, BottomMargin,
                width - LeftMargin - RightMargin, height - BottomMargin - TopMargin);

            xAxis.Bind(canvas, Axis.AxisOrientation.Horizontal);
            yAxis.Bind(canvas, Axis.AxisOrientation.Vertical);
            Element.handler.gameObject.AddComponent<LineChartLifetime>().Chart = this;
        }
        public LineChart SetXAxis(Axis axis)
        {
            return SetAxis(ref xAxis, axis, Axis.AxisOrientation.Horizontal);
        }
        public LineChart SetYAxis(Axis axis)
        {
            return SetAxis(ref yAxis, axis, Axis.AxisOrientation.Vertical);
        }
        private LineChart SetAxis(ref Axis current, Axis next, Axis.AxisOrientation orientation)
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(LineChart));
            if (next == null)
                throw new ArgumentNullException(nameof(next));
            if (ReferenceEquals(current, next))
                return this;

            next.Bind(canvas, orientation);
            current.Dispose();
            current = next;
            dirty = true;
            return this;
        }
        public LineChart SetColors(Color32 background, Color32 axes)
        {
            backgroundColor = background;
            axisColor = axes;
            dirty = true;
            return this;
        }
        public LineChart AddLine(Func<double, double, IEnumerable<(double x, double? y)>> getPoints, Action<PixelCanvas, Vector2[], RectInt?> draw)
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(LineChart));

            series.Add(new Series
            {
                GetPoints = getPoints ?? throw new ArgumentNullException(nameof(getPoints)),
                Draw = draw ?? throw new ArgumentNullException(nameof(draw))
            });
            dirty = true;
            return this;
        }
        public double GetHighestY()
        {
            double xMin = xAxis.Min;
            double xMax = xAxis.ResolveMax();
            double highest = yAxis.Min;

            foreach (Series entry in series)
            {
                foreach ((double x, double? y) in entry.GetPoints(xMin, xMax))
                {
                    if (!(x >= xMin && x <= xMax) || !y.HasValue)
                        continue;

                    double value = y.Value;
                    if (!double.IsNaN(value) && !double.IsInfinity(value))
                        highest = Math.Max(highest, value);
                }
            }
            return highest;
        }
        private void DrawSeries(Series entry, double xMax, double yMax)
        {
            List<Vector2> run = new List<Vector2>();
            foreach ((double x, double? y) in entry.GetPoints(xAxis.Min, xMax))
            {
                if (y.HasValue)
                {
                    float px = (float)(plotArea.xMin + (x - xAxis.Min) / (xMax - xAxis.Min) * (plotArea.width - 1));
                    float py = (float)(plotArea.yMin + (y.Value - yAxis.Min) / (yMax - yAxis.Min) * (plotArea.height - 1));

                    if (!float.IsNaN(px) && !float.IsInfinity(px) && !float.IsNaN(py) && !float.IsInfinity(py))
                    {
                        run.Add(new Vector2(px, py));
                        continue;
                    }
                }
                if (run.Count >= 2)
                    entry.Draw(canvas, run.ToArray(), plotArea);
                run.Clear();
            }
            if (run.Count >= 2)
                entry.Draw(canvas, run.ToArray(), plotArea);
            run.Clear();
        }
        public void Refresh()
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(LineChart));

            double xMax = xAxis.ResolveMax();
            double yMax = yAxis.ResolveMax();
            if (!dirty && xMax == lastXMax && yMax == lastYMax)
                return;

            canvas.Clear(backgroundColor);
            xAxis.Draw(plotArea, xMax, axisColor);
            yAxis.Draw(plotArea, yMax, axisColor);
            foreach (Series entry in series)
                DrawSeries(entry, xMax, yMax);
            canvas.Apply();

            lastXMax = xMax;
            lastYMax = yMax;
            dirty = false;
        }

        public void Dispose()
        {
            if (disposed)
                return;

            disposed = true;
            xAxis.Dispose();
            yAxis.Dispose();
            canvas.Dispose();
        }
    }
    /** 销毁事件 */
    internal sealed class LineChartLifetime : MonoBehaviour
    {
        internal LineChart Chart;
        private void OnDestroy()
        {
            Chart?.Dispose();
        }
    }
}
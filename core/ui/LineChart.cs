using System;
using System.Collections.Generic;
using System.Globalization;
using MoreChemicalExpansions.core.data;
using TMPro;
using UnityEngine;

namespace MoreChemicalExpansions.core.ui
{
    public sealed class LineChart : IDisposable
    {
        private const int LeftMargin = 26;
        private const int RightMargin = 4;
        private const int TopMargin = 4;
        private const int BottomMargin = 10;

        private sealed class Line
        {
            public RingBuffer<(double x, double? y)> Data;
            public Color32 Color;
            public int Thickness;
        }

        private readonly PixelCanvas canvas;
        private readonly RectInt plotArea;
        private Axis xAxis = Axis.Fixed(0, 1, 0.25);
        private Axis yAxis = Axis.Fixed(0, 1, 0.25);
        private double lastXMax = double.NaN;
        private double lastYMax = double.NaN;

        private Color32 backgroundColor = new Color32(21, 28, 32, 255);
        private Color32 axisColor = new Color32(145, 160, 165, 255);
        private bool dirty = true;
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
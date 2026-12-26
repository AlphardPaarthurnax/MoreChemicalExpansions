// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace MoreChemicalExpansions.core.ui
{
    public class Axis
    {
        internal enum AxisOrientation
        {
            Horizontal,
            Vertical
        }
        private const int TickLength = 2;
        private readonly List<TreeNodeRender> labels = new List<TreeNodeRender>();
        private PixelCanvas canvas;
        private AxisOrientation orientation;
        private TreeNodeRender labelRoot;
        private bool disposed;
        
        private readonly bool roundMaxToStep;
        private readonly string endLabelFormat;
        
        private static readonly int[] TickStepDivisors = { 2, 5, 10 };
        private readonly int minTickIntervals;

        public double Min { get; }
        public int LabelEvery { get; }
        public string Suffix { get; }

        private readonly Func<double> getMax;
        private readonly double step;
        private readonly int divisions;

        private Axis(double min, Func<double> getMax, double step, int divisions, int labelEvery, string suffix, bool roundMaxToStep = false, string endLabelFormat = "G6", int minTickIntervals = 0)
        {
            if (labelEvery < 1)
                throw new ArgumentOutOfRangeException(nameof(labelEvery));
            if (divisions == 0 && (!(step > 0d) || double.IsInfinity(step)))
                throw new ArgumentOutOfRangeException(nameof(step));
            if (minTickIntervals < 0 || minTickIntervals > 256)
                throw new ArgumentOutOfRangeException(nameof(minTickIntervals));

            Min = min;
            this.getMax = getMax ?? throw new ArgumentNullException(nameof(getMax));
            this.step = step;
            this.divisions = divisions;
            this.roundMaxToStep = roundMaxToStep;
            this.endLabelFormat = endLabelFormat;
            this.minTickIntervals = minTickIntervals;
            LabelEvery = labelEvery;
            Suffix = suffix;
        }
        /** 固定范围 固定步长 */
        public static Axis Fixed(double min, double max, double step, int labelEvery = 1, string suffix = "")
        {
            return new Axis(min, () => max, step, 0, labelEvery, suffix);
        }
        /** 动态上限 固定步长 */
        public static Axis DynamicWithFixedStep(double min, Func<double> getHighestValue, double step, int labelEvery = 1, string suffix = "", string endLabelFormat = "G6", int minTickIntervals = 0)
        {
            return new Axis(min, getHighestValue, step, 0, labelEvery, suffix, true, endLabelFormat, minTickIntervals);
        }
        /** 动态数字 等分数轴 */
        public static Axis DynamicWithFixedPositions(double min, Func<double> getMax, int divisions, int labelEvery = 1, string suffix = "")
        {
            if (divisions < 1 || divisions > 256)
                throw new ArgumentOutOfRangeException(nameof(divisions));

            return new Axis(min, getMax, 0d, divisions, labelEvery, suffix);
        }
        /** 上限 */
        internal double ResolveMax()
        {
            double max = getMax();

            if (roundMaxToStep)
            {
                double intervalCount = Math.Max(1d, Math.Ceiling((max - Min) / step));
                max = Min + intervalCount * step;
            }

            double range = max - Min;
            if (!(range > 0d) || double.IsInfinity(range))
                throw new InvalidOperationException("The axis needs a finite maximum above its minimum.");
            if (divisions == 0 && range / step > 256d)
                throw new InvalidOperationException("The axis step produces more than 256 intervals.");

            return max;
        }
        private double ResolveTickStep(double range)
        {
            if (minTickIntervals == 0 || GetIntervalCount(range, step) >= minTickIntervals)
                return step;

            double tickStep = step;
            foreach (int divisor in TickStepDivisors)
            {
                double candidateStep = step / divisor;
                if (candidateStep <= 0d)
                    break;

                int candidateIntervals = GetIntervalCount(range, candidateStep);
                if (candidateIntervals > 256)
                    break;

                tickStep = candidateStep;
                if (candidateIntervals >= minTickIntervals)
                    break;
            }

            return tickStep;
        }
        private (double fraction, double value) GetTick(int index, double range, double tickStep)
        {
            if (divisions > 0)
            {
                double fraction = index / (double)divisions;
                return (fraction, Min + fraction * range);
            }

            double offset = index * tickStep;
            return (Math.Min(1d, offset / range), Min + offset);
        }
        /** 刻度数 */
        private int GetIntervalCount(double range, double tickStep)
        {
            return divisions > 0 ? divisions : (int)Math.Floor(range / tickStep + 1e-9);
        }
        /** 刻度位置,数值 */
        internal (double fraction, double value) GetTick(int index, double range)
        {
            if (divisions > 0)
            {
                double fraction = index / (double)divisions;
                return (fraction, Min + fraction * range);
            }

            double offset = index * step;
            return (Math.Min(1d, offset / range), Min + offset);
        }
        
        // 绘制与绑定
        /** 绑定画布和方向 */
        internal void Bind(PixelCanvas target, AxisOrientation axisOrientation)
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(Axis));
            if (target == null)
                throw new ArgumentNullException(nameof(target));
            if (canvas != null && (!ReferenceEquals(canvas, target) || orientation != axisOrientation))
                throw new InvalidOperationException("An Axis instance belongs to one chart axis.");

            canvas = target;
            orientation = axisOrientation;
        }
        /** 画轴线与刻度 */
        internal void Draw(RectInt plot, double max, Color32 color)
        {
            bool horizontal = orientation == AxisOrientation.Horizontal;
            int start = horizontal ? plot.xMin : plot.yMin;
            int end = horizontal ? plot.xMax - 1 : plot.yMax - 1;
            int labelGap = horizontal ? 14 : 8;

            RectInt baseline = horizontal
                ? new RectInt(plot.xMin, plot.yMin, plot.width, 1)
                : new RectInt(plot.xMin, plot.yMin, 1, plot.height);
            canvas.FillRect(baseline, color);

            double range = max - Min;
            int labelCount = 0;
            int lastLabelPosition = start - labelGap;
            double tickStep = ResolveTickStep(range);
            int intervals = GetIntervalCount(range, tickStep);
            bool reserveEndLabel = !roundMaxToStep;

            for (int i = 0; i <= intervals; i++)
            {
                (double fraction, double value) = GetTick(i, range, tickStep);
                double offset = fraction * (end - start);
                float tickPosition = (float)(start + offset);
                int position = start + (int)Math.Round(offset);

                if (horizontal)
                {
                    canvas.DrawLine(new Vector2(tickPosition, plot.yMin - TickLength), new Vector2(tickPosition, plot.yMin - 1), color);
                }
                else
                {
                    canvas.DrawLine(new Vector2(plot.xMin - TickLength, tickPosition), new Vector2(plot.xMin - 1, tickPosition), color);
                }

                if (i % LabelEvery != 0 || position - lastLabelPosition < labelGap || (reserveEndLabel && (position >= end || (i != 0 && end - position < labelGap))))
                    continue;

                string format = roundMaxToStep && i == intervals ? endLabelFormat : "G6";
                PlaceLabel(labelCount++, value, position, plot, horizontal, color, format);
                lastLabelPosition = position;
            }

            if (reserveEndLabel)
                PlaceLabel(labelCount++, max, end, plot, horizontal, color, endLabelFormat);
            
            for (int i = labelCount; i < labels.Count; i++)
                labels[i].gameObject.SetActive(false);
        }
        /** 添加文字标签 */
        private void PlaceLabel(int index, double value, int position, RectInt plot, bool horizontal, Color32 color, string format = "G6")
        {
            RectInt bounds = canvas.Bounds;
            if (labelRoot == null)
            {
                labelRoot = TreeNodeRender.Instantiate();
                AttachTopLeft(labelRoot, canvas.OverlayRoot);
                labelRoot.image.enabled = false;
                MachineryStyle.Place(labelRoot, 0, 0, bounds.width, bounds.height);
            }

            if (index == labels.Count)
            {
                TreeNodeRender node = TreeNodeRender.InstantiateText();
                AttachTopLeft(node, labelRoot);
                MachineryStyle.InitText(node, 6, color);
                labels.Add(node);
            }

            TreeNodeRender label = labels[index];
            label.gameObject.SetActive(true);
            label.text.color = color;

            string caption = value.ToString(format, CultureInfo.InvariantCulture) + Suffix;
            if (label.text.text != caption)
                label.text.text = caption;

            int labelWidth = MachineryStyle.TextWidth(label);
            int labelHeight = MachineryStyle.TextHeight(label);
            int x = horizontal
                ? position - labelWidth / 2
                : plot.xMin - TickLength - 1 - labelWidth;
            int y = horizontal
                ? bounds.height - plot.yMin + TickLength
                : bounds.height - 1 - position - labelHeight / 2;

            MachineryStyle.Place(label,
                Math.Max(0, Math.Min(bounds.width - labelWidth, x)),
                Math.Max(0, Math.Min(bounds.height - labelHeight, y)),
                labelWidth, labelHeight);
        }
        /** 设置布局 */
        private static void AttachTopLeft(TreeNodeRender node, TreeNodeRender parent)
        {
            node.SetParent(parent, false);
            Vector2 anchor = new Vector2(0f, 1f);
            node.rectTransform.anchorMin = anchor;
            node.rectTransform.anchorMax = anchor;
            node.rectTransform.pivot = anchor;
        }
        /** 销毁 */
        public void Dispose()
        {
            if (disposed)
                return;

            disposed = true;
            if (labelRoot != null)
            {
                labelRoot.gameObject.SetActive(false);
                UnityEngine.Object.Destroy(labelRoot.gameObject);
            }

            labels.Clear();
            labelRoot = null;
            canvas = null;
        }
    }
}
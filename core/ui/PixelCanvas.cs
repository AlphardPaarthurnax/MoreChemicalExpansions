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
    public sealed class PixelCanvas : IDisposable
    {
        private readonly SpritePixelElement surface;
        private readonly int scale;
        private readonly int textureWidth;
        private readonly int textureHeight;

        private Texture2D texture;
        private Sprite sprite;
        private Color32[] pixels;
        private bool disposed;
        public RectInt Bounds { get; }
        public GridPixelElement Element { get; }
        public TreeNodeRender OverlayRoot => surface.background;

        public PixelCanvas(int width, int height, int resolutionScale = 1)
        {
            if (width < 1)
                throw new ArgumentOutOfRangeException(nameof(width));
            if (height < 1)
                throw new ArgumentOutOfRangeException(nameof(height));
            if (resolutionScale < 1)
                throw new ArgumentOutOfRangeException(nameof(resolutionScale));

            Bounds = new RectInt(0, 0, width, height);
            scale = resolutionScale;
            textureWidth = checked(width * scale);
            textureHeight = checked(height * scale);

            surface = new SpritePixelElement("Window/machinery", "radio_off");
            surface.background.image.color = Color.clear;
            surface.background.image.raycastTarget = false;

            Element = new GridPixelElement(1, 1).SetSpacing(0, 0);
            Element.Attach(surface, 0, 0, width, height);
        } 
        /** 清空画布 */
        public void Clear(Color32 color)
        {
            FillRect(Bounds, color);
        }
        /** 填充矩形 */
        public void FillRect(RectInt rect, Color32 color)
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(PixelCanvas));
            if (rect.width <= 0 || rect.height <= 0)
                return;

            int left = Math.Max(Bounds.xMin, rect.xMin);
            int bottom = Math.Max(Bounds.yMin, rect.yMin);
            int right = Math.Min(Bounds.xMax, rect.xMax);
            int top = Math.Min(Bounds.yMax, rect.yMax);
            if (left >= right || bottom >= top)
                return;

            InitTexture();

            int pixelLeft = left * scale;
            int pixelRight = right * scale;
            for (int row = bottom * scale; row < top * scale; row++)
            {
                int rowStart = row * textureWidth;
                for (int column = pixelLeft; column < pixelRight; column++)
                    pixels[rowStart + column] = color;
            }
        }
        /** 绘制线段 */
        public void DrawLine(Vector2 p0, Vector2 p1, Color32 color,int thickness = 1, RectInt? clip = null, int dashLength = 0, int gapLength = 0)
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(PixelCanvas));
            if (thickness < 1)
                throw new ArgumentOutOfRangeException(nameof(thickness));
            if (dashLength < 0 || gapLength < 0 || dashLength == 0 != (gapLength == 0))
                throw new ArgumentOutOfRangeException();

            RectInt area = clip ?? Bounds;
            if (area.width <= 0 || area.height <= 0)
                return;

            float offset = (scale - 1) * 0.5f;
            if (scale % 2 != 0 && thickness % 2 == 0)
                offset += 0.5f;

            Vector2 start = new Vector2(p0.x * scale + offset, p0.y * scale + offset);
            Vector2 end = new Vector2(p1.x * scale + offset, p1.y * scale + offset);
            Vector2 delta = end - start;
            float lengthSquared = delta.sqrMagnitude;
            if (float.IsNaN(lengthSquared) || float.IsInfinity(lengthSquared))
                return;

            float radius = thickness * (float)scale * 0.5f;
            Vector2 padding = Vector2.one * radius;
            Vector2 clipMin = new Vector2(Math.Max(0, area.xMin), Math.Max(0, area.yMin)) * scale;
            Vector2 clipMax = new Vector2(Math.Min(Bounds.xMax, area.xMax), Math.Min(Bounds.yMax, area.yMax))
                * scale - Vector2.one;

            Vector2 min = Vector2.Max(Vector2.Min(start, end) - padding, clipMin);
            Vector2 max = Vector2.Min(Vector2.Max(start, end) + padding, clipMax);
            if (min.x > max.x || min.y > max.y)
                return;

            InitTexture();

            float divisor = lengthSquared == 0f ? 1f : lengthSquared;
            float radiusSquared = radius * radius;
            float segmentLength = dashLength > 0 ? Mathf.Sqrt(lengthSquared) : 0f;
            float dashPixels = dashLength * (float)scale;
            float periodPixels = dashPixels + gapLength * (float)scale;
            for (int y = (int)min.y; y <= max.y; y++)
            {
                for (int x = (int)min.x; x <= max.x; x++)
                {
                    Vector2 relative = new Vector2(x, y) - start;
                    float t = Mathf.Clamp01(Vector2.Dot(relative, delta) / divisor);

                    if ((relative - delta * t).sqrMagnitude <= radiusSquared && (dashLength == 0 || t * segmentLength % periodPixels < dashPixels))
                        pixels[y * textureWidth + x] = color;
                }
            }
        }
        /** 提交绘制 */
        public void Apply()
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(PixelCanvas));

            InitTexture();
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
        }
        private void InitTexture()
        {
            if (texture != null)
                return;

            pixels = new Color32[checked(textureWidth * textureHeight)];
            texture = new Texture2D(textureWidth, textureHeight, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            float referencePpu = surface.background.image.sprite.pixelsPerUnit
                / surface.background.image.pixelsPerUnit;
            sprite = Sprite.Create(texture, new Rect(0, 0, textureWidth, textureHeight),
                new Vector2(0.5f, 0.5f), referencePpu * scale, 0, SpriteMeshType.FullRect);

            surface.SetSprite(sprite);
            surface.Validate();
            surface.background.image.color = Color.white;
            Element.Validate();
        }
        /** 销毁 */
        public void Dispose()
        {
            if (disposed)
                return;

            disposed = true;
            if (sprite != null)
                UnityEngine.Object.Destroy(sprite);
            if (texture != null)
                UnityEngine.Object.Destroy(texture);

            sprite = null;
            texture = null;
            pixels = null;
        }
    }
}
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
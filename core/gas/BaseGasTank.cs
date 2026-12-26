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
using MoreChemicalExpansions.core.items;

namespace MoreChemicalExpansions.core.gas
{
    public abstract class BaseGasTank
    {
        private const float GridCellPixels = 16f;
        private const float CanvasPixelsPerUnit = 100f;
        private readonly string id;
        private readonly (int Width, int Height) size;
        private readonly (int Width, int Height) textureSize;
        private readonly string sprite;
        private readonly int capacity;
        private readonly Func<string> getName;
        protected BaseGasTank(string id, (int Width, int Height) size, (int Width, int Height) textureSize, string sprite, int capacity, Func<string> getName)
        {
            this.id = id;
            this.size = size;
            this.textureSize = textureSize;
            this.sprite = sprite ?? id;
            this.capacity = capacity; // 微升
            this.getName = getName;
        }
        public bool Register(ModItemDirectory directory, string modId, string modName)
        {
            return ItemRegistry.Register(directory, id, () => CreateTank(modId, modName));
        }
        public void PrepareSprites(LoadedMod mod)
        {
            float widthScale = textureSize.Width / (size.Width * GridCellPixels);
            float heightScale = textureSize.Height / (size.Height * GridCellPixels);
            float pixelsPerUnit = CanvasPixelsPerUnit * Mathf.Max(widthScale, heightScale);
            ScaleSprite(mod, sprite, pixelsPerUnit);
            ScaleSprite(mod, sprite + "_window", pixelsPerUnit);
        }
        /** 缩放贴图 */
        private static void ScaleSprite(LoadedMod mod, string key, float pixelsPerUnit)
        {
            Sprite source = mod.Sprites[key];
            mod.Sprites[key] = Sprite.Create(source.texture, source.rect, new Vector2(0.5f, 0.5f),
                pixelsPerUnit, 0, SpriteMeshType.FullRect);
            UnityEngine.Object.Destroy(source);
        }

        private GameItem CreateTank(string modId, string modName)
        {
            GameItemElement tank = (GameItemElement)ItemDirectory.CreateEmptyItem(id);
            tank.name = getName?.Invoke() ?? id;
            tank.useSpriteFromMod = true;
            tank.SetSprite(modId, sprite);
            tank.SetShape(new GridShapeBuilder().SetDataFill(size.Width, size.Height));
            tank.SetGameItemType("TOOL");
            AudioHelper.InitSolidMetal(tank);
            ModHelper.SetSource(tank, modId, modName);
            GasStorage.SetCapacity(tank, capacity);

            Sprite window = tank.ResolveSpriteByName(sprite + "_window");
            tank.getItemSpriteModifierForItemFunc = item => GetWindowSprite(item, window);
            return tank;
        }
        /** 窗口颜色 */
        private static List<ItemSpriteModifier> GetWindowSprite(GameItem item, Sprite window)
        {
            int capacity = GasStorage.GetCapacity(item);
            if (capacity <= 0) return null;

            int volume = 0;
            int coloredVolume = 0;
            Color color = Color.clear;
            foreach ((string Id, int Amount) part in GasStorage.GetContents(item))
            {
                volume += part.Amount;
                string hex = Gas.GetGasFromId(part.Id)?.color;
                if (hex == null || !ColorUtility.TryParseHtmlString(hex, out Color partColor)) continue;

                color += partColor * part.Amount;
                coloredVolume += part.Amount;
            }
            if (coloredVolume == 0) return null;

            color /= coloredVolume;
            color.a *= Mathf.Clamp01((float)volume / capacity);
            // 原版叠图会把接近透明黑的默认颜色替换成不透明白色。
            if (color.a <= 0 || color == Color.clear) return null;

            return new List<ItemSpriteModifier>
            {
                new ItemSpriteModifier(window, Vector2.zero, 0, false, 0, false, color)
            };
        }
    }
}

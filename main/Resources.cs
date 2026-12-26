// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using System.IO;
using UnityEngine;

namespace MoreChemicalExpansions.main
{
    public class Resources
    {
        public static Sprite shilka_lightOn;
        public static Sprite shilka_lightOff;
        public static Sprite shilka_buttonOn;
        public static Sprite shilka_buttonOff;
        public static Sprite[] Knob10Frame = new Sprite[10];
        
        internal static void LoadSprites(LoadedMod mod)
        {
            shilka_lightOn   = LoadSprite(mod, "light.png");
            shilka_lightOff  = LoadSprite(mod, "dislight.png");
            shilka_buttonOn  = LoadSprite(mod, "button.png");
            shilka_buttonOff = LoadSprite(mod, "disbutton.png");
        
            for (int i = 0; i < Knob10Frame.Length; i++)
            {
                Knob10Frame[i] = LoadSprite(mod, $"ring_{i}.png");
            }
        }
        
        private static Sprite LoadSprite(LoadedMod mod, string fileName, float pixelsPerUnit = 400.0f)
        {
            string path = Path.Combine("Textures", "UI", fileName);
            byte[] data = ModHelper.ReadModFileBytes(mod.Manifest.ID, path) ?? throw new FileNotFoundException("找不到贴图：", path);

            Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);

            if (!ImageConversion.LoadImage(texture, data))
            {
                Object.Destroy(texture);
                throw new FileNotFoundException("贴图解码错误：", path);;
            }

            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;

            Rect rect = new Rect(0, 0, texture.width, texture.height);
            return Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), pixelsPerUnit, 0, SpriteMeshType.FullRect);
        }
    }
}
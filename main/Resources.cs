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
            string ui = Path.Combine(mod.FolderPath, "Textures", "UI");
            shilka_lightOn   = LoadSprite(ui, "light.png");
            shilka_lightOff  = LoadSprite(ui, "dislight.png");
            shilka_buttonOn  = LoadSprite(ui, "button.png");
            shilka_buttonOff = LoadSprite(ui, "disbutton.png");
            
            for (int i = 0; i < Knob10Frame.Length; i++)
            {
                Knob10Frame[i] = LoadSprite(ui, $"ring_{i}_128.png");
            }
        }
        
        private static Sprite LoadSprite(string folder, string fileName)
        {
            string path = Path.Combine(folder, fileName);
            byte[] data = File.ReadAllBytes(path);
            Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);

            if (!ImageConversion.LoadImage(texture, data))
            {
                Object.Destroy(texture);
            }

            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;

            Rect rect = new Rect(0, 0, texture.width, texture.height);
            return Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), 400f, 0, SpriteMeshType.FullRect);
        }
    }
}
using UnityEngine;

namespace SkyDodge
{
    // All visuals are generated at runtime: no binary art assets, no import pipeline surprises.
    public static class ProceduralArt
    {
        static Sprite circle;
        static Sprite gem;
        static Sprite block;
        static Sprite gradient;

        public static Sprite Circle { get { if (circle == null) circle = MakeCircle(); return circle; } }
        public static Sprite Gem { get { if (gem == null) gem = MakeGem(); return gem; } }
        public static Sprite Block { get { if (block == null) block = MakeBlock(); return block; } }

        public static Sprite Background
        {
            get
            {
                if (gradient == null)
                {
                    var tex = new Texture2D(2, 256, TextureFormat.RGBA32, false);
                    tex.wrapMode = TextureWrapMode.Clamp;
                    for (int y = 0; y < 256; y++)
                    {
                        float t = y / 255f;
                        Color c = Color.Lerp(new Color(0.03f, 0.05f, 0.16f), new Color(0.09f, 0.22f, 0.42f), t);
                        tex.SetPixel(0, y, c);
                        tex.SetPixel(1, y, c);
                    }
                    tex.Apply();
                    gradient = Sprite.Create(tex, new Rect(0, 0, 2, 256), new Vector2(0.5f, 0.5f), 100);
                }
                return gradient;
            }
        }

        static Sprite MakeCircle()
        {
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f;
                float dy = (y + 0.5f) / size * 2f - 1f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01((0.94f - d) * 18f);
                tex.SetPixel(x, y, new Color(1, 1, 1, a));
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 64);
        }

        static Sprite MakeGem()
        {
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f;
                float dy = (y + 0.5f) / size * 2f - 1f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float angle = Mathf.Atan2(dy, dx);
                float edge = 0.52f + 0.30f * Mathf.Cos(5f * angle);
                float a = Mathf.Clamp01((edge - d) * 22f);
                tex.SetPixel(x, y, new Color(1, 1, 1, a));
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 64);
        }

        static Sprite MakeBlock()
        {
            const int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var white = new Color[size * size];
            for (int i = 0; i < white.Length; i++) white[i] = Color.white;
            tex.SetPixels(white);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32);
        }
    }
}

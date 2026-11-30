using UnityEngine;

namespace SkyDodge
{
    // Loads the real PNG textures under Assets/Resources/Art, with procedural fallbacks.
    public static class ProceduralArt
    {
        static Sprite circle;
        static Sprite meteor;
        static Sprite gem;
        static Sprite star;
        static Sprite block;
        static Sprite gradient;

        public static Sprite Circle { get { if (circle == null) circle = Load("ship", 64) ?? MakeCircle(); return circle; } }
        public static Sprite Meteor { get { if (meteor == null) meteor = Load("meteor", 64) ?? MakeCircle(); return meteor; } }
        public static Sprite Gem { get { if (gem == null) gem = Load("gem", 64) ?? MakeGem(); return gem; } }
        public static Sprite Star { get { if (star == null) star = Load("star", 16) ?? MakeCircle(); return star; } }
        public static Sprite Block { get { if (block == null) block = Load("block", 32) ?? MakeBlock(); return block; } }

        public static Sprite Background
        {
            get
            {
                if (gradient == null)
                {
                    var imported = Resources.Load<Texture2D>("Art/background");
                    if (imported != null)
                    {
                        gradient = Sprite.Create(imported, new Rect(0, 0, imported.width, imported.height),
                            new Vector2(0.5f, 0.5f), 100);
                    }
                    else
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
                }
                return gradient;
            }
        }

        static Sprite Load(string name, float pixelsPerUnit)
        {
            var texture = Resources.Load<Texture2D>("Art/" + name);
            if (texture == null) return null;
            return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f), pixelsPerUnit);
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

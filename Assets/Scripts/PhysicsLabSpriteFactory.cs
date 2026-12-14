using UnityEngine;

namespace PhysicsLab2D
{
    /// <summary>
    /// Fábrica estática para geração procedural de texturas e sprites 2D sem dependências externas.
    /// Compatível com Universal Render Pipeline 2D e Built-in RP.
    /// </summary>
    public static class PhysicsLabSpriteFactory
    {
        private static Sprite _squareSprite;
        private static Sprite _circleSprite;
        private static Sprite _arrowSprite;
        private static Sprite _stripedSprite;
        private static Sprite _panelSprite;
        private static Material _sharedSpriteMaterial;

        public static Material SharedMaterial
        {
            get
            {
                if (_sharedSpriteMaterial == null)
                {
                    Shader s = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                    if (s == null) s = Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default");
                    if (s == null) s = Shader.Find("Sprites/Default");
                    _sharedSpriteMaterial = new Material(s);
                }
                return _sharedSpriteMaterial;
            }
        }

        public static Sprite SquareSprite
        {
            get
            {
                if (_squareSprite == null)
                {
                    Texture2D tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
                    Color[] colors = new Color[32 * 32];
                    for (int i = 0; i < colors.Length; i++) colors[i] = Color.white;
                    tex.SetPixels(colors);
                    tex.filterMode = FilterMode.Bilinear;
                    tex.wrapMode = TextureWrapMode.Clamp;
                    tex.Apply();
                    _squareSprite = Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32);
                }
                return _squareSprite;
            }
        }

        public static Sprite CircleSprite
        {
            get
            {
                if (_circleSprite == null)
                {
                    int res = 64;
                    Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
                    Color[] colors = new Color[res * res];
                    float center = (res - 1) * 0.5f;
                    float radius = res * 0.46f;
                    float radiusSqr = radius * radius;

                    for (int y = 0; y < res; y++)
                    {
                        for (int x = 0; x < res; x++)
                        {
                            float dx = x - center;
                            float dy = y - center;
                            float dSqr = dx * dx + dy * dy;
                            if (dSqr <= radiusSqr)
                            {
                                float dist = Mathf.Sqrt(dSqr);
                                float alpha = Mathf.Clamp01((radius - dist) + 0.5f);
                                colors[y * res + x] = new Color(1f, 1f, 1f, alpha);
                            }
                            else
                            {
                                colors[y * res + x] = Color.clear;
                            }
                        }
                    }
                    tex.SetPixels(colors);
                    tex.filterMode = FilterMode.Bilinear;
                    tex.wrapMode = TextureWrapMode.Clamp;
                    tex.Apply();
                    _circleSprite = Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f), res);
                }
                return _circleSprite;
            }
        }

        public static Sprite ArrowSprite
        {
            get
            {
                if (_arrowSprite == null)
                {
                    int res = 32;
                    Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
                    Color[] colors = new Color[res * res];
                    for (int i = 0; i < colors.Length; i++) colors[i] = Color.clear;

                    // Desenha seta apontando para cima (Y positivo)
                    for (int y = 0; y < res; y++)
                    {
                        for (int x = 0; x < res; x++)
                        {
                            // Haste central
                            if (x >= 13 && x <= 18 && y <= 20)
                            {
                                colors[y * res + x] = Color.white;
                            }
                            // Cabeça da seta triangular
                            if (y >= 14)
                            {
                                int halfW = (res - 1 - y);
                                if (x >= 16 - halfW && x <= 15 + halfW)
                                {
                                    colors[y * res + x] = Color.white;
                                }
                            }
                        }
                    }
                    tex.SetPixels(colors);
                    tex.filterMode = FilterMode.Bilinear;
                    tex.wrapMode = TextureWrapMode.Clamp;
                    tex.Apply();
                    _arrowSprite = Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f), res);
                }
                return _arrowSprite;
            }
        }

        public static Sprite StripedSprite
        {
            get
            {
                if (_stripedSprite == null)
                {
                    int w = 64;
                    int h = 16;
                    Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                    Color[] colors = new Color[w * h];
                    for (int y = 0; y < h; y++)
                    {
                        for (int x = 0; x < w; x++)
                        {
                            bool stripe = ((x + y) / 8) % 2 == 0;
                            colors[y * w + x] = stripe ? new Color(0.95f, 0.75f, 0.1f, 1f) : new Color(0.15f, 0.15f, 0.2f, 1f);
                        }
                    }
                    tex.SetPixels(colors);
                    tex.filterMode = FilterMode.Point;
                    tex.wrapMode = TextureWrapMode.Repeat;
                    tex.Apply();
                    _stripedSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 32);
                }
                return _stripedSprite;
            }
        }

        public static Sprite PanelSprite
        {
            get
            {
                if (_panelSprite == null)
                {
                    int res = 64;
                    int border = 3;
                    Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
                    Color[] colors = new Color[res * res];

                    Color borderColor = new Color(0.25f, 0.45f, 0.75f, 0.9f);
                    Color innerColor = new Color(0.06f, 0.11f, 0.22f, 0.75f);

                    for (int y = 0; y < res; y++)
                    {
                        for (int x = 0; x < res; x++)
                        {
                            bool isBorder = x < border || x >= res - border || y < border || y >= res - border;
                            colors[y * res + x] = isBorder ? borderColor : innerColor;
                        }
                    }
                    tex.SetPixels(colors);
                    tex.filterMode = FilterMode.Bilinear;
                    tex.wrapMode = TextureWrapMode.Clamp;
                    tex.Apply();
                    _panelSprite = Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f), res);
                }
                return _panelSprite;
            }
        }

        public static SpriteRenderer CreateVisualObject(string name, Transform parent, Sprite sprite, Color color, Vector3 localPos, Vector3 localScale, int sortingOrder = 0)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = sortingOrder;
            if (SharedMaterial != null)
            {
                sr.material = SharedMaterial;
            }
            return sr;
        }
    }
}

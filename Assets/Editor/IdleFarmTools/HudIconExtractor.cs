#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace IdleChef.EditorTools
{
    // [NewUI] Pulls the icon out of the game's HUD button art (which has a coloured tile/circle baked in), so the
    // new UI can put the icon on a uniform rounded "candy" tile. Saves icon PNGs to Resources/NewUI/Icons and a
    // tile colour list (Resources/NewUI/tilecolors.txt: spriteName=hexColor).
    public static class HudIconExtractor
    {
        public const string OutDir = "Assets/Resources/NewUI/Icons";

        public static string Extract(string[] spriteNames, float keep = .8f, float tol = .07f, float bgTol = .42f)
        {
            Directory.CreateDirectory(OutDir);
            var found = new Dictionary<string, Sprite>();
            // prefer the exact sprites the open scene's buttons use (several assets share names)
            foreach (var im in Object.FindObjectsByType<UnityEngine.UI.Image>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (im.sprite && im.GetComponent<UnityEngine.UI.Button>() && System.Array.IndexOf(spriteNames, im.sprite.name) >= 0 && !found.ContainsKey(im.sprite.name))
                    found[im.sprite.name] = im.sprite;
            foreach (var guid in AssetDatabase.FindAssets("t:Sprite"))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                foreach (var o in AssetDatabase.LoadAllAssetsAtPath(path))
                    if (o is Sprite s && System.Array.IndexOf(spriteNames, s.name) >= 0 && !found.ContainsKey(s.name)) found[s.name] = s;
            }
            var log = new System.Text.StringBuilder();
            var colors = new List<string>();
            foreach (var kv in found)
            {
                var px = Read(kv.Value, out int w, out int h);
                // crop the inner part (drops the outer ring / border of the old tile)
                int cw = Mathf.RoundToInt(w * keep), ch = Mathf.RoundToInt(h * keep);
                int ox = (w - cw) / 2, oy = (h - ch) / 2;
                var c = new Color[cw * ch];
                for (int y = 0; y < ch; y++) for (int x = 0; x < cw; x++) c[y * cw + x] = px[(y + oy) * w + x + ox];

                // background colour = median of the crop border
                var border = new List<Color>();
                for (int x = 0; x < cw; x++) { border.Add(c[x]); border.Add(c[(ch - 1) * cw + x]); }
                for (int y = 0; y < ch; y++) { border.Add(c[y * cw]); border.Add(c[y * cw + cw - 1]); }
                border.RemoveAll(b => b.a < .5f);
                Color bg = Color.clear;
                if (border.Count > 0)
                {
                    border.Sort((a, b) => (a.r + a.g + a.b).CompareTo(b.r + b.g + b.b));
                    bg = border[border.Count / 2];
                }

                // flood fill from the border through background-like pixels (follows gradients)
                var removed = new bool[cw * ch];
                var q = new Queue<int>();
                System.Action<int> seed = i => { if (!removed[i] && (c[i].a < .1f || Dist(c[i], bg) < bgTol)) { removed[i] = true; q.Enqueue(i); } };
                for (int x = 0; x < cw; x++) { seed(x); seed((ch - 1) * cw + x); }
                for (int y = 0; y < ch; y++) { seed(y * cw); seed(y * cw + cw - 1); }
                int[] dx = { 1, -1, 0, 0 }, dy = { 0, 0, 1, -1 };
                while (q.Count > 0)
                {
                    int i = q.Dequeue(); int x = i % cw, y = i / cw;
                    for (int k = 0; k < 4; k++)
                    {
                        int nx = x + dx[k], ny = y + dy[k];
                        if (nx < 0 || ny < 0 || nx >= cw || ny >= ch) continue;
                        int j = ny * cw + nx;
                        if (removed[j]) continue;
                        if (c[j].a < .1f || (Dist(c[j], c[i]) < tol && Dist(c[j], bg) < bgTol)) { removed[j] = true; q.Enqueue(j); }
                    }
                }
                // round tiles: drop whatever is left outside the inscribed circle (bits of the old ring)
                if (CircleTiles.Contains(kv.Key))
                {
                    float rr = Mathf.Min(cw, ch) * .5f * .97f;
                    for (int y = 0; y < ch; y++) for (int x = 0; x < cw; x++)
                        if (new Vector2(x - cw * .5f, y - ch * .5f).magnitude > rr) removed[y * cw + x] = true;
                }
                int kept = 0;
                for (int i = 0; i < c.Length; i++)
                {
                    if (removed[i]) c[i] = Color.clear;
                    else kept++;
                }
                // soften the cut edge by 1px
                var o2 = (Color[])c.Clone();
                for (int y = 1; y < ch - 1; y++) for (int x = 1; x < cw - 1; x++)
                {
                    int i = y * cw + x; if (c[i].a == 0) continue;
                    int n = 0; for (int k = 0; k < 4; k++) if (c[(y + dy[k]) * cw + x + dx[k]].a == 0) n++;
                    if (n > 0) o2[i].a *= 1f - n * .2f;
                }
                var tex = new Texture2D(cw, ch, TextureFormat.RGBA32, false);
                tex.SetPixels(o2); tex.Apply();
                var file = OutDir + "/" + Safe(kv.Key) + ".png";
                File.WriteAllBytes(file, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                colors.Add(kv.Key + "=" + ColorUtility.ToHtmlStringRGB(bg));
                log.AppendLine(kv.Key + ": bg #" + ColorUtility.ToHtmlStringRGB(bg) + " kept " + (100f * kept / c.Length).ToString("F0") + "%");
            }
            File.WriteAllLines("Assets/Resources/NewUI/tilecolors.txt", colors);
            AssetDatabase.Refresh();
            foreach (var kv in found)
            {
                var file = OutDir + "/" + Safe(kv.Key) + ".png";
                var imp = (TextureImporter)AssetImporter.GetAtPath(file);
                if (!imp) continue;
                imp.textureType = TextureImporterType.Sprite; imp.alphaIsTransparency = true; imp.mipmapEnabled = false; imp.spriteImportMode = SpriteImportMode.Single;
                imp.SaveAndReimport();
            }
            return log.ToString();
        }

        static readonly HashSet<string> CircleTiles = new HashSet<string> { "Achievment icon", "quest", "hoverboard" };

        public static string Safe(string n) => n.Replace(" ", "_");

        static float Dist(Color a, Color b) => Mathf.Sqrt((a.r - b.r) * (a.r - b.r) + (a.g - b.g) * (a.g - b.g) + (a.b - b.b) * (a.b - b.b));

        static Color[] Read(Sprite s, out int w, out int h)
        {
            var tex = s.texture; var r = s.textureRect;
            var rt = RenderTexture.GetTemporary(tex.width, tex.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(tex, rt);
            var prev = RenderTexture.active; RenderTexture.active = rt;
            w = (int)r.width; h = (int)r.height;
            var t2 = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t2.ReadPixels(new Rect(r.x, r.y, w, h), 0, 0); t2.Apply();
            RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            var px = t2.GetPixels(); Object.DestroyImmediate(t2);
            return px;
        }
    }
}
#endif

#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IdleChef.EditorTools
{
    // Builds extra customer looks from the 3 existing customers (David, Karen, Bob):
    // recoloured clothes/hair (baked hue-shifted textures) and swapped clothes/hair between characters
    // (all three share the Mixamo skeleton, so parts are re-bound to the target's bones by name).
    // Menu: Tools > Idle Farm > Bake Customer Variants (open mart scene). Safe to run again: replaces old variants.
    public static class CustomerVariantBaker
    {
        const string Folder = "Assets/Game Art/CustomerVariants";
        const string Prefix = "Variant_";

        // part recolour: hue (0..1, <0 keeps), saturation multiplier, value multiplier
        struct Tint
        {
            public float h, s, v, sMin, vMin;
            public Tint(float h, float s = 1f, float v = 1f, float sMin = 0f, float vMin = 0f)
            { this.h = h; this.s = s; this.v = v; this.sMin = sMin; this.vMin = vMin; }
        }

        class Recipe
        {
            public string name;
            public string baseSkin;                             // David / Karen / Bob
            public Dictionary<string, string> swap = new Dictionary<string, string>();   // part keyword -> "Skin:part keyword"
            public Dictionary<string, Tint> tint = new Dictionary<string, Tint>();       // part keyword -> tint
        }

        static List<Recipe> Recipes()
        {
            return new List<Recipe>
            {
                new Recipe { name = "David_Red", baseSkin = "David",
                    tint = { { "hoddie", new Tint(0.00f, 1.1f, 1.1f) }, { "pants", new Tint(0.61f, 1f, 1.2f, 0.55f, 0.36f) }, { "hair", new Tint(0.07f, 1f, 1.4f, 0.6f, 0.45f) } } },
                new Recipe { name = "Bob_Hoodie_Blonde", baseSkin = "Bob",
                    swap = { { "tshirt", "David:hoddie" } },
                    tint = { { "hoddie", new Tint(0.08f, 1.1f, 1.15f) }, { "hair", new Tint(0.12f, 1f, 1f, 0.55f, 0.88f) }, { "pants", new Tint(0.58f, 1f, 1f, 0.5f, 0f) } } },
                new Recipe { name = "Karen_Purple", baseSkin = "Karen",
                    tint = { { "tshirt", new Tint(0.78f, 1.0f, 1.05f) }, { "pants", new Tint(0.57f, 1.0f, 1.0f, 0.45f, 0f) }, { "hair", new Tint(0.02f, 1.0f, 1f, 0.7f, 0.5f) } } },
                new Recipe { name = "David_Tee_Green", baseSkin = "David",
                    swap = { { "hoddie", "Bob:tshirt" } },
                    tint = { { "tshirt", new Tint(0.33f, 0.9f, 1.05f) }, { "pants", new Tint(0.10f, 0f, 1f, 0.28f, 0.78f) } } },
                new Recipe { name = "Karen_ShortHair_Yellow", baseSkin = "Karen",
                    swap = { { "hair", "Bob:hair" } },
                    tint = { { "tshirt", new Tint(0.14f, 1.0f, 1.15f) }, { "hair", new Tint(0.04f, 1f, 1f, 0.75f, 0.35f) }, { "pants", new Tint(0.95f, 0.6f, 1.1f) } } },
                new Recipe { name = "Bob_Teal", baseSkin = "Bob",
                    swap = { { "hair", "David:hair" } },
                    tint = { { "tshirt", new Tint(0.48f, 1.0f, 1.0f) }, { "pants", new Tint(0.08f, 1f, 1.2f, 0.45f, 0f) }, { "hair", new Tint(0.0f, 0.0f, 0.5f) } } },
            };
        }

        [MenuItem("Tools/Idle Farm/Bake Customer Variants")]
        public static void BakeMenu() => Debug.Log(Bake());

        public static string Bake()
        {
            var handler = Object.FindFirstObjectByType<CustomersHandler>(FindObjectsInactive.Include);
            if (!handler) return "No CustomersHandler in the open scene.";
            var so = new SerializedObject(handler);
            var skinsProp = so.FindProperty("skins");

            // existing skins, minus old variants
            var bases = new List<GameObject>();
            for (int i = 0; i < skinsProp.arraySize; i++)
            {
                var g = skinsProp.GetArrayElementAtIndex(i).objectReferenceValue as GameObject;
                if (g && !g.name.StartsWith(Prefix)) bases.Add(g);
            }
            if (bases.Count == 0) return "No base skins.";
            var root = bases[0].transform.parent;
            foreach (Transform c in root.Cast<Transform>().ToList())
                if (c.name.StartsWith(Prefix)) Object.DestroyImmediate(c.gameObject);

            if (!AssetDatabase.IsValidFolder(Folder))
                AssetDatabase.CreateFolder("Assets/Game Art", "CustomerVariants");

            GameObject Find(string key) => bases.FirstOrDefault(b => b.name.StartsWith(key));

            var made = new List<GameObject>();
            var log = new System.Text.StringBuilder();
            foreach (var r in Recipes())
            {
                var src = Find(r.baseSkin);
                if (!src) { log.AppendLine("skip " + r.name + " (no " + r.baseSkin + ")"); continue; }
                var v = Object.Instantiate(src, root);
                v.name = Prefix + r.name;
                v.transform.localPosition = src.transform.localPosition;
                v.transform.localRotation = src.transform.localRotation;
                v.transform.localScale = src.transform.localScale;

                var bones = v.GetComponentsInChildren<Transform>(true).GroupBy(t => t.name).ToDictionary(g => g.Key, g => g.First());

                foreach (var kv in r.swap)
                {
                    var target = Part(v, kv.Key);
                    var parts = kv.Value.Split(':');
                    var donor = Find(parts[0]);
                    var donorPart = donor ? Part(donor, parts[1]) : null;
                    if (!target || !donorPart) { log.AppendLine(r.name + ": swap failed " + kv.Key); continue; }
                    var go = new GameObject(donorPart.name);
                    go.transform.SetParent(target.transform.parent, false);
                    go.transform.localPosition = donorPart.transform.localPosition;
                    go.transform.localRotation = donorPart.transform.localRotation;
                    go.transform.localScale = donorPart.transform.localScale;
                    var smr = go.AddComponent<SkinnedMeshRenderer>();
                    smr.sharedMesh = donorPart.sharedMesh;
                    smr.sharedMaterials = donorPart.sharedMaterials;
                    smr.bones = donorPart.bones.Select(b => b && bones.TryGetValue(b.name, out var t) ? t : null).ToArray();
                    smr.rootBone = donorPart.rootBone && bones.TryGetValue(donorPart.rootBone.name, out var rb) ? rb : target.rootBone;
                    smr.localBounds = donorPart.localBounds;
                    smr.updateWhenOffscreen = donorPart.updateWhenOffscreen;
                    smr.shadowCastingMode = target.shadowCastingMode;
                    Object.DestroyImmediate(target.gameObject);
                }

                foreach (var kv in r.tint)
                {
                    var part = Part(v, kv.Key);
                    if (!part) { log.AppendLine(r.name + ": no part " + kv.Key); continue; }
                    part.sharedMaterial = TintedMaterial(part.sharedMaterial, r.name + "_" + kv.Key, kv.Value);
                }
                v.SetActive(src.activeSelf);
                made.Add(v);
            }

            // skins list = bases + variants
            skinsProp.arraySize = bases.Count + made.Count;
            for (int i = 0; i < bases.Count; i++) skinsProp.GetArrayElementAtIndex(i).objectReferenceValue = bases[i];
            for (int i = 0; i < made.Count; i++) skinsProp.GetArrayElementAtIndex(bases.Count + i).objectReferenceValue = made[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(handler.gameObject.scene);
            AssetDatabase.SaveAssets();
            return "Customer variants: " + made.Count + " made, skins total " + (bases.Count + made.Count) + "\n" + log;
        }

        // renders every customer skin side by side to a PNG (for checking the looks)
        public static string Preview(string pngPath)
        {
            var handler = Object.FindFirstObjectByType<CustomersHandler>(FindObjectsInactive.Include);
            var so = new SerializedObject(handler);
            var sp = so.FindProperty("skins");
            var stage = new GameObject("__preview");
            stage.transform.position = new Vector3(0, -500, 0);
            int n = sp.arraySize;
            for (int i = 0; i < n; i++)
            {
                var g = sp.GetArrayElementAtIndex(i).objectReferenceValue as GameObject;
                var c = Object.Instantiate(g, stage.transform);
                c.SetActive(true);
                c.transform.localPosition = new Vector3(i * 1.25f, 0, 0);
                c.transform.localRotation = Quaternion.Euler(0, 180, 0);
                c.transform.localScale = Vector3.one * 1.7f;
                var an = c.GetComponent<Animator>(); if (an) an.enabled = false;
            }
            var lgo = new GameObject("l", typeof(Light)); lgo.transform.SetParent(stage.transform);
            var l = lgo.GetComponent<Light>(); l.type = LightType.Directional; l.intensity = 1.3f; lgo.transform.rotation = Quaternion.Euler(30, 200, 0);
            var cgo = new GameObject("cam", typeof(Camera)); cgo.transform.SetParent(stage.transform);
            var cam = cgo.GetComponent<Camera>();
            float mid = (n - 1) * 1.25f * .5f;
            cam.orthographic = true; cam.orthographicSize = 1.25f;
            cam.transform.localPosition = new Vector3(mid, 1.05f, -10f);
            cam.transform.localRotation = Quaternion.identity;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.78f, .87f, .95f);
            int w = 200 * n, h = 400;
            var rt = new RenderTexture(w, h, 24); cam.targetTexture = rt; cam.aspect = (float)w / h; cam.Render();
            RenderTexture.active = rt; var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply(); RenderTexture.active = null;
            File.WriteAllBytes(pngPath, tex.EncodeToPNG());
            cam.targetTexture = null; Object.DestroyImmediate(rt); Object.DestroyImmediate(stage);
            return "preview " + n + " skins";
        }

        static SkinnedMeshRenderer Part(GameObject g, string key) =>
            g.GetComponentsInChildren<SkinnedMeshRenderer>(true).FirstOrDefault(s => s.name.ToLower().Contains(key.ToLower()));

        static Material TintedMaterial(Material src, string id, Tint t)
        {
            var texPath = Folder + "/" + id + ".png";
            var matPath = Folder + "/" + id + ".mat";
            var srcTex = src.mainTexture as Texture2D;
            if (!srcTex) return src;

            var pixels = ReadPixels(srcTex);
            for (int i = 0; i < pixels.Length; i++)
            {
                var c = pixels[i];
                Color.RGBToHSV(c, out var h, out var s, out var v);
                if (t.h >= 0) h = t.h;
                s = Mathf.Clamp01(Mathf.Max(s * t.s, t.sMin));
                v = Mathf.Clamp01(Mathf.Max(v * t.v, t.vMin));
                var n = Color.HSVToRGB(h, s, v);
                n.a = c.a;
                pixels[i] = n;
            }
            var outTex = new Texture2D(srcTex.width, srcTex.height, TextureFormat.RGBA32, false);
            outTex.SetPixels(pixels);
            outTex.Apply();
            File.WriteAllBytes(texPath, outTex.EncodeToPNG());
            Object.DestroyImmediate(outTex);
            AssetDatabase.ImportAsset(texPath, ImportAssetOptions.ForceSynchronousImport);
            var imp = (TextureImporter)AssetImporter.GetAtPath(texPath);
            imp.maxTextureSize = 512;
            imp.mipmapEnabled = true;
            imp.textureCompression = TextureImporterCompression.Compressed;
            imp.SaveAndReimport();

            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (!mat)
            {
                mat = new Material(src);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else mat.CopyPropertiesFromMaterial(src);
            mat.mainTexture = tex;
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        static Color[] ReadPixels(Texture2D src)
        {
            var rt = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(src, rt);
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tmp = new Texture2D(src.width, src.height, TextureFormat.RGBA32, false);
            tmp.ReadPixels(new Rect(0, 0, src.width, src.height), 0, 0);
            tmp.Apply();
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            var px = tmp.GetPixels();
            Object.DestroyImmediate(tmp);
            return px;
        }
    }
}
#endif

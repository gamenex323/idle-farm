using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IdleChef
{
    // [NewUI] Restyles the game's existing panels to the same look as the new panels (cream card, brown lip,
    // green title ribbon, round red close button, rounded "candy" buttons). Only visuals change: every button,
    // text and script stays where it is. Controlled by Remote Config "NewUI" (false = original look).
    public static class UIReskin
    {
        // panel background sprites (title is baked into them) -> title for the new ribbon, by panel name
        static readonly HashSet<string> CardSprites = new HashSet<string> { "back panel", "new store penal", "oNLINE eARNING" };

        static readonly Dictionary<string, string> Titles = new Dictionary<string, string>
        {
            { "Setting Panel", "SETTINGS" },
            { "Harvester Panel", "HARVESTER" },
            { "Achievement Panel", "ACHIEVEMENTS" },
            { "Daily Achievements", "DAILY TASKS" },
            { "Kitchen Panel", "KITCHEN" },
            { "Resturant Panel", "RESTAURANT" },
            { "OfflineEraning Panel", "OFFLINE EARNING" },
            { "No Ads Panel", "BEST OFFER FOR YOU" },
            { "Gem Panel", "SHOP" },
        };

        // heading images with baked text that the ribbon replaces
        static readonly HashSet<string> HeadingSprites = new HashSet<string> { "KItchen", "RESTAURENT", "no ads" };

        // buttons whose label is baked into the sprite -> label to draw
        static readonly Dictionary<string, string> BakedButtons = new Dictionary<string, string>
        {
            { "RESTORE", "RESTORE" }, { "PRivacy", "PRIVACY" }, { "cLAIM", "CLAIM" }, { "claim", "CLAIM" }, { "Claim x2", "CLAIM x2" },
        };

        // plain buttons that already have their own Text child
        static readonly HashSet<string> GreenButtons = new HashSet<string> { "Rectangle 1 copy 10", "claim ad copy", "button" };
        // white baked text that would be unreadable on the cream card -> tint brown
        static readonly HashSet<string> DarkenSprites = new HashSet<string> { "REMOVE INTERRUPTIONS CAUSED BY FORCED ADS AND BANNER ADS", "ADD MONEY" };

        static readonly HashSet<string> CloseSprites = new HashSet<string> { "cross", "UISprite", "Layer 4" };

        // HUD buttons: the baked tile is replaced by a rounded candy tile; the icon comes from
        // Resources/NewUI/Icons (extracted in the editor by HudIconExtractor)
        public static readonly string[] HudSprites = { "setting", "shop", "no add", "Achievment icon", "quest", "hoverboard", "kitchen", "rest", "cd-vip-box" };
        static readonly Dictionary<string, Color> HudFace = new Dictionary<string, Color>
        {
            { "setting", UIKit.Hex("3EC6D8") }, { "shop", UIKit.Hex("57C83D") }, { "no add", UIKit.Hex("FFC83A") },
            { "Achievment icon", UIKit.Hex("3AA6FF") }, { "quest", UIKit.Hex("FFC83A") }, { "hoverboard", UIKit.Hex("FF8FC0") },
            { "kitchen", UIKit.Hex("B58CFF") }, { "rest", UIKit.Hex("A6D83C") }, { "cd-vip-box", UIKit.Hex("9C5CFF") },
        };
        // progress bars of the HUD and of the booster buttons
        static readonly HashSet<string> BarBgSprites = new HashSet<string> { "Rectangle 1834", "Rectangle 1268" };
        static readonly HashSet<string> BarFillSprites = new HashSet<string> { "Rectangle 1834 copy", "Rectangle 1268g" };

        // ---- open-panel tracking (used to hold interstitials while a panel is open; works with NewUI on or off)
        static readonly List<Transform> _panels = new List<Transform>();
        static readonly List<Transform> _cardScopes = new List<Transform>();

        public static bool AnyPanelOpen()
        {
            foreach (var p in _panels) if (p && p.gameObject.activeInHierarchy) return true;
            if (PickupPopup.IsOpen || RemoveAdsOffer.IsOpen || WorkerPanelSkin.IsOpen || UnlockPopup.IsOpen) return true;
            if (StorePanel.IsOpen || HarvesterPanelSkin.IsOpen) return true;
            return false;
        }

        public static Font PanelFont => UIKit.Font; // Lilita One (C2C-style chunky font)

        public static void Apply()
        {
            _panels.Clear();
            _cardScopes.Clear();
            foreach (var canvas in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!canvas.isRootCanvas || canvas.renderMode == RenderMode.WorldSpace) continue;
                if (canvas.name == "NewFeatures Canvas") continue;
                foreach (var img in canvas.GetComponentsInChildren<Image>(true))
                    if (img.sprite && CardSprites.Contains(img.sprite.name)) _panels.Add(img.transform);
                foreach (var t in canvas.GetComponentsInChildren<RectTransform>(true))
                {
                    if (t.name == "WorkerUpgradesPanel" || t.name == "ShopPanel") _panels.Add(t);
                    if (t.name == "PrivacyPolicy_BTN")
                    {
                        var button = t.GetComponent<Button>();
                        if (!button) continue;
                        // Wire the policy link for both UI variants without adding duplicate listeners.
                        button.onClick.RemoveListener(OpenPrivacyPolicy);
                        button.onClick.AddListener(OpenPrivacyPolicy);
                    }
                }
            }
            if (!ABTestConfig.NewUI) return;
            foreach (var canvas in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!canvas.isRootCanvas || canvas.renderMode == RenderMode.WorldSpace) continue;
                if (canvas.name == "NewFeatures Canvas") continue;
                Reskin(canvas.transform);
            }
            foreach (var scope in _cardScopes) if (scope) StyleTexts(scope);
        }

        static void OpenPrivacyPolicy() => Application.OpenURL("https://alnasrinnovations.com/privacy-policy/");

        // Crop to Craft-like text: one heavy rounded-sans font, dark brown on the light cards, white with a dark
        // outline on coloured buttons and on progress bars
        static void StyleTexts(Transform scope)
        {
            var font = PanelFont;
            foreach (var t in scope.GetComponentsInChildren<Text>(true))
            {
                if (IsOurs(t.transform, scope)) continue; // labels we built are already styled
                if (font) { t.font = font; t.fontStyle = FontStyle.Normal; }
                var role = Role(t.transform, scope);
                if (role == 0)
                {
                    t.color = UIKit.Brown;
                    foreach (var sh in t.GetComponents<Shadow>()) sh.enabled = false;
                }
                else
                {
                    t.color = Color.white;
                    var o = t.GetComponent<Outline>() ? t.GetComponent<Outline>() : t.gameObject.AddComponent<Outline>();
                    o.enabled = true;
                    o.effectColor = role == 2 ? UIKit.Navy : new Color(0, 0, 0, .4f);
                    o.effectDistance = new Vector2(2.5f, -2.5f);
                }
            }
            foreach (var t in scope.GetComponentsInChildren<TMPro.TMP_Text>(true))
                if (Role(t.transform, scope) == 0) t.color = UIKit.Brown;
        }

        static bool IsOurs(Transform t, Transform scope)
        {
            for (var p = t; p && p != scope; p = p.parent)
                if (p.name.StartsWith("NewUI_") || p.name.StartsWith("Ribbon")) return true;
            return false;
        }

        // 0 = on the card, 1 = on a coloured button, 2 = on a progress bar
        static int Role(Transform t, Transform scope)
        {
            for (var p = t; p && p != scope; p = p.parent)
            {
                var img = p.GetComponent<Image>();
                if (img && img.type == Image.Type.Filled) return 2;
                if (img && p != t)
                {
                    foreach (Transform c in p)
                    {
                        var ci = c.GetComponent<Image>();
                        if (ci && ci.type == Image.Type.Filled && c != t) return 2;
                    }
                }
                if (img && p.GetComponent<Button>() && img.enabled && img.color.a > .5f)
                {
                    Color.RGBToHSV(img.color, out _, out var sat, out _);
                    if (sat > .3f) return 1;
                }
            }
            return 0;
        }

        static void Reskin(Transform root)
        {
            var images = root.GetComponentsInChildren<Image>(true);
            foreach (var img in images)
            {
                if (!img || !img.sprite) continue;
                if (img.GetComponentInParent<WorkerPanelSkin>(true)) continue; // has its own new panel
                var n = img.sprite.name;
                var btn = img.GetComponent<Button>();

                if (System.Array.IndexOf(HudSprites, n) >= 0 && btn) HudTile(img, n);
                else if (BarBgSprites.Contains(n)) Plate(img, new Color(0.36f, 0.23f, 0.12f, 0.85f), new Color(0, 0, 0, .25f));
                else if (BarFillSprites.Contains(n)) FillBar(img);
                else if (n == "Rectangle 1") { var c = img.color; c.a = Mathf.Min(c.a, .55f); SetRounded(img, c, .45f); } // tutorial / alarm strip
                else if (CardSprites.Contains(n)) Card(img);
                else if (HeadingSprites.Contains(n)) img.enabled = false;
                else if (btn && CloseSprites.Contains(n)) Close(img);
                else if (btn && BakedButtons.TryGetValue(n, out var label)) Candy(img, n == "Claim x2" ? UIKit.Blue : UIKit.Green, n == "Claim x2" ? UIKit.BlueDark : UIKit.GreenDark, label, n == "Claim x2" ? UIKit.AdIcon : null);
                else if (btn && n == "claim ad copy") CashCandy(img);
                else if (btn && GreenButtons.Contains(n)) Candy(img, UIKit.Green, UIKit.GreenDark, null, null);
                else if (DarkenSprites.Contains(n)) img.color = UIKit.BrownSoft;
                else if (n == "Group 8") Row(img); // achievement rows
                else if (n == "Rectangle 1581") Candy(img, UIKit.Grey, UIKit.GreyDark, null, null); // locked
            }
        }

        static string TitleFor(Transform t)
        {
            for (var p = t; p; p = p.parent)
                foreach (var kv in Titles)
                    if (p.name.StartsWith(kv.Key)) return kv.Value;
            return null;
        }

        // cream card with brown lip and a green title ribbon; the baked panel art is hidden, children stay
        static void Card(Image img)
        {
            if (img.transform.Find("NewUI_Card")) return;
            var rt = (RectTransform)img.transform;
            var t0 = TitleFor(img.transform);
            if (t0 == "DAILY TASKS" || t0 == "ACHIEVEMENTS") ListPanelSize(rt);
            var size = rt.rect.size;
            img.color = new Color(1, 1, 1, 0); // invisible but still blocks clicks like before
            _cardScopes.Add(img.transform.childCount > 1 || !img.transform.parent ? img.transform : img.transform.parent);

            var card = UIKit.Rect("NewUI_Card", rt);
            card.SetAsFirstSibling();
            card.anchorMin = Vector2.zero; card.anchorMax = Vector2.one;
            float side = size.x * .035f, top = size.y * .075f, bottom = size.y * .02f;
            card.offsetMin = new Vector2(side, bottom); card.offsetMax = new Vector2(-side, -top);
            UIKit.Panel(card, false);

            var title = TitleFor(img.transform);
            if (title != null)
            {
                bool purple = title == "DAILY TASKS" || title == "BEST OFFER FOR YOU";
                float rh = Mathf.Clamp(size.y * .095f, 84, 130);
                UIKit.Ribbon(card, title, purple, new Vector2(0, -4), new Vector2(Mathf.Min(size.x * .9f, 960), rh));
                // badge on top of the ribbon (C2C clipboard badge)
                var badgeIcon = title == "DAILY TASKS" ? HudIcon("quest") : title == "ACHIEVEMENTS" ? HudIcon("Achievment icon") : null;
                if (badgeIcon)
                {
                    var badge = UIKit.Block(card, "NewUI_Badge", Color.white, UIKit.RowEdge, 8f);
                    ((RectTransform)badge.transform.parent).Place(new Vector2(.5f, 1f), new Vector2(0, rh * .5f + 34), new Vector2(116, 116));
                    var bi = UIKit.Img(badge.transform, "Icon", badgeIcon, Color.white);
                    bi.preserveAspect = true; bi.rectTransform.Stretch(12, 12, 10, 14);
                }
                if (title == "DAILY TASKS") DailyHeader.Build(img.transform, card, rh);
            }

            // showcase (rays + sparkles) behind the hero art of offer-style panels
            if (title == "OFFLINE EARNING")
            {
                var show = UIKit.Showcase(rt, "NewUI_Showcase");
                show.anchorMin = new Vector2(.09f, .42f); show.anchorMax = new Vector2(.91f, .84f);
                show.offsetMin = show.offsetMax = Vector2.zero;
                show.SetSiblingIndex(1);
            }

            // close buttons of this panel: same size as the ribbon height, sitting on the card's top-right corner
            float closeSize = Mathf.Clamp(size.y * .085f, 70, 104);
            var panel = img.transform.parent ? img.transform.parent : img.transform;
            foreach (var b in panel.GetComponentsInChildren<Button>(true))
            {
                var bi = b.GetComponent<Image>();
                if (!bi || !bi.sprite || !(CloseSprites.Contains(bi.sprite.name) || bi.sprite == UIKit.Circle)) continue;
                var br = (RectTransform)b.transform;
                br.sizeDelta = new Vector2(closeSize, closeSize) - (br.anchorMax - br.anchorMin) * 0f;
                if (br.anchorMin == br.anchorMax)
                {
                    // keep it on the card corner
                    var corner = card.TransformPoint(new Vector3(card.rect.xMax - closeSize * .2f, card.rect.yMax - closeSize * .2f, 0));
                    br.position = corner;
                }
                bi.preserveAspect = true;
            }
            if (title != null) PanelExtras(img, title);
            if (!img.GetComponent<PanelOpenAnim>())
            {
                // [Anim] our open animation replaces the old scale-from-zero effect on this panel
                foreach (var mb in img.GetComponents<MonoBehaviour>())
                    if (mb && mb.GetType().Name == "EnableScaleEffect") mb.enabled = false;
                var anim = img.gameObject.AddComponent<PanelOpenAnim>();
                anim.Base = Vector3.one * (t0 == "DAILY TASKS" || t0 == "ACHIEVEMENTS" ? 1f : 1f);
                img.transform.localScale = anim.Base;
            }
        }

        // [Daily] the daily tasks / achievements cards were smaller than the other panels and their list sat on a
        // separate pale box: make them bigger and taller, and give the list the card's own cream
        static void ListPanelSize(RectTransform bg)
        {
            const float extraH = 110f;
            bg.sizeDelta += new Vector2(0, extraH);
            bg.localScale = Vector3.one;
            var mask = bg.Find("MaskingBG") as RectTransform;
            if (mask)
            {
                mask.sizeDelta += new Vector2(0, extraH);
                foreach (var im in mask.GetComponentsInChildren<Image>(true))
                    if (im.transform == mask || im.GetComponent<ScrollRect>() || (im.transform.parent && im.transform.parent.GetComponent<ScrollRect>()))
                        im.color = UIKit.Cream;
            }
        }

        // ---------------- panel contents in the Crop to Craft style ----------------
        static Sprite Art(string path) => Resources.Load<Sprite>("NewUI/" + path);

        static Transform FindDeep(Transform root, string name)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true)) if (t.name == name) return t;
            return null;
        }

        static Text NavyLabel(Transform parent, string text, int size, Vector2 pos, Vector2 box)
        {
            var l = UIKit.Label(parent, text, size, UIKit.Brown, TextAnchor.MiddleCenter, false);
            l.name = "NewUI_Label";
            var r = l.rectTransform;
            r.anchorMin = r.anchorMax = new Vector2(.5f, .5f); r.pivot = new Vector2(.5f, .5f);
            r.anchoredPosition = pos; r.sizeDelta = box;
            l.resizeTextForBestFit = true; l.resizeTextMinSize = 18; l.resizeTextMaxSize = size;
            l.horizontalOverflow = HorizontalWrapMode.Wrap; l.verticalOverflow = VerticalWrapMode.Truncate;
            return l;
        }

        static void PriceButton(Transform btn, Transform parent, Vector2 pos, Vector2 size)
        {
            if (!btn) return;
            var r = (RectTransform)btn;
            r.SetParent(parent, true);
            r.anchorMin = r.anchorMax = new Vector2(.5f, .5f); r.pivot = new Vector2(.5f, .5f);
            r.anchoredPosition = pos; r.sizeDelta = size; r.localScale = Vector3.one;
            var img = btn.GetComponent<Image>();
            if (img) Candy(img, UIKit.Green, UIKit.GreenDark, null, null);
            foreach (var t in btn.GetComponentsInChildren<Text>(true))
            {
                t.enabled = true; t.font = UIKit.Font; t.color = Color.white; t.fontSize = Mathf.RoundToInt(size.y * .5f);
                t.resizeTextForBestFit = false; t.alignment = TextAnchor.MiddleCenter;
                t.rectTransform.anchorMin = Vector2.zero; t.rectTransform.anchorMax = Vector2.one;
                t.rectTransform.offsetMin = new Vector2(8, 4); t.rectTransform.offsetMax = new Vector2(-8, -2);
                var o = t.GetComponent<Outline>() ? t.GetComponent<Outline>() : t.gameObject.AddComponent<Outline>();
                o.effectColor = UIKit.Hex("2F6B0E"); o.effectDistance = new Vector2(3, -3);
            }
            if (!btn.GetComponent<PressScale>()) btn.gameObject.AddComponent<PressScale>();
        }

        static void PanelExtras(Image panel, string title)
        {
            var root = panel.transform;
            switch (title)
            {
                case "BEST OFFER FOR YOU": NoAdsContent(root); break;
                case "SHOP": ShopContent(root); break;
                case "SETTINGS": SettingsContent(root); break;
            }
        }

        // big art showcase, navy description, big green price button (like the reference)
        static void NoAdsContent(Transform root)
        {
            if (root.Find("NewUI_NoAdsArt")) return;
            var art = Art("Shop/NoAdsArt");
            foreach (Transform c in root)
            {
                if (c.name.StartsWith("NewUI_") || c.name.StartsWith("Ribbon")) continue;
                var i = c.GetComponent<Image>();
                if (c.name == "NoAds_BG") { if (i) i.color = new Color(1, 1, 1, 0); continue; } // holds the buy buttons
                if (i && !c.GetComponent<Button>() && art) c.gameObject.SetActive(false); // old "no ads" pictures / baked text
            }
            if (art)
            {
                var a = UIKit.Img(root, "NewUI_NoAdsArt", art, Color.white);
                a.preserveAspect = true;
                a.rectTransform.anchorMin = a.rectTransform.anchorMax = new Vector2(.5f, .5f);
                a.rectTransform.anchoredPosition = new Vector2(0, 110); a.rectTransform.sizeDelta = new Vector2(590, 418);
                a.transform.SetSiblingIndex(1);
            }
            NavyLabel(root, "REMOVE INTERRUPTIONS CAUSED BY\nFORCED ADS AND BANNER ADS", 40, new Vector2(0, -175), new Vector2(580, 110)).transform.SetAsLastSibling();
            if (!root.GetComponent<NoAdsPanelLife>()) root.gameObject.AddComponent<NoAdsPanelLife>(); // [Anim] living offer page
            var bg = FindDeep(root, "NoAds_BG");
            foreach (var n in new[] { "Buy_BTN", "Buy_BTN (1)" })
            {
                var b = bg ? bg.Find(n) : FindDeep(root, n);
                if (b) PriceButton(b, root, new Vector2(0, -320), new Vector2(330, 112));
            }
        }

        // pack art, navy pack names, big green prices: one big pack on top, two below
        static void ShopContent(Transform root)
        {
            if (root.Find("NewUI_ShopDone")) return;
            UIKit.Rect("NewUI_ShopDone", root);
            foreach (Transform c in root)
            {
                var i = c.GetComponent<Image>();
                if (i && i.sprite && i.sprite.name.StartsWith("cd-vip")) c.gameObject.SetActive(false); // old ray glows
            }
            var packs = new[] { "GemPack1 (2)", "GemPack1", "GemPack1 (1)" };
            var arts = new[] { "Shop/Pack3", "Shop/Pack1", "Shop/Pack2" };
            var pos = new[] { new Vector2(0, 245), new Vector2(-160, -115), new Vector2(160, -115) };
            var size = new[] { new Vector2(330, 215), new Vector2(250, 180), new Vector2(250, 180) };
            for (int k = 0; k < 3; k++)
            {
                var p = root.Find(packs[k]) as RectTransform;
                if (!p) continue;
                var img = p.GetComponent<Image>();
                var art = Art(arts[k]);
                if (img && art) { img.sprite = art; img.preserveAspect = true; img.color = Color.white; }
                p.anchorMin = p.anchorMax = new Vector2(.5f, .5f); p.pivot = new Vector2(.5f, .5f);
                p.anchoredPosition = pos[k]; p.sizeDelta = size[k];
                foreach (var t in p.GetComponentsInChildren<Text>(true))
                {
                    if (t.GetComponentInParent<Button>(true)) continue;
                    int pk = k == 0 ? 2 : k - 1; // GemPack1 (2) = pack 3, GemPack1 = pack 1, GemPack1 (1) = pack 2
                    var txt = IAPManager.PackCash(pk).ToString("F0") + " Cash + " + ((pk + 1) * 10) + " Gems"; // [Economy]
                    t.enabled = false;
                    NavyLabel(p, txt, 36, new Vector2(0, -size[k].y * .5f - 26), new Vector2(k == 0 ? 520 : 300, 46));
                }
                var b = p.GetComponentInChildren<Button>(true);
                if (b) PriceButton(b.transform, p, new Vector2(0, -size[k].y * .5f - 96), new Vector2(k == 0 ? 300 : 250, 92));
            }
        }

        // settings rows: icon tile, navy name, lime / grey ON-OFF switch (the old buttons still do the work)
        static void SettingsContent(Transform root)
        {
            var rows = new[] { "Music Toogler", "Sound Toogler", "Haptics Toogler" };
            var names = new[] { "MUSIC", "SOUND", "VIBRATION" };
            var icons = new[] { "Settings/Music", "Settings/Sound", "Settings/Vibration" };
            var keys = new[] { "BGSound", "SFXSound", "Haptics" };
            for (int k = 0; k < 3; k++)
            {
                var row = FindDeep(root, rows[k]) as RectTransform;
                if (!row || row.Find("NewUI_Row")) continue;
                row.sizeDelta = new Vector2(600, 120);
                var plate = UIKit.Block(row, "NewUI_Row", UIKit.RowBlue, UIKit.RowEdge, 6f);
                var pr = (RectTransform)plate.transform.parent; pr.Stretch(); pr.SetAsFirstSibling();
                var old = row.Find("Image"); if (old) old.gameObject.SetActive(false);
                var tile = UIKit.Img(plate.transform, "NewUI_IconTile", UIKit.Circle, UIKit.Blue);
                tile.rectTransform.anchorMin = tile.rectTransform.anchorMax = new Vector2(0, .5f);
                tile.rectTransform.anchoredPosition = new Vector2(70, 0); tile.rectTransform.sizeDelta = new Vector2(88, 88);
                var ic = Art(icons[k]);
                if (ic) { var ii = UIKit.Img(tile.transform, "Icon", ic, Color.white); ii.rectTransform.Stretch(16, 16, 16, 16); ii.preserveAspect = true; }
                var l = UIKit.Label(plate.transform, names[k], 46, UIKit.Brown, TextAnchor.MiddleLeft, false);
                l.name = "NewUI_Name";
                l.rectTransform.anchorMin = new Vector2(0, 0); l.rectTransform.anchorMax = new Vector2(1, 1);
                l.rectTransform.offsetMin = new Vector2(135, 0); l.rectTransform.offsetMax = new Vector2(-200, 0);
                var on = row.Find("On") as RectTransform;
                if (on)
                {
                    on.anchorMin = on.anchorMax = new Vector2(1, .5f); on.pivot = new Vector2(.5f, .5f);
                    on.anchoredPosition = new Vector2(-105, 0); on.sizeDelta = new Vector2(160, 72);
                    on.SetAsLastSibling();
                    var oi = on.GetComponent<Image>(); if (oi) oi.color = new Color(1, 1, 1, 0); // keep it clickable
                    var sw = on.gameObject.AddComponent<SettingSwitch>();
                    sw.Build(keys[k]);
                }
            }
            foreach (var n in new[] { "Restore_BTN", "PrivacyPolicy_BTN" })
            {
                var b = FindDeep(root, n);
                var bi = b ? b.GetComponent<Image>() : null;
                // The original labels are baked into the sprites that Candy replaces.
                bool restore = n == "Restore_BTN";
                var label = restore ? "RESTORE PURCHASE" : "PRIVACY POLICY";
                if (bi && !b.GetComponent<PressScale>())
                    Candy(bi, restore ? UIKit.Gold : UIKit.Blue, restore ? UIKit.GoldDark : UIKit.BlueDark, label, null);
            }

            var restoreButton = FindDeep(root, "Restore_BTN") as RectTransform;
            var privacyButton = FindDeep(root, "PrivacyPolicy_BTN") as RectTransform;
            if (restoreButton && privacyButton && restoreButton.parent == privacyButton.parent &&
                Mathf.Abs(restoreButton.localPosition.x - privacyButton.localPosition.x) < (restoreButton.rect.width + privacyButton.rect.width) * .5f)
            {
                // Leave a visible gap between stacked buttons, including their lower shadows.
                var position = restoreButton.localPosition;
                position.y = privacyButton.localPosition.y + privacyButton.rect.yMax - restoreButton.rect.yMin + 32f;
                restoreButton.localPosition = position;
            }
        }

        static void SetRounded(Image img, Color c, float radiusFrac = .3f)
        {
            var h = Mathf.Max(10f, Mathf.Min(((RectTransform)img.transform).rect.height, ((RectTransform)img.transform).rect.width));
            img.sprite = UIKit.Rounded;
            img.type = Image.Type.Sliced;
            img.color = c;
            img.pixelsPerUnitMultiplier = 40f / Mathf.Max(4f, h * radiusFrac);
            img.preserveAspect = false;
        }

        static void Lip(Image img, Color lip, float h)
        {
            var s = img.GetComponent<Shadow>();
            if (!s) s = img.gameObject.AddComponent<Shadow>();
            s.effectColor = lip;
            s.effectDistance = new Vector2(0, -Mathf.Clamp(h * .09f, 4f, 12f));
        }

        static void Candy(Image img, Color face, Color lip, string label, Sprite icon)
        {
            if (img.GetComponent<Shadow>() && img.sprite == UIKit.Rounded) return;
            var h = ((RectTransform)img.transform).rect.height;
            SetRounded(img, face);
            Lip(img, lip, h);
            if (img.GetComponent<Button>()) img.gameObject.AddComponent<PressScale>();
            foreach (var t in img.GetComponentsInChildren<Text>(true))
            {
                if (t.GetComponent<Outline>()) continue;
                var o = t.gameObject.AddComponent<Outline>();
                o.effectColor = new Color(0, 0, 0, .35f);
                o.effectDistance = new Vector2(2, -2);
            }
            if (label != null)
            {
                foreach (var t in img.GetComponentsInChildren<Text>(true)) t.enabled = false; // old baked label (no "CCLAIM:t" overlap)
                var l = UIKit.Label(img.transform, label, Mathf.RoundToInt(h * .42f), Color.white);
                l.rectTransform.Stretch(icon ? h * .9f : 10, 10, 4, 6);
                if (icon)
                {
                    var i = UIKit.Img(img.transform, "Icon", icon, Color.white);
                    i.rectTransform.Place(new Vector2(0, .5f), new Vector2(h * .55f, 2), new Vector2(h * .55f, h * .55f));
                }
            }
        }

        // green price button with the cash icon on the left (the old art had it baked in)
        static void CashCandy(Image img)
        {
            Candy(img, UIKit.Green, UIKit.GreenDark, null, null);
            if (img.transform.Find("NewUI_Cash") || !UIKit.CashIcon) return;
            var h = ((RectTransform)img.transform).rect.height;
            var i = UIKit.Img(img.transform, "NewUI_Cash", UIKit.CashIcon, Color.white);
            i.rectTransform.Place(new Vector2(0, .5f), new Vector2(h * .6f, 2), new Vector2(h * .7f, h * .7f));
            foreach (var t in img.GetComponentsInChildren<Text>(true))
            {
                var r = t.rectTransform;
                r.anchorMin = new Vector2(0, 0); r.anchorMax = new Vector2(1, 1);
                r.offsetMin = new Vector2(h * 1.05f, 0); r.offsetMax = new Vector2(-8, 0);
            }
        }

        static Dictionary<string, Sprite> _icons;

        static Sprite HudIcon(string spriteName)
        {
            if (_icons == null) _icons = new Dictionary<string, Sprite>();
            if (_icons.TryGetValue(spriteName, out var s)) return s;
            s = Resources.Load<Sprite>("NewUI/Icons/" + spriteName.Replace(" ", "_"));
            _icons[spriteName] = s;
            return s;
        }

        // HUD button -> rounded candy tile (coloured face, darker lip, soft shine) with the old icon on top
        static void HudTile(Image img, string n)
        {
            if (img.transform.Find("NewUI_Icon")) return;
            var icon = n == "cd-vip-box" ? img.sprite : HudIcon(n); // the gift art has no tile to remove
            if (!icon) return; // icons not extracted -> keep the original art
            var rt = (RectTransform)img.transform;
            float s = Mathf.Min(rt.rect.width, rt.rect.height);
            if (s < 10) s = 120;
            var face = HudFace.TryGetValue(n, out var f) ? f : UIKit.Blue;
            Color.RGBToHSV(face, out var hh, out var ss, out var vv);
            var lip = Color.HSVToRGB(hh, Mathf.Clamp01(ss * 1.1f), vv * .62f);

            img.sprite = UIKit.Rounded;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 40f / Mathf.Max(4f, s * .26f);
            img.color = face;
            img.preserveAspect = false;
            // square tile, centred where the old art was
            var size = rt.rect.size;
            if (size.x > 10 && size.y > 10 && Mathf.Abs(size.x - size.y) > 2)
            {
                float m = Mathf.Min(size.x, size.y);
                rt.sizeDelta += new Vector2(m - size.x, m - size.y);
            }
            Lip(img, lip, s);
            var outline = img.GetComponent<Outline>() ? img.GetComponent<Outline>() : img.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(1, 1, 1, .7f);
            outline.effectDistance = new Vector2(2.5f, -2.5f);

            var shine = UIKit.Img(rt, "NewUI_Shine", UIKit.Rounded, new Color(1, 1, 1, .2f));
            shine.rectTransform.anchorMin = new Vector2(0, .55f); shine.rectTransform.anchorMax = Vector2.one;
            shine.rectTransform.offsetMin = new Vector2(s * .08f, 0); shine.rectTransform.offsetMax = new Vector2(-s * .08f, -s * .06f);
            shine.pixelsPerUnitMultiplier = img.pixelsPerUnitMultiplier;
            shine.transform.SetAsFirstSibling();

            var ic = UIKit.Img(rt, "NewUI_Icon", icon, Color.white);
            ic.preserveAspect = true;
            ic.rectTransform.Stretch(s * .12f, s * .12f, s * .1f, s * .14f);
            ic.transform.SetSiblingIndex(1);
            if (!img.GetComponent<PressScale>()) img.gameObject.AddComponent<PressScale>();
        }

        static void FillBar(Image img)
        {
            if (img.sprite == UIKit.Rounded || img.GetComponent<FillMirror>()) return;
            if (img.type == Image.Type.Filled && img.fillMethod == Image.FillMethod.Horizontal)
            {
                // [BarFix] a Filled image can't draw a rounded (sliced) sprite: the corners got stretched and the
                // bar looked broken. The game keeps writing fillAmount to the original (now invisible) image and a
                // rounded child bar follows it.
                img.gameObject.AddComponent<FillMirror>().Init(img);
                return;
            }
            var h = ((RectTransform)img.transform).rect.height;
            img.sprite = UIKit.Rounded;
            img.pixelsPerUnitMultiplier = 40f / Mathf.Max(2f, h * .5f);
            if (img.type != Image.Type.Filled) img.type = Image.Type.Sliced;
            img.color = UIKit.BarFill;
        }

        // achievement / task row: inset rounded plate (so rows don't touch), readable brown title, rounded bars
        static void Row(Image img)
        {
            if (img.transform.Find("NewUI_Row")) return;
            img.color = new Color(1, 1, 1, 0); // keep it: it is the row button's click target
            var rt = (RectTransform)img.transform;
            var h = rt.rect.height;
            var plate = UIKit.Block(rt, "NewUI_Row", UIKit.RowBlue, UIKit.RowEdge, Mathf.Clamp(h * .05f, 4, 8));
            var pr = (RectTransform)plate.transform.parent;
            pr.Stretch(4, 4, h * .06f, h * .06f);
            pr.SetAsFirstSibling();
            foreach (var bar in rt.GetComponentsInChildren<Image>(true))
            {
                if (bar == img || bar.transform.IsChildOf(pr)) continue;
                if (bar.type == Image.Type.Filled) { FillBar(bar); continue; }
                foreach (Transform child in bar.transform)
                {
                    var ci = child.GetComponent<Image>();
                    if (!ci || ci.type != Image.Type.Filled) continue;
                    // bar background (parent of the filled image)
                    var bh = ((RectTransform)bar.transform).rect.height;
                    bar.sprite = UIKit.Rounded; bar.type = Image.Type.Sliced; bar.color = UIKit.BarTrack;
                    bar.pixelsPerUnitMultiplier = 40f / Mathf.Max(2f, bh * .5f);
                    var rect = (RectTransform)bar.transform;
                    if (rect.rect.height < 34) rect.sizeDelta += new Vector2(0, 34 - rect.rect.height); // chunkier bar
                    var cr = (RectTransform)child;
                    if (cr.anchorMin == Vector2.zero && cr.anchorMax == Vector2.one) { cr.offsetMin = new Vector2(4, 4); cr.offsetMax = new Vector2(-4, -4); }
                    break;
                }
            }
            LayoutRow(rt);
        }

        // Crop to Craft row layout: title + bar on the left, reward in the middle, CLAIM button on the right
        static void LayoutRow(RectTransform row)
        {
            var title = row.Find("Title") as RectTransform;
            var bar = row.Find("Fill_Bg") as RectTransform;
            var reward = row.Find("Reward_Icon") as RectTransform;
            var stars = row.Find("Star");
            if (!title || !bar || !reward) return; // unknown row layout: keep it
            var w = row.rect.width; var h = row.rect.height;
            System.Action<RectTransform, Vector2, Vector2> put = (r, pos, size) =>
            {
                r.anchorMin = r.anchorMax = new Vector2(0, .5f); r.pivot = new Vector2(0, .5f);
                r.anchoredPosition = pos; r.sizeDelta = size;
            };
            put(title, new Vector2(26, h * .2f), new Vector2(w * .58f, h * .36f));
            var tt = title.GetComponent<Text>();
            if (tt) { tt.alignment = TextAnchor.MiddleLeft; tt.resizeTextForBestFit = true; tt.resizeTextMaxSize = Mathf.RoundToInt(h * .26f); tt.resizeTextMinSize = 14; }
            put(bar, new Vector2(26, -h * .2f), new Vector2(w * .56f, 36));
            float icon = Mathf.Min(h * .34f, 52f);
            float claimW = w * .19f, claimLeft = w - 18 - claimW;
            float colW = claimLeft - 8 - (w * .6f);  // reward column between the bar and CLAIM
            float cx = w * .6f + colW * .5f;
            // C2C: reward icon on top, amount under it
            reward.anchorMin = reward.anchorMax = new Vector2(0, .5f); reward.pivot = new Vector2(.5f, .5f);
            reward.anchoredPosition = new Vector2(cx, h * .12f); reward.sizeDelta = new Vector2(icon, icon);
            var rimg = reward.GetComponent<Image>(); if (rimg) rimg.preserveAspect = true;
            var rtext = reward.GetComponentInChildren<Text>(true);
            if (rtext)
            {
                var r = rtext.rectTransform;
                r.anchorMin = r.anchorMax = new Vector2(.5f, 0); r.pivot = new Vector2(.5f, 1f);
                r.anchoredPosition = new Vector2(0, 4);
                r.sizeDelta = new Vector2(Mathf.Max(60f, colW), h * .3f);
                rtext.alignment = TextAnchor.MiddleCenter;
                rtext.horizontalOverflow = HorizontalWrapMode.Wrap;
                rtext.resizeTextForBestFit = true; rtext.resizeTextMinSize = 12; rtext.resizeTextMaxSize = Mathf.RoundToInt(h * .24f);
            }
            if (stars) stars.gameObject.SetActive(false);

            var claim = UIKit.CandyButton(row, "NewUI_Claim", UIKit.Green, UIKit.GreenDark, "CLAIM", null, Mathf.RoundToInt(h * .22f));
            var cr = (RectTransform)claim.transform;
            cr.anchorMin = cr.anchorMax = new Vector2(1, .5f); cr.pivot = new Vector2(1, .5f);
            cr.anchoredPosition = new Vector2(-18, 2); cr.sizeDelta = new Vector2(claimW, h * .5f);
            // the click wiring lives in RowClaimState: rows are cloned from this template at runtime, and
            // runtime listeners / private refs are not copied by Instantiate
            row.gameObject.AddComponent<RowClaimState>();
        }

        static void Plate(Image img, Color face, Color lip)
        {
            if (img.sprite == UIKit.Rounded) return;
            var h = ((RectTransform)img.transform).rect.height;
            SetRounded(img, face, .18f);
            Lip(img, lip, h);
        }

        // round red close button with a drawn ✕ (replaces the old art)
        static void Close(Image img)
        {
            if (img.transform.Find("NewUI_X")) return;
            var rt = (RectTransform)img.transform;
            float s = Mathf.Min(rt.rect.width, rt.rect.height);
            img.sprite = UIKit.Circle;
            img.type = Image.Type.Simple;
            img.preserveAspect = true;
            img.color = UIKit.Red;
            if (s > 110) { rt.sizeDelta = new Vector2(104, 104); s = 104; } // old art was oversized
            Lip(img, UIKit.RedDark, s);
            var ring = img.GetComponent<Outline>() ? img.GetComponent<Outline>() : img.gameObject.AddComponent<Outline>();
            ring.effectColor = Color.white; ring.effectDistance = new Vector2(4, -4); // C2C white ring
            foreach (Transform c in img.transform) c.gameObject.SetActive(false);
            var x = UIKit.Rect("NewUI_X", rt).Place(new Vector2(.5f, .5f), Vector2.zero, new Vector2(s, s));
            for (int i = 0; i < 2; i++)
            {
                var bar = UIKit.Img(x, "Bar", UIKit.Rounded, Color.white);
                bar.rectTransform.Place(new Vector2(.5f, .5f), Vector2.zero, new Vector2(s * .56f, s * .14f));
                bar.pixelsPerUnitMultiplier = 40f / Mathf.Max(2f, s * .07f);
                bar.transform.localEulerAngles = new Vector3(0, 0, i == 0 ? 45 : -45);
            }
            if (!img.GetComponent<PressScale>()) img.gameObject.AddComponent<PressScale>();
        }
    }

    // keeps the row's CLAIM button in sync: green when ready, grey otherwise, "DONE" once collected
    public class RowClaimState : MonoBehaviour
    {
        private Button _claim, _row;
        private AchievementButton _ach;
        private Image _face, _lip;
        private Text _label;
        private int _state = -1;
        private bool _wired;

        // finds the CLAIM button and the row's own Button (works on runtime clones too) and wires them once
        private bool Ensure()
        {
            if (_wired) return _claim;
            foreach (var b in GetComponentsInChildren<Button>(true)) if (b.name == "NewUI_Claim") { _claim = b; break; }
            _row = GetComponent<Button>(); if (!_row) _row = GetComponentInParent<Button>(true);
            _ach = GetComponentInParent<AchievementButton>(true);
            if (!_claim) return false;
            _face = _claim.transform.Find("Body/Face")?.GetComponent<Image>();
            _lip = _claim.transform.Find("Body/Lip")?.GetComponent<Image>();
            _label = _claim.GetLabel();
            var row = _row;
            _claim.onClick.RemoveAllListeners();
            _claim.onClick.AddListener(() => { if (row) row.onClick.Invoke(); });
            _wired = true;
            return true;
        }

        private void OnEnable() { _state = -1; Refresh(); }
        private void Update() { Refresh(); }

        private void Refresh()
        {
            if (!Ensure()) return;
            if (_ach == null) _ach = GetComponentInParent<AchievementButton>(true);
            if (_ach == null || _ach.myAchievement == null) return;
            var a = _ach.myAchievement;
            int st = a.IsCollected ? 2 : a.isCompleted ? 1 : 0;
            if (st == _state) return;
            _state = st;
            bool ready = st == 1;
            if (_face) _face.color = ready ? UIKit.Green : UIKit.Disabled;
            if (_lip) _lip.color = ready ? UIKit.GreenDark : UIKit.DisabledDark;
            if (_label) _label.text = st == 2 ? "DONE" : "CLAIM";
            _claim.interactable = ready;
            _claim.transform.DOKill();
            _claim.transform.localScale = Vector3.one;
            if (ready) _claim.transform.DOScale(1.06f, .5f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true);
        }

        private void OnDestroy() { if (_claim) _claim.transform.DOKill(); }
    }

    // C2C "COMPLETE ALL QUESTS!" header for Daily Tasks: overall progress bar (x/N), gem chest and a
    // bonus CLAIM once every task of the day is done (+5 gems, once per day)
    public class DailyHeader : MonoBehaviour
    {
        const int BonusGems = 3;
        private AcheivementsManager _am;
        private Text _count;
        private Image _fill;
        private Button _claim;
        private Image _cFace, _cLip;
        private int _state = -1;

        static string Key => "DailyAllBonus_" + System.DateTime.Now.ToString("yyyyMMdd");

        public static void Build(Transform panel, RectTransform card, float ribbonH)
        {
            if (card.Find("NewUI_DailyHeader")) return;
            var head = UIKit.Rect("NewUI_DailyHeader", card);
            head.anchorMin = new Vector2(0, 1); head.anchorMax = new Vector2(1, 1); head.pivot = new Vector2(.5f, 1);
            head.offsetMin = new Vector2(40, -(ribbonH * .5f + 200)); head.offsetMax = new Vector2(-40, -(ribbonH * .5f + 20));

            var sub = UIKit.Label(head, "COMPLETE ALL TASKS!", 50, UIKit.Brown, TextAnchor.MiddleCenter, false);
            sub.rectTransform.anchorMin = new Vector2(0, 1); sub.rectTransform.anchorMax = new Vector2(1, 1); sub.rectTransform.pivot = new Vector2(.5f, 1);
            sub.rectTransform.offsetMin = new Vector2(0, -70); sub.rectTransform.offsetMax = Vector2.zero;

            var row = UIKit.Rect("Row", head);
            row.anchorMin = new Vector2(0, 0); row.anchorMax = new Vector2(1, 0); row.pivot = new Vector2(.5f, 0);
            row.offsetMin = new Vector2(0, 6); row.offsetMax = new Vector2(0, 96);

            var dh = head.gameObject.AddComponent<DailyHeader>();
            dh._count = UIKit.Label(row, "0/5", 44, UIKit.Brown, TextAnchor.MiddleLeft, false);
            dh._count.rectTransform.anchorMin = new Vector2(0, 0); dh._count.rectTransform.anchorMax = new Vector2(0, 1);
            dh._count.rectTransform.pivot = new Vector2(0, .5f); dh._count.rectTransform.sizeDelta = new Vector2(110, 0); dh._count.rectTransform.anchoredPosition = Vector2.zero;

            var track = UIKit.Img(row, "Track", UIKit.Rounded, UIKit.BarTrack);
            track.rectTransform.anchorMin = new Vector2(0, .5f); track.rectTransform.anchorMax = new Vector2(1, .5f);
            track.rectTransform.offsetMin = new Vector2(120, -20); track.rectTransform.offsetMax = new Vector2(-250, 20);
            track.pixelsPerUnitMultiplier = 2f;
            dh._fill = UIKit.Img(track.transform, "Fill", UIKit.Rounded, UIKit.BarFill);
            dh._fill.rectTransform.anchorMin = Vector2.zero; dh._fill.rectTransform.anchorMax = new Vector2(0, 1);
            dh._fill.rectTransform.offsetMin = new Vector2(4, 4); dh._fill.rectTransform.offsetMax = new Vector2(-4, -4);
            dh._fill.pixelsPerUnitMultiplier = 2.4f;
            // segment ticks
            for (int i = 1; i < 5; i++)
            {
                var tick = UIKit.Img(track.transform, "Tick", UIKit.Rounded, new Color(1, 1, 1, .35f));
                tick.rectTransform.anchorMin = tick.rectTransform.anchorMax = new Vector2(i / 5f, .5f);
                tick.rectTransform.sizeDelta = new Vector2(4, 26);
                tick.name = "Tick" + i;
            }
            var gem = UIKit.GemIcon;
            if (gem)
            {
                var gi = UIKit.Img(row, "Gem", gem, Color.white);
                gi.rectTransform.anchorMin = gi.rectTransform.anchorMax = new Vector2(1, .5f);
                gi.rectTransform.sizeDelta = new Vector2(70, 70); gi.rectTransform.anchoredPosition = new Vector2(-250, 6);
                var amt = UIKit.Label(gi.transform, BonusGems.ToString(), 30, Color.white);
                amt.rectTransform.anchorMin = amt.rectTransform.anchorMax = new Vector2(.9f, .05f); amt.rectTransform.sizeDelta = new Vector2(50, 40);
                gi.transform.DOScale(1.12f, .7f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true);
                gi.gameObject.AddComponent<KillTweensOnDestroy>();
            }
            dh._claim = UIKit.CandyButton(row, "NewUI_BonusClaim", UIKit.Grey, UIKit.GreyDark, "CLAIM", null, 38);
            var cr = (RectTransform)dh._claim.transform;
            cr.anchorMin = cr.anchorMax = new Vector2(1, .5f); cr.pivot = new Vector2(1, .5f);
            cr.anchoredPosition = new Vector2(0, 2); cr.sizeDelta = new Vector2(180, 80);
            dh._cFace = dh._claim.transform.Find("Body/Face")?.GetComponent<Image>();
            dh._cLip = dh._claim.transform.Find("Body/Lip")?.GetComponent<Image>();
            dh._claim.onClick.AddListener(dh.Claim);

            // move the task list down so the header fits
            RectTransform list = null;
            foreach (var t in panel.GetComponentsInChildren<RectTransform>(true)) if (t.name == "MaskingBG") { list = t; break; }
            if (list)
            {
                var corners = new Vector3[4];
                list.GetWorldCorners(corners);
                float listTop = card.InverseTransformPoint(corners[1]).y;
                float headBottom = card.rect.yMax - (ribbonH * .5f + 210);
                float d = listTop - headBottom;
                if (d > 0)
                {
                    float scale = list.lossyScale.y > 0 ? card.lossyScale.y / list.lossyScale.y : 1f;
                    d *= scale;
                    if (!Mathf.Approximately(list.anchorMin.y, list.anchorMax.y)) list.offsetMax -= new Vector2(0, d);
                    else { list.sizeDelta -= new Vector2(0, d); list.anchoredPosition -= new Vector2(0, d * (1 - list.pivot.y)); }
                }
            }
        }

        void Refresh()
        {
            if (!_am) _am = FindFirstObjectByType<AcheivementsManager>(FindObjectsInactive.Include);
            if (!_am || _am.dailyAchievements == null) return;
            int n = _am.dailyAchievements.Count, done = 0;
            foreach (var a in _am.dailyAchievements) if (a.isCompleted || a.IsCollected) done++;
            _count.text = done + "/" + n;
            _fill.rectTransform.anchorMax = new Vector2(n > 0 ? (float)done / n : 0, 1);
            _fill.enabled = done > 0;
            int st = IdleChefGameData.GetBool(Key) ? 2 : (done >= n && n > 0) ? 1 : 0;
            if (st == _state) return;
            _state = st;
            if (_cFace) _cFace.color = st == 1 ? UIKit.Green : UIKit.Grey;
            if (_cLip) _cLip.color = st == 1 ? UIKit.GreenDark : UIKit.GreyDark;
            var l = _claim.GetLabel(); if (l) l.text = st == 2 ? "DONE" : "CLAIM";
            _claim.interactable = st == 1;
            _claim.transform.DOKill(); _claim.transform.localScale = Vector3.one;
            if (st == 1) _claim.transform.DOScale(1.06f, .5f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true);
        }

        void OnEnable() { _state = -1; if (_count) Refresh(); }
        void Update() { Refresh(); }
        void OnDestroy() { if (_claim) _claim.transform.DOKill(); }

        void Claim()
        {
            if (_state != 1) return;
            IdleChefGameData.SetBool(Key, true);
            if (EconomyManager.Instance) EconomyManager.Instance.AddGems(BonusGems);
            if (EconomyManager.Instance) GameProgressTrackingEvents.Instance?.LogProgressionEvent("Daily_AllTasks_Bonus", BonusGems, EconomyManager.Instance.GameEconomy);
            Refresh();
        }
    }

    // C2C style ON / OFF switch drawn over the settings button; reads the same saved setting as SoundsHandler
    public class SettingSwitch : MonoBehaviour
    {
        private string _key;
        private Image _track, _knob;
        private Text _label;
        private int _state = -1;

        public void Build(string key)
        {
            _key = key;
            var r = (RectTransform)transform;
            _track = UIKit.Img(r, "NewUI_Track", UIKit.Rounded, UIKit.Green); _track.rectTransform.Stretch(); _track.raycastTarget = false;
            _track.pixelsPerUnitMultiplier = .9f;
            var o = _track.gameObject.AddComponent<Shadow>(); o.effectColor = new Color(0, 0, 0, .25f); o.effectDistance = new Vector2(0, -5);
            _label = UIKit.Label(_track.transform, "ON", 34, Color.white); _label.raycastTarget = false;
            _knob = UIKit.Img(_track.transform, "Knob", UIKit.Circle, Color.white); _knob.raycastTarget = false;
            _knob.rectTransform.anchorMin = _knob.rectTransform.anchorMax = new Vector2(0, .5f);
            _knob.rectTransform.sizeDelta = new Vector2(58, 58);
            Refresh();
        }

        void Update() { Refresh(); }

        void Refresh()
        {
            if (!_track) return;
            int st = IdleChefGameData.GetBool(_key) ? 0 : 1; // saved true = turned off
            if (st == _state) return;
            bool first = _state < 0;
            _state = st;
            bool on = st == 1;
            _track.color = on ? UIKit.Green : UIKit.Grey;
            _label.text = on ? "ON" : "OFF";
            var lr = _label.rectTransform; lr.anchorMin = Vector2.zero; lr.anchorMax = Vector2.one;
            lr.offsetMin = on ? new Vector2(12, 0) : new Vector2(70, 0); lr.offsetMax = on ? new Vector2(-70, 0) : new Vector2(-12, 0);
            float x = on ? 160 - 40 : 40;
            _knob.rectTransform.DOKill();
            if (first) _knob.rectTransform.anchoredPosition = new Vector2(x, 0);
            else _knob.rectTransform.DOAnchorPosX(x, .15f).SetUpdate(true);
        }

        void OnDestroy() { if (_knob) _knob.rectTransform.DOKill(); }
    }

    // [BarFix] rounded bar that follows a horizontal Filled image's fillAmount
    public class FillMirror : MonoBehaviour
    {
        // serialized so runtime clones of a reskinned row keep pointing at their own bar
        [SerializeField] private Image _src;
        [SerializeField] private RectTransform _bar;
        private float _last = -1;

        private void OnEnable() { _last = -1; }

        public void Init(Image src)
        {
            _src = src;
            var c = src.color; src.color = new Color(c.r, c.g, c.b, 0f);
            var img = UIKit.Img(src.transform, "NewUI_Fill", UIKit.Rounded, UIKit.BarFill);
            img.raycastTarget = false;
            img.transform.SetAsFirstSibling();
            _bar = img.rectTransform;
            var h = ((RectTransform)src.transform).rect.height;
            img.pixelsPerUnitMultiplier = 40f / Mathf.Max(2f, h * .5f);
            var gloss = UIKit.Img(img.transform, "Gloss", UIKit.Rounded, new Color(1, 1, 1, .28f));
            gloss.raycastTarget = false;
            gloss.rectTransform.anchorMin = new Vector2(0, .55f); gloss.rectTransform.anchorMax = new Vector2(1, .9f);
            gloss.rectTransform.offsetMin = new Vector2(h * .25f, 0); gloss.rectTransform.offsetMax = new Vector2(-h * .25f, 0);
            gloss.pixelsPerUnitMultiplier = img.pixelsPerUnitMultiplier * 2f;
            LateUpdate();
        }

        private void LateUpdate()
        {
            if (!_src) _src = GetComponent<Image>();
            if (!_bar) { var b = transform.Find("NewUI_Fill"); if (b) _bar = (RectTransform)b; }
            if (!_src || !_bar) return;
            var f = Mathf.Clamp01(_src.fillAmount);
            var w = ((RectTransform)_src.transform).rect.width;
            var h = ((RectTransform)_src.transform).rect.height;
            if (Mathf.Approximately(f, _last) && _bar.rect.height > 0) return;
            _last = f;
            _bar.gameObject.SetActive(f > .001f);
            bool fromRight = _src.fillOrigin == (int)Image.OriginHorizontal.Right;
            // at least as wide as it is tall, so the rounded ends never squash
            float width = Mathf.Max(h, f * w);
            _bar.anchorMin = new Vector2(fromRight ? 1 : 0, 0);
            _bar.anchorMax = new Vector2(fromRight ? 1 : 0, 1);
            _bar.pivot = new Vector2(fromRight ? 1 : 0, .5f);
            _bar.anchoredPosition = Vector2.zero;
            _bar.sizeDelta = new Vector2(Mathf.Min(width, w), 0);
        }
    }

    // [Anim] the game's own Remove Ads page (the one players really see): after the card / items pop in, the art
    // floats with a light sweep across it and twinkling sparkles, and the price button hops with a shine every
    // couple of seconds. Starts just after PanelOpenAnim (which resets item tweens) and stops cleanly on close.
    public class NoAdsPanelLife : MonoBehaviour
    {
        RectTransform _art, _artClip, _buy, _clip;
        readonly List<RectTransform> _sparks = new List<RectTransform>();
        Vector2 _artPos;
        Sequence _loop;
        Tween _start;

        void Find()
        {
            if (!_art)
            {
                _art = transform.Find("NewUI_NoAdsArt") as RectTransform;
                if (_art) _artPos = _art.anchoredPosition;
            }
            if (_art && !_artClip)
            {
                // children of the art, so they float with it; the clip keeps the sweep inside the picture
                _artClip = UIKit.Rect("NewUI_ArtClip", _art).Stretch(14, 14, 14, 14);
                _artClip.gameObject.AddComponent<RectMask2D>();
                var spots = new[] { new Vector2(.12f, .78f), new Vector2(.86f, .86f), new Vector2(.62f, .22f), new Vector2(.3f, .18f) };
                for (int k = 0; k < spots.Length; k++)
                {
                    var sp = UIKit.Img(_art, "NewUI_Spark", UIKit.Rays, new Color(1f, .97f, .75f, 1f));
                    sp.raycastTarget = false;
                    var r = sp.rectTransform;
                    r.anchorMin = r.anchorMax = spots[k];
                    r.anchoredPosition = Vector2.zero; r.sizeDelta = new Vector2(70, 70);
                    r.localScale = Vector3.zero;
                    _sparks.Add(r);
                }
            }
            if (!_buy)
                foreach (var b in GetComponentsInChildren<Button>(true))
                    if (b.gameObject.activeSelf && b.GetComponent<InAppBtnHandler>()) { _buy = (RectTransform)b.transform; break; }
            if (_buy && !_clip)
            {
                _clip = UIKit.Rect("NewUI_ShineClip", _buy).Stretch(6, 6, 10, 6);
                _clip.gameObject.AddComponent<RectMask2D>();
                _clip.SetAsLastSibling();
            }
        }

        void OnEnable()
        {
            Find();
            _start = DOVirtual.DelayedCall(.45f, StartLoops, true).SetLink(gameObject);
        }

        void StartLoops()
        {
            if (!isActiveAndEnabled) return;
            if (_art)
            {
                _art.anchoredPosition = _artPos;
                _art.DOAnchorPosY(_artPos.y + 14f, 1.2f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true);
            }
            for (int k = 0; k < _sparks.Count; k++)
            {
                var sp = _sparks[k];
                sp.localScale = Vector3.zero;
                DOTween.Sequence().SetUpdate(true).SetLink(sp.gameObject).SetTarget(sp)
                    .AppendInterval(.35f + k * .45f)
                    .Append(sp.DOScale(1f, .35f).SetEase(Ease.OutBack))
                    .Join(sp.DOLocalRotate(new Vector3(0, 0, 90), .7f, RotateMode.FastBeyond360))
                    .Append(sp.DOScale(0f, .35f).SetEase(Ease.InBack))
                    .AppendInterval(.9f)
                    .SetLoops(-1);
            }
            _loop = DOTween.Sequence().SetUpdate(true).SetLink(gameObject)
                .AppendCallback(Bounce)
                .AppendInterval(.5f)
                .AppendCallback(ArtSweep)
                .AppendInterval(1.6f)
                .SetLoops(-1);
        }

        static void Sweep(RectTransform clip, float width, float alpha, float time)
        {
            if (!clip || !clip.gameObject.activeInHierarchy) return;
            var sh = UIKit.Img(clip, "Sweep", UIKit.Rounded, new Color(1, 1, 1, alpha));
            sh.raycastTarget = false;
            var r = sh.rectTransform;
            r.anchorMin = new Vector2(0, 0); r.anchorMax = new Vector2(0, 1);
            r.sizeDelta = new Vector2(width, clip.rect.height * .6f); r.localEulerAngles = new Vector3(0, 0, -20);
            r.anchoredPosition = new Vector2(-width * 1.5f, 0);
            r.DOAnchorPosX(clip.rect.width + width * 1.5f, time).SetEase(Ease.InOutSine).SetUpdate(true)
                .OnComplete(() => { if (sh) Destroy(sh.gameObject); });
        }

        void ArtSweep() { Sweep(_artClip, 90f, .3f, .8f); }

        void Bounce()
        {
            if (!_buy || !_buy.gameObject.activeInHierarchy) return;
            // a hop + wiggle (position / rotation), so it never fights the press scale on the same button
            _buy.DOComplete();
            _buy.DOPunchAnchorPos(new Vector2(0, 16f), .45f, 5, .6f).SetUpdate(true);
            _buy.DOPunchRotation(new Vector3(0, 0, 4f), .45f, 6, .7f).SetUpdate(true);
            Sweep(_clip, 50f, .4f, .6f);
        }

        void OnDisable()
        {
            if (_start != null) _start.Kill();
            if (_loop != null) _loop.Kill();
            _loop = null;
            foreach (var sp in _sparks) if (sp) { DOTween.Kill(sp); sp.DOKill(); sp.localScale = Vector3.zero; sp.localEulerAngles = Vector3.zero; }
            if (_art) { _art.DOKill(); _art.anchoredPosition = _artPos; }
            if (_buy) { _buy.DOComplete(); _buy.localEulerAngles = Vector3.zero; }
            if (_clip) foreach (Transform c in _clip) Destroy(c.gameObject);
            if (_artClip) foreach (Transform c in _artClip) Destroy(c.gameObject);
        }
    }

    // [Anim] every restyled panel: the card pops in and its items (rows, packs, buttons, list entries) follow one
    // by one. Unscaled time, short, and everything is reset when the panel closes so nothing stays half-faded.
    public class PanelOpenAnim : MonoBehaviour
    {
        readonly List<Transform> _items = new List<Transform>();
        public Vector3 Base = Vector3.one;

        void OnEnable()
        {
            var _base = Base;
            transform.DOKill();
            transform.localScale = _base * .86f;
            transform.DOScale(_base, .32f).SetEase(Ease.OutBack).SetUpdate(true);
            Collect();
            UIKit.StaggerPop(_items, .1f, .05f);
        }

        void OnDisable()
        {
            transform.DOKill();
            transform.localScale = Base;
            foreach (var t in _items)
            {
                if (!t) continue;
                t.DOKill(); t.localScale = Vector3.one;
                var cg = t.GetComponent<CanvasGroup>();
                if (cg) { cg.DOKill(); cg.alpha = 1; }
            }
        }

        void Collect()
        {
            _items.Clear();
            var sr = GetComponentInChildren<ScrollRect>(true);
            foreach (Transform c in transform)
            {
                if (!c.gameObject.activeSelf || c.name == "NewUI_Card") continue;
                if (sr && sr.transform.IsChildOf(c) && sr.content)
                {
                    // list panels: animate the first rows instead of the whole list
                    int n = 0;
                    foreach (Transform row in sr.content)
                        if (row.gameObject.activeSelf && n++ < 8) _items.Add(row);
                    continue;
                }
                var b = c.GetComponent<Button>();
                var bi = b ? b.GetComponent<Image>() : null;
                if (bi && bi.sprite == UIKit.Circle) continue; // close button stays put
                _items.Add(c);
            }
        }
    }
}

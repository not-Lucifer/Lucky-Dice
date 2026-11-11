using UnityEngine;
using UnityEngine.UI;

namespace LuckyDice
{
    /// <summary>
    /// Entire HUD built in code with uGUI (no prefabs, no EventSystem needed: all input is keyboard/mouse polling).
    /// </summary>
    public class HudUI : MonoBehaviour
    {
        static readonly Color Gold = new Color(1f, 0.85f, 0.25f);

        Camera cam;
        Font font;
        RectTransform canvasRect;

        Text timerText, statsText, statusText, toastText, luckyText;
        Text hpText, armorText;
        Text panelTitle, panelBody;
        Image dawnFill, hpFill, armorFill, cdFill, panelBg;
        readonly Image[] reelBg = new Image[3];
        readonly Text[] reelText = new Text[3];

        float toastTimer;
        int floatsAlive;

        public static HudUI Create(Transform parent, Camera cam)
        {
            var go = new GameObject("HUD");
            go.transform.SetParent(parent, false);
            var hud = go.AddComponent<HudUI>();
            hud.cam = cam;
            hud.Build();
            return hud;
        }

        // ------------------------------------------------------------------ build

        void Build()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Font.CreateDynamicFontFromOSFont("Arial", 16);

            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasRect = gameObject.GetComponent<RectTransform>();

            Vector2 topC = new Vector2(0.5f, 1f);
            Vector2 botC = new Vector2(0.5f, 0f);

            // Top centre: dawn timer
            timerText = AddText(canvasRect, "Timer", topC, topC, new Vector2(0, -18), new Vector2(700, 60), 46, TextAnchor.MiddleCenter, Color.white);
            AddBar(canvasRect, "DawnBar", topC, topC, new Vector2(0, -84), new Vector2(620, 14), new Color(0, 0, 0, 0.55f), new Color(1f, 0.7f, 0.3f), out dawnFill);

            // Top left: score block
            Vector2 tl = new Vector2(0f, 1f);
            statsText = AddText(canvasRect, "Stats", tl, tl, new Vector2(30, -20), new Vector2(600, 150), 30, TextAnchor.UpperLeft, Color.white);

            // Top right: active effects
            Vector2 tr = new Vector2(1f, 1f);
            statusText = AddText(canvasRect, "Status", tr, tr, new Vector2(-30, -20), new Vector2(700, 150), 30, TextAnchor.UpperRight, Gold);

            // Bottom left: health + armor
            Vector2 bl = new Vector2(0f, 0f);
            AddBar(canvasRect, "HpBar", bl, bl, new Vector2(30, 62), new Vector2(440, 30), new Color(0, 0, 0, 0.55f), new Color(0.9f, 0.25f, 0.3f), out hpFill);
            hpText = AddText(hpFill.transform.parent, "HpText", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(440, 30), 22, TextAnchor.MiddleCenter, Color.white);
            AddBar(canvasRect, "ArmorBar", bl, bl, new Vector2(30, 24), new Vector2(440, 26), new Color(0, 0, 0, 0.55f), new Color(0.35f, 0.6f, 1f), out armorFill);
            armorText = AddText(armorFill.transform.parent, "ArmorText", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(440, 26), 20, TextAnchor.MiddleCenter, Color.white);

            // Bottom centre: the three pachinko reels + cooldown bar + lucky number
            luckyText = AddText(canvasRect, "Lucky", botC, botC, new Vector2(0, 178), new Vector2(700, 40), 30, TextAnchor.MiddleCenter, Gold);
            for (int i = 0; i < 3; i++)
            {
                float x = (i - 1) * 112f;
                reelBg[i] = AddImage(canvasRect, "Reel" + i, botC, botC, new Vector2(x, 72), new Vector2(100, 100), new Color(0.12f, 0.12f, 0.2f, 0.9f));
                reelText[i] = AddText(reelBg[i].transform, "ReelText", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(100, 100), 70, TextAnchor.MiddleCenter, Color.white);
            }
            AddBar(canvasRect, "CdBar", botC, botC, new Vector2(0, 44), new Vector2(330, 14), new Color(0, 0, 0, 0.55f), new Color(0.7f, 0.95f, 1f), out cdFill);

            // Centre toast
            Vector2 mid = new Vector2(0.5f, 0.72f);
            toastText = AddText(canvasRect, "Toast", mid, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1200, 100), 54, TextAnchor.MiddleCenter, Gold);

            // Full-screen panel (title screen, jackpot, shop, game over)
            panelBg = AddImage(canvasRect, "Panel", Vector2.zero, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Color(0f, 0f, 0.05f, 0.82f));
            var prt = panelBg.rectTransform;
            prt.anchorMin = Vector2.zero;
            prt.anchorMax = Vector2.one;
            prt.offsetMin = Vector2.zero;
            prt.offsetMax = Vector2.zero;
            Vector2 c = new Vector2(0.5f, 0.5f);
            panelTitle = AddText(panelBg.transform, "PanelTitle", c, c, new Vector2(0, 250), new Vector2(1500, 140), 96, TextAnchor.MiddleCenter, Gold);
            panelBody = AddText(panelBg.transform, "PanelBody", c, c, new Vector2(0, -40), new Vector2(1500, 600), 40, TextAnchor.MiddleCenter, Color.white);
            panelBg.gameObject.SetActive(false);
        }

        static Text MakeTextOn(GameObject go, Font f, int size, TextAnchor align, Color color)
        {
            var t = go.AddComponent<Text>();
            t.font = f;
            t.fontSize = size;
            t.alignment = align;
            t.color = color;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.text = "";
            return t;
        }

        Text AddText(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, int fontSize, TextAnchor align, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return MakeTextOn(go, font, fontSize, align, color);
        }

        Image AddImage(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        void AddBar(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, Color bgColor, Color fillColor, out Image fill)
        {
            var bg = AddImage(parent, name, anchor, pivot, pos, size, bgColor);
            fill = AddImage(bg.transform, "Fill", Vector2.zero, new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero, fillColor);
            var rt = fill.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        static void SetFill(Image fill, float pct)
        {
            fill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(pct), 1f);
        }

        // ------------------------------------------------------------------ public API

        public void ShowPanel(string title, string body)
        {
            panelTitle.text = title;
            panelBody.text = body;
            panelBg.gameObject.SetActive(true);
        }

        public void HidePanel()
        {
            panelBg.gameObject.SetActive(false);
        }

        public void SetPanelBody(string body)
        {
            panelBody.text = body;
        }

        public void Toast(string text, float seconds)
        {
            toastText.text = text;
            toastTimer = seconds;
        }

        public void FloatText(Vector3 worldPos, string text, Color color, int size)
        {
            if (floatsAlive >= 40 || cam == null) return;
            Vector2 sp = cam.WorldToScreenPoint(worldPos);
            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, sp, null, out local);
            var t = AddText(canvasRect, "Float", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), local, new Vector2(300, 80), size, TextAnchor.MiddleCenter, color);
            t.text = text;
            var f = t.gameObject.AddComponent<FloatingText>();
            f.Owner = this;
            floatsAlive++;
        }

        public void FloatDied()
        {
            floatsAlive = Mathf.Max(0, floatsAlive - 1);
        }

        public void Refresh(GameManager g)
        {
            float remain = Mathf.Max(0f, GameConfig.SurviveSeconds - g.Elapsed);
            int m = (int)(remain / 60f);
            int s = (int)(remain % 60f);
            timerText.text = "DAWN IN " + m.ToString("00") + ":" + s.ToString("00");
            SetFill(dawnFill, g.Elapsed / GameConfig.SurviveSeconds);

            statsText.text = "SCORE  " + g.Score + "\nSOULS  " + g.Souls + "   [B] shop\nKILLS  " + g.Kills;

            var p = g.Player;
            SetFill(hpFill, p.Health / p.MaxHealth);
            hpText.text = "HP  " + Mathf.CeilToInt(p.Health) + " / " + Mathf.CeilToInt(p.MaxHealth);
            SetFill(armorFill, p.MaxArmor > 0f ? p.Armor / p.MaxArmor : 0f);
            armorText.text = "ARMOR  " + Mathf.CeilToInt(p.Armor) + " / " + Mathf.CeilToInt(p.MaxArmor);

            SetFill(cdFill, g.RollCooldownTotal > 0f ? 1f - g.RollCooldownRemaining / g.RollCooldownTotal : 1f);

            var dice = g.Dice;
            luckyText.text = "LUCKY NUMBER  " + dice.LuckyNumber;
            for (int i = 0; i < 3; i++)
            {
                if (i < dice.History.Count)
                {
                    int v = dice.History[i];
                    reelText[i].text = v.ToString();
                    reelText[i].color = (v == dice.LuckyNumber) ? Gold : Color.white;
                    reelBg[i].color = new Color(0.2f, 0.18f, 0.32f, 0.95f);
                }
                else
                {
                    reelText[i].text = "?";
                    reelText[i].color = new Color(1f, 1f, 1f, 0.3f);
                    reelBg[i].color = new Color(0.12f, 0.12f, 0.2f, 0.9f);
                }
            }

            string status = "";
            if (g.CritTimer > 0f) status += "CRITICAL x" + GameConfig.CritMultiplier.ToString("0") + "   " + g.CritTimer.ToString("0.0") + "s\n";
            if (g.DebuffTimer > 0f) status += "ENEMIES DEBUFFED   " + g.DebuffTimer.ToString("0.0") + "s\n";
            statusText.text = status;

            if (toastTimer > 0f)
            {
                toastTimer -= Time.deltaTime;
                if (toastTimer <= 0f) toastText.text = "";
            }
        }
    }
}

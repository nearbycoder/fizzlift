using System;
using UnityEngine;

namespace Fizzlift
{
public partial class Flight
{
    static readonly Color Ink = C("0E2025"), Mid = C("253D42"), Dim = C("425657"), Paper = C("EEEBDD"),
                          Yellow = C("FFB533"), Poppy = C("C14B31"), Mint = C("7CD1BC"), Blue = C("205D61");
    static readonly Color White = Color.white, Shade = new Color(.021f, .053f, .061f, .793f),
                          Soft = new Color(.021f, .043f, .051f, .31f);
    const TextAnchor L = TextAnchor.MiddleLeft, R = TextAnchor.MiddleRight, M = TextAnchor.MiddleCenter;
    Font displayFont, bold, book;
    Texture2D titleFade;
    GUIStyle type;
    float W, H, scale;
    Rect safe;
    void LoadType()
    {
        stops = Resources.Load<Texture2D>("Stops");
        marks = Resources.Load<Texture2D>("Marks");
        titleFade = new Texture2D(256, 1, TextureFormat.RGBA32, false);
        titleFade.wrapMode = TextureWrapMode.Clamp;
        for (int i = 0; i < 256; i++)
            titleFade.SetPixel(
                i, 0, new Color(.027f, .059f, .067f, .953f * (1 - Mathf.SmoothStep(0, 1, (i - 47) / 141f))));
        titleFade.Apply();
        displayFont = Resources.Load<Font>("Type/Display");
        bold = Resources.Load<Font>("Type/Heavy");
        book = Resources.Load<Font>("Type/Book");
    }
    void Layout()
    {
        safe = Screen.safeArea;
        safe.y = Screen.height - safe.yMax;
        bool sheet = Mobile && page != Page.Play && page != Page.Guide && page != Page.Title;
        scale = sheet ? Mathf.Min(safe.width / 1146f, safe.height / 664f)
                      : Mathf.Min(safe.width / 1210f, safe.height / 720f);
        W = safe.width / scale;
        H = safe.height / scale;
    }
    void RectFill(float x, float y, float w, float h, Color c, float radius = 0)
    {
        if (w <= 0 || h <= 0)
            return;
        GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, c, 0,
                        Mathf.Min(radius, Mathf.Min(w, h) * .5f));
    }
    void Card(float x, float y, float w, float h, Color c, float round = 6, float depth = 3)
    {
        RectFill(x, y + depth, w, h, Soft, round);
        RectFill(x, y, w, h, c, round);
    }
    void Txt(string s, float x, float y, float w, float h, int size, Color c, TextAnchor align = M,
             Font font = null, bool wrap = false)
    {
        if (Event.current.type != EventType.Repaint)
            return;
        if (type == null)
            type = new GUIStyle(GUI.skin.label) { padding = new RectOffset(0, 0, 0, 0),
                                                  margin = new RectOffset(0, 0, 0, 0), richText = false };
        type.font = font ? font : displayFont;
        type.fontSize = size;
        type.alignment = align;
        type.normal.textColor = c;
        type.wordWrap = wrap;
#if FIZZ_PROOF && UNITY_STANDALONE
        CheckText(s, w, h, wrap);
#endif
        GUI.Label(new Rect(x, y, w, h), s, type);
    }
    void Note(string s, float x, float y, float w, float h, int size, Color c,
              TextAnchor align = L) => Txt(s, x, y, w, h, size, c, align, bold, true);
    void Stroke(string s, float x, float y, float w, float h, int size, Color c, int edge = 3)
    {
        for (int i = 0; i < 8; i++)
            Txt(s, x + edge * Mathf.Cos(i * .7854f), y + edge * Mathf.Sin(i * .7854f) + edge * .42f, w, h, size,
                Ink);
        Txt(s, x, y, w, h, size, c);
    }
    bool Button(string label, float x, float y, float w, float h, Color color, int size = 25, bool enabled = true)
    {
        Rect box = new Rect(x, y, w, h);
        bool hover = enabled && !Mobile && box.Contains(Event.current.mousePosition);
        bool down = hover && Input.GetMouseButton(0);
        y += down ? 3 : hover ? -1 : 0;
        PaintButton(x, y, w, h, color, hover, down, enabled);
        Txt(label, x + 2, y - 1, w - 4, h, size,
            color == Mid || color == Blue || color == Poppy || color == Ink || color == Dusk ? Frost : Ink);
        return enabled && GUI.Button(box, GUIContent.none, GUIStyle.none);
    }
    void Meter(float x, float y, float w, float h, float fill, Color c)
    {
        RectFill(x, y, w, h, Ink, h);
        RectFill(x + 3, y + 3, w - 6, h - 6, Mid, h);
        RectFill(x + 3, y + 3, (w - 6) * Mathf.Clamp01(fill), h - 6, c, h);
    }
    static string Num(int n) => n.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
    void Wordmark(float x, float y, float factor)
    {
        var old = GUI.matrix;
        GUIUtility.ScaleAroundPivot(new Vector2(factor, factor), new Vector2(x, y));
        Wings(x + 41, y + 39, 34, Yellow);
        Txt("AIRBORNE BOTTLING WORKS", x + 97, y + 17, 346, 42, 20, Cool, L, bold);
        Txt("FIZZLIFT", x - 2, y + 33, 545, 173, 138, Deep, L);
        Txt("FIZZLIFT", x - 5, y + 26, 545, 173, 138, Frost, L);
        RectFill(x + 4, y + 198, 354, 3, Yellow);
        Slashes(x + 373, y + 192, 6, Yellow, 15);
        GUI.matrix = old;
    }
    void Title()
    {
        GUI.DrawTexture(new Rect(-safe.x / scale, -safe.y / scale, Screen.width / scale, Screen.height / scale),
                        titleFade);
        float x = W * .216f - 168, y = H * .5f - 298;
        Wordmark(x, y, 1);

        float a = x + 4, b = y + 288;
        int k = r.stage;
        Icon(Sign.Route, a, y + 222, 25, Mint);
        Txt(r.won ? "ROUTE COMPLETE" : ("0" + (k + 1) + "   /   " + Run.Places[k].ToUpperInvariant()), a + 36,
            y + 215, 301, 39, 20, Paper, L, bold);
        if (r.day > 0 && !r.won)
            Txt("SHIFT " + r.day, a + 265, y + 215, 115, 39, 20, Mint, R, bold);
        for (int j = 0; j < Run.Count; j++)
            RectFill(a + j * 64.5f, y + 262, 59, 5, r.won || j < k ? Mint : j == k ? Yellow : LineColor, 2);
        if (ActionButton(Sign.Play,
                         r.won       ? "FLIGHT REPORT"
                         : r.day > 0 ? "CONTINUE"
                                     : "START HUNT",
                         a, b, 382, 75, Yellow, 36, true))
            Continue();
        if (ActionButton(Sign.Book, "HOW TO PLAY", a, b + 90, 382, 58, Paper, 24, true))
        {
            previous = page;
            SetPage(Page.Help);
        }
        if (ActionButton(Sign.Target, "FIELD GUIDE", a, b + 162, 195, 58, Dusk, 22))
        {
            OpenGuide(crew < 0 ? k : crew);
        }
        if (ActionButton(Sign.Adjust, "SETTINGS", a + 207, b + 162, 175, 58, Dusk, 22))
        {
            previous = page;
            SetPage(Page.Settings);
        }
        Txt("FIZZLIFT   /   V" + Application.version, a, y + 544, 304, 32, 16, Steel, L, bold);
        float cx = Mathf.Min(W * .661f - 194, W - 559), cy = H - 87;
        Card(cx, cy, 388, 59, Ink);
        if (Button("", cx, cy, 58, 59, Mid))
            CycleCrew(-1);
        if (Button("", cx + 330, cy, 58, 59, Mid))
            CycleCrew(1);
        Icon(Sign.Prev, cx + 16, cy + 16, 26, Paper);
        Icon(Sign.Next, cx + 346, cy + 16, 26, Paper);
        if (GUI.Button(new Rect(cx + 58, cy, 272, 59), GUIContent.none, GUIStyle.none))
            OpenGuide(crew < 0 ? k : crew, crew < 0 ? 0 : 3);
        Icon(Sign.Book, cx + 78, cy + 16, 26, Mint);
        Txt(crew < 0 ? "MEET THE CREW" : Run.Kings[crew].ToUpperInvariant(), cx + 113, cy + 2, 206, 36, 22, Frost,
            L);
        Rail(cx + 116, cy + 41, 186, crew + 2, 7, Yellow, LineColor, 4);
        if (Application.platform != RuntimePlatform.WebGLPlayer && !Mobile &&
            ActionButton(Sign.Exit, "QUIT", W - 145, H - 76, 118, 46, Mid, 19))
            Application.Quit();
    }
    void OnGUI()
    {
        if (Event.current.type == EventType.Layout || hideHud)
            return;
        GUI.matrix = Matrix4x4.TRS(new Vector3(safe.x, safe.y, 0), Quaternion.identity, U(scale));
        if (page == Page.Title)
            Title();
        else if (page == Page.Guide)
            FieldGuide();
        else if (page == Page.Play)
            Hud();
        else
        {
            RectFill(-W, -H, 3 * W, 3 * H, Shade);
            float x = W / 2 - 537, y = H / 2 - 316;
            if (page == Page.Board)
                Board(x, y);
            if (page == Page.Shop)
                Shop(x, y);
            if (page == Page.Atlas)
                Atlas(x, y);
            if (page == Page.Help)
                Help(x, y);
            if (page == Page.Settings)
                Settings(x, y);
            if (page == Page.Pause)
                Pause(x, y);
            if (page == Page.Finale || page == Page.Confirm)
                Ending(x, y);
        }
        if (saveMessage != "")
            Stroke(saveMessage, 0, H - 38, W, 30, 20, White);
        GUI.matrix = Matrix4x4.identity;
    }
    bool showOrder;
    void OrderCard(float x, float y)
    {
        Card(x, y, 322, 270, Ink);
        PrintFruit(r.stage, x + 225, y - 3, 80, 3);
        Txt("FLIGHT ORDER", x + 17, y + 7, 217, 27, 16, Mint, L, bold);
        Txt(Run.Places[r.stage], x + 17, y + 30, 219, 39, 26, Frost, L);
        RectFill(x + 16, y + 73, 290, 1, LineColor);
        for (int i = 0; i < 5; i++)
        {
            int done = i == 0      ? r.shipped
                       : i == 1    ? r.featured
                       : i == 2    ? r.mixed
                       : i == 3    ? r.stamps
                       : r.crowned ? 1
                                   : 0;
            int need = i == 0 ? r.Order : i == 1 ? r.Hunt : i == 2 ? r.Mix : i == 3 ? 3 : 1;
            var label = i == 0   ? "Shipped"
                        : i == 1 ? "Local kills"
                        : i == 2 ? "Blends"
                        : i == 3 ? "Aces"
                                 : "Crown";
            float b = y + 81 + i * 36;
            bool complete = done >= need;
            Icon(complete ? Sign.Done
                 : i == 0 ? Sign.Bottle
                 : i == 1 ? Sign.Kill
                 : i == 2 ? Sign.Flask
                 : i == 3 ? Sign.Target
                          : Sign.Crown,
                 x + 16, b + 6, 20, complete ? Mint : Warm);
            Txt(label, x + 46, b, 129, 32, 19, Frost, L, bold);
            Txt(need == 0                ? "N/A"
                : i == 4 && !r.Qualified ? "LOCKED"
                : complete               ? "DONE"
                                         : Num(done) + " / " + Num(need),
                x + 163, b, 141, 32, 19, complete ? Mint : Paper, R);
        }
    }
    void Hud()
    {
        float mid = W / 2, cy = H / 2;
        int ticks = Math.Max(0, r.left - (r.Night ? 0 : Run.LastCall));
        int seconds = (ticks + 19) / 20;
        float right = W - (Mobile ? 101 : 21);
        bool order = orderProof || showOrder || Input.GetKey(KeyCode.Tab);
        Card(20, 18, 263, 64, Ink);
        Icon(Sign.Coin, 33, 34, 32, Yellow);
        Txt(Num(r.score), 74, 17, 113, 63, r.score > 99999999 ? 18 : r.score > 999999 ? 22 : 28, Frost, L);
        RectFill(190, 31, 2, 37, LineColor);
        Icon(Sign.Kill, 203, 36, 25, Mint);
        Txt(Num(r.todayKills), 229, 17, 50, 63, r.todayKills >= 1000 ? 18 : 24, Paper);
        if (Mobile)
            RectFill(34, 78, 232, 3, order ? Yellow : Blue);
        Card(right - 221, 18, 221, 64, Ink);
        var accent = r.Night ? Mint : r.Frenzy ? C("FF8664") : Yellow;
        Icon(r.Night ? Sign.Moon : Sign.Day, right - 207, 33, 27, accent);
        Txt(r.Night ? "NIGHT" : "DAY " + r.day, right - 171, 17, 87, 57, 21, accent, L);
        Txt((seconds / 60) + ":" + (seconds % 60).ToString("00"), right - 102, 15, 85, 59, 32,
            seconds <= 10 ? Warm : Frost, R);
        RectFill(right - 206, 69, 191, 4, LineColor);
        RectFill(right - 206, 69, 191 * ticks / (float)(r.Night ? Run.LastCall : r.ShiftLength - Run.LastCall), 4,
                 accent);
        if (order)
            OrderCard(20, 94);
        else
        {
            if (r.combo > 1)
            {
                Card(20, 94, 168, 66, Ink);
                Icon(Sign.Link, 31, 103, 22, Yellow);
                Txt("x" + r.combo + "  CHAIN", 61, 94, 103, 39, 19, Warm, L);
                bool paid = r.Bonus && r.todaySold > 0;
                Txt(paid      ? "+$" + Num(r.Gift) + "   TIP SECURED"
                    : r.Bonus ? "SHIP FOR TIP"
                              : r.combo + " / " + r.BonusGoal + "   FOR TIP",
                    32, 125, 147, 27, 16, paid ? Mint : Paper, L, bold);
                RectFill(26, 155, 156 * Mathf.Clamp01(r.streak / 58f), 3, Yellow);
            }
            if (sale > 0)
                Stroke("+$" + Num(salePrice) + (lastBlend > 0 ? "  BLEND" : ""), r.combo > 1 ? 192 : 20, 93, 148,
                       40, 22, Yellow, 3);
        }
        if (r.BossHunt || r.AceHunt)
        {
            int id = r.BossHunt ? r.BossSlot : r.AceSlot;
            var m = r.mobs[id];
            Card(mid - 214, 18, 428, 73, Ink);
            RectFill(mid - 209, 23, 69, 63, Dusk, 5);
            PrintFruit(m.kind, mid - 209, 20, 69, m.boss ? 3 : 1);
            Icon(r.guard > 0 ? Sign.Lock : r.BossHunt ? Sign.Crown : Sign.Target, mid - 129, 33, 25, Yellow);
            Txt(r.guard > 0  ? "BREAK SHIELD   /   " + r.guard + " KILLS"
                : r.BossHunt ? Run.Kings[r.stage]
                             : Run.Aces[r.AceKind] + " Ace",
                mid - 94, 24, 220, 42, 22, Paper, L);
            Txt(Mathf.CeilToInt(m.hp * 100f / m.full) + "%", mid + 128, 24, 70, 37, 19, Mint, R, bold);
            if (r.guard > 0)
                Rail(mid - 130, 66, 328, r.guard, 3 + r.stage, Mint, LineColor, 11);
            else
            {
                RectFill(mid - 130, 66, 328, 10, LineColor, 3);
                RectFill(mid - 130, 66, 328 * m.hp / (float)m.full, 10, C("EA6F44"), 3);
                for (int i = 1; i < 4; i++)
                    RectFill(mid - 131 + 82 * i, 66, 3, 10, Ink);
            }
            Marker(positions[id] + Vector3.up * sizes[id] * 1.68f, r.guard > 0 ? "SHIELD" : "HUNT",
                   r.guard > 0 ? Mint : Poppy, 90);
        }
        else if (showGuide && !order && r.stamps < 3 && !r.Night)
        {
            Card(mid - 144, 18, 288, 62, Ink);
            Icon(r.stamped ? Sign.Done : Sign.Target, mid - 131, 34, 30, r.stamped ? Mint : Yellow);
            Txt(r.stamped ? "ACE CLEARED" : Run.Aces[r.AceKind].ToUpperInvariant() + " ACE", mid - 88, 22, 143,
                35, 19, Frost, L);
            Txt(r.stamped ? r.stamps + " / 3" : r.todayKills + " / " + r.AceThreshold, mid + 54, 22, 75, 35, 19,
                Mint, R, bold);
            Rail(mid - 88, 59, 217, r.stamped ? r.stamps : r.todayKills, r.stamped ? 3 : r.AceThreshold,
                 r.stamped ? Mint : Yellow, LineColor, 6);
        }
        // Crosshair and focused monster health.
        bool locked = r.focus >= 0 && r.mobs[r.focus].Live;
        int offset = whiteHit > 0 ? 14 : 8;
        for (int a = 0; a < 4; a++)
        {
            var old = GUI.matrix;
            GUI.matrix = old * Matrix4x4.Translate(V(mid, cy, 0)) *
                         Matrix4x4.Rotate(Q(0, 0, a * 90 + (whiteHit > 0 ? 45 : 0))) *
                         Matrix4x4.Translate(V(-mid, -cy, 0));
            RectFill(mid + offset - 2, cy - 3, 11, 6, Ink, 4);
            RectFill(mid + offset, cy - 1, 7, 2, locked ? Yellow : White, 4);
            GUI.matrix = old;
        }
        RectFill(mid - 4, cy - 4, 8, 8, Ink, 5);
        RectFill(mid - 2, cy - 2, 4, 4, Yellow, 4);
        if (locked)
        {
            var m = r.mobs[r.focus];
            Meter(mid - 42, cy + 32, 84, 12, m.hp / (float)m.full, Poppy);
            if (!m.boss && !m.ace && showGuide)
            {
                string name = m.wild != 0 ? Run.Wild[m.wild].name : Forms[m.kind, m.Form(r.focus, r.day)];
                RectFill(mid - 83, cy + 49, 166, 29, Shade, 5);
                if (m.rare)
                    Icon(Sign.Star, mid - 73, cy + 54, 19, Yellow);
                Txt(name, mid - (m.rare ? 57 : 81), cy + 48, m.rare ? 132 : 162, 30, 17, m.Tell ? Yellow : Frost,
                    M, bold);
            }
        }
        string tip = TaskCue(locked);
        if (noticeTime > 0)
            tip = notice;
        if (tip != "")
        {
            float y = H - (Mobile ? 137 : 109);
            float w = Mathf.Clamp(tip.Length * 9.6f + 54, 212, Mobile ? W - 670 : 580);
            RectFill(mid - w / 2, y, w, 42, Shade, 6);
            Txt(tip, mid - w / 2 + 10, y, w - 20, 42, 19, Frost, M, bold);
        }
        float bx = Mobile ? mid - 239 : 20, by = H - 92;
        Card(bx, by, 229, 73, Ink);
        void Ability(Sign id, string title, float pct, float dy, Color color)
        {
            Icon(id, bx + 12, by + dy + 1, 23, color);
            Txt(title, bx + 44, by + dy - 1, 75, 27, 16, Paper, L, bold);
            RectFill(bx + 107, by + dy + 9, 107, 7, LineColor, 2);
            RectFill(bx + 107, by + dy + 9, 107 * pct, 7, color, 2);
            for (int i = 1; i < 5; i++)
                RectFill(bx + 106 + i * 21.4f, by + dy + 9, 2, 7, Ink);
        }
        Ability(Sign.Skate, "SPRINT", r.stamina / (float)r.MaxStamina, 9, Mint);
        if (r.rush > 0)
            Ability(Sign.Bolt, (r.rush / (float)Run.Hz).ToString("0.0") + "s", r.rush / 72f, 40, Warm);
        else if (r.charge == 100)
        {
            RectFill(bx + 7, by + 39, 215, 28, Yellow, 4);
            Icon(Sign.Bolt, bx + 13, by + 41, 23, Ink);
            Txt(Mobile ? "BURST READY" : "R    /    BURST READY", bx + 41, by + 39, 179, 27, 17, Ink);
        }
        else
            Ability(Sign.Bolt, "BURST", r.charge * .01f, 40, Yellow);
        float sx = Mobile ? mid + 1 : W - 262;
        Card(sx, by, 242, 73, Ink);
        bool crate = r.carried.count > 0, bag = r.bag.Count > 0, ready = r.Ready > 0;
        Icon(crate || !bag && ready ? Sign.Case : bag ? Sign.Bag : Sign.Factory, sx + 10, by + 19, 31, Mint);
        Txt(crate   ? "CRATE"
            : bag   ? "BAG"
            : ready ? "READY"
                    : "PRESS",
            sx + 49, by + 7, 83, 25, 16, Mint, L, bold);
        Txt(crate   ? Num(r.carried.count)
            : bag   ? r.bag.Count + "/" + r.Capacity
            : ready ? Num(r.Ready)
                    : Num(r.Queued + r.Transit),
            sx + 48, by + 27, 83, 38, 25, Paper, L);
        RectFill(sx + 120, by + 13, 2, 47, LineColor);
        Icon(Sign.Bottle, sx + 129, by + 20, 30, Yellow);
        Txt("SOLD", sx + 165, by + 7, 73, 25, 16, Warm, L, bold);
        Txt(Num(r.todaySold), sx + 165, by + 27, 75, 38, r.todaySold >= 10000 ? 20 : 25, Paper, L);
        // Show stock at the press even while carrying a bag or a crate.
        if ((bag || crate) && r.Ready > 0 && !r.AutoShip && (!Mobile || tip == ""))
        {
            Card(sx + 80, by - 37, 162, 33, Dusk);
            Icon(Sign.Case, sx + 88, by - 31, 21, Mint);
            Txt(Num(r.Ready) + "  READY", sx + 116, by - 37, 113, 33, 17, Frost, L, bold);
        }
        if (!Mobile && showGuide)
        {
            RectFill(mid - 125, H - 58, 250, 34, Shade, 5);
            RectFill(mid - 118, H - 53, 43, 24, Paper, 3);
            Txt("TAB", mid - 118, H - 54, 43, 25, 16, Ink);
            Txt("Order", mid - 65, H - 59, 69, 35, 17, Paper, L, bold);
            RectFill(mid + 11, H - 53, 26, 24, Paper, 3);
            Txt("P", mid + 11, H - 54, 26, 25, 16, Ink);
            Txt("Pause", mid + 47, H - 59, 65, 35, 17, Paper, L, bold);
        }
        if (Mobile)
            TouchHud();
    }
    void TouchHud()
    {
        var stick = leftId < 0 ? new Vector2(143, H - 139) : origin;
        RectFill(stick.x - 79, stick.y - 79, 158, 158, new Color(1, 1, 1, .33f), 79);
        RectFill(stick.x - 75, stick.y - 75, 150, 150, Shade, 75);
        Icon(Sign.Skate, stick.x - 15, stick.y - 69, 30, r.running ? Yellow : Paper);
        Icon(Sign.Prev, stick.x - 66, stick.y - 12, 24, Steel);
        Icon(Sign.Next, stick.x + 42, stick.y - 12, 24, Steel);
        var knob = stick + touchMove * 58;
        RectFill(knob.x - 34, knob.y - 34, 68, 68, Paper, 34);
        RectFill(knob.x - 25, knob.y - 25, 50, 50, r.running ? Yellow : Steel, 25);
        void Pad(float a, float b, int d, string label, Sign sign, Color c, bool down = false)
        {
            float size = d * .4f;
            RectFill(a - 4, b - 4, d + 8, d + 8, Shade, d);
            RectFill(a, b, d, d, down ? White : c, d);
            Icon(sign, a + (d - size) * .5f, b + d * .133f, size, Ink);
            Txt(label, a, b + d * .534f, d, d * .314f, d > 108 ? 24 : 18, Ink);
        }
        Pad(W - 155, H - 153, 124, r.HasPopper ? "POP" : "HIT", r.HasPopper ? Sign.Popper : Sign.Glove,
            C("F18459"), touchAttack);
        Pad(W - 291, H - 145, 112, "GRAB", Sign.Bag, Mint, touchSuck);
        Pad(W - 125, H - 266, 90, r.charge == 100 ? "BURST" : r.charge + "%", Sign.Bolt,
            r.charge == 100 ? Yellow : Steel);
        Pad(W - 218, H - 253, 76, "JUMP", Sign.Jump, Paper);
        Pad(W - 316, H - 253, 76, "TOSS", Sign.Toss, r.bag.Count > 0 || r.carried.count > 0 ? Mint : Steel);
        Card(W - 83, 21, 59, 59, Ink, 12);
        Icon(Sign.Pause, W - 69, 35, 31, Paper);
    }
    string TaskCue(bool locked)
    {
        bool learn = showGuide && r.totalSold < 5;
        string grab = Mobile ? "GRAB" : "E or right click";
        if (r.Complete)
            return "Order complete    /    Fly after this shift";
        if (r.carried.count > 0)
        {
            Marker(V(0, 3.75f, -21.5f), "SHIP", Mint, 91);
            return showGuide ? "Walk to dispatch   /   " + (Mobile ? "TOSS" : "Q") + " to throw" : "";
        }
        if (r.bag.Count >= r.Capacity || r.bag.Count > 0 && (learn || r.Night))
        {
            Marker(Intake(r.Closest) + Vector3.up * 1.41f, "LOAD", Yellow, 96);
            return showGuide ? "Walk to the rollers   /   " + (Mobile ? "TOSS" : "Q") + " to throw" : "";
        }
        if (r.loose.Count > 0 && showGuide)
        {
            var lob = r.loose[0];
            if (lob.Landed)
            {
                Marker(V(lob.dx * .01f, 1.51f, lob.dz * .01f), "GRAB", Yellow, 95);
                return grab + "   /   Recover the drop";
            }
        }
        if (!r.AutoShip && (r.Ready > 0 || learn && r.Transit + r.Queued > 0))
        {
            int lane = r.CrateLane;
            if (r.z > -788 && Mathf.Abs(r.x - Run.LaneX[lane]) < 354)
            {
                float side = r.x < Run.LaneX[lane] ? -1 : 1;
                Marker(V(.01f * Run.LaneX[lane] + side * 4.65f, 1.53f, -4.91f), "AROUND", Mint, 111);
                return showGuide ? "Go around the press to the belt" : "";
            }
            Marker(V(.01f * Run.LaneX[lane], 2.218f, .01f * r.CaseZ), "CRATE", Mint, 97);
            return showGuide ? (r.Ready > 0 ? grab + "   /   Take the crate" : "Follow the belt to the crate")
                             : "";
        }
        if (!showGuide)
            return "";
        int best = -1, d = int.MaxValue;
        for (int i = 0; i < Run.Max; i++)
        {
            var m = r.mobs[i];
            if (m.wait != 0)
                continue;
            int n = Run.Len(m.x - r.x, m.z - r.z) + (m.Live ? 1600 : 0);
            if (n < d)
            {
                best = i;
                d = n;
            }
        }
        if (best >= 0 && (learn || d < 380) && r.mobs[best].Core)
        {
            Marker(positions[best] + V(0, 1.12f, 0), "GRAB", Yellow, 94);
            return grab + "   /   Pick up your kill";
        }
        if (r.bag.Count > 0 && best < 0)
        {
            Marker(Intake(r.Closest) + Vector3.up * 1.41f, "LOAD", Yellow, 96);
            return "Clear the bag before the next delivery";
        }
        if (best < 0)
            return r.Night || r.Pending == 0
                       ? "Last call    /    Ship your crates"
                       : "Next delivery    /    " +
                             (r.GateTime < 110 ? "Docking" : (1 + (r.FreightPeriod - r.GateTime) / 20) + "s");
        if (r.OnGallery && !r.relayTaken)
        {
            Marker(V(r.RelayX * .01f, 8.92f, Run.RelayZ * .01f), "CHARGE", Yellow, 113);
            return "Collect the star for a free burst";
        }
        if (r.OnGallery && r.charge == 100)
            return Mobile ? "Tap BURST to hit the floor below" : "R   /   Blast the floor below";
        if (learn)
        {
            if (!locked && d > 1940 && r.Elapsed > 43 && !r.BossHunt && !r.AceHunt)
                Marker(positions[best] + V(0, 2.48f, 0), "HUNT", Poppy, 93);
            return locked   ? (Mobile        ? (r.HasPopper ? "Hold POP to fire" : "Hold HIT to punch")
                               : r.HasPopper ? "Hold left click or F to fire"
                                             : "Hold left click or F to punch")
                   : Mobile ? "Left stick to move   /   Drag right to look"
                            : "WASD to move   /   Shift to sprint   /   Get close";
        }
        if (r.charge == 100)
            return Mobile ? "Tap BURST" : "R   /   Unleash a burst";
        if (r.Frenzy)
            return "Rush hour    /    Rare delivery";
        return "";
    }
    void Marker(Vector3 p, string text, Color color, float w)
    {
        var screen = eye.WorldToScreenPoint(p);
        float x = (screen.x - safe.x) / scale, y = (Screen.height - screen.y - safe.y) / scale;
        var delta = p - transform.position;
        int metres = Mathf.RoundToInt(new Vector2(delta.x, delta.z).magnitude);
        if (metres >= 4)
        {
            text += "   " + metres + "m";
            w += 35;
        }
        bool off = screen.z <= 0 || x < w * .5f + 8 || x > W - w * .5f - 8;
        if (off)
        {
            bool left = Vector3.Dot(p - transform.position, transform.right) < 0;
            x = left ? 101 : W - 101;
            y = H * .44f + (text == "HUNT" ? -55 : 0);
            w += 22;
        }
        y = Mathf.Clamp(y, 164, H - (Mobile && x > W - 391 ? 292 : 203));
        if ((orderProof || showOrder || Input.GetKey(KeyCode.Tab)) && x < 370 && y < 390)
            y = 393;
        RectFill(x - w / 2, y - 17, w, 34, Ink, 5);
        RectFill(x - w / 2 + 5, y + 14, w - 10, 3, color);
        if (off)
            Icon(x < W * .5f ? Sign.Prev : Sign.Next, x < W * .5f ? x - w / 2 + 3 : x + w / 2 - 23, y - 11, 20,
                 Yellow);
        Txt(text, x - w / 2 + (off ? (x < W * .5f ? 7 : -7) : 0), y - 19, w, 34, 18, Paper);
    }
}
}

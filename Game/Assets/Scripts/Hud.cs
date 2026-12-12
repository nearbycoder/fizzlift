using System;
using UnityEngine;

namespace Fizzlift
{
public partial class Flight
{
    static readonly Color Ink = C("212141"), Mid = C("39375C"), Dim = C("656580"), Paper = C("FFF5D9"),
                          Yellow = C("FFD33E"), Poppy = C("FF574B"), Mint = C("47EAC6"), Blue = C("14667D");
    static readonly Color White = Color.white, Shade = new Color(.075f, .056f, .18f, .73f),
                          Soft = new Color(.075f, .056f, .18f, .3f);
    const TextAnchor L = TextAnchor.MiddleLeft, R = TextAnchor.MiddleRight, M = TextAnchor.MiddleCenter;
    Font displayFont, bold, book;
    GUIStyle type;
    float W, H, scale;
    Rect safe;
    void LoadType()
    {
        displayFont = Resources.Load<Font>("Type/Lilita");
        bold = Resources.Load<Font>("Type/Heavy");
        book = Resources.Load<Font>("Type/Book");
    }
    void Layout()
    {
        safe = Screen.safeArea;
        safe.y = Screen.height - safe.yMax;
        scale = Mathf.Min(safe.width / 1210f, safe.height / 720f);
        W = safe.width / scale;
        H = safe.height / scale;
    }
    void RectFill(float x, float y, float w, float h, Color c, float radius = 0)
    {
        if (w <= 0 || h <= 0)
            return;
        GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, c, 0,
                        Mathf.Min(radius, Mathf.Min(w, h) / 2));
    }
    void Card(float x, float y, float w, float h, Color c, float round = 19, float depth = 6)
    {
        RectFill(x, y + depth + 3, w, h, Soft, round);
        RectFill(x, y, w, h + depth, Ink, round);
        RectFill(x + 4, y + 4, w - 8, h - 8, c, round - 4);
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
        y += down ? 4 : hover ? -2 : 0;
        Card(x, y, w, h, hover ? Color.Lerp(color, White, .22f) : color, Mathf.Min(h * .36f, 19), down ? 1 : 5);
        Txt(label, x + 1, y - 1, w - 2, h, size, color == Mid || color == Blue || color == Poppy ? White : Ink);
        return enabled && GUI.Button(box, GUIContent.none, GUIStyle.none);
    }
    void Meter(float x, float y, float w, float h, float fill, Color c)
    {
        RectFill(x, y, w, h, Ink, h);
        RectFill(x + 3, y + 3, w - 6, h - 6, Mid, h);
        RectFill(x + 3, y + 3, (w - 6) * Mathf.Clamp01(fill), h - 6, c, h);
    }
    static string Num(int n) => n.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
    void Coin(float x, float y, float size)
    {
        RectFill(x, y, size, size, C("E58622"), size);
        RectFill(x, y, size, size * .88f, Yellow, size);
        Txt("$", x, y - 1, size, size * .91f, (int)(size * .78f), C("B25D24"));
    }
    void Wordmark(float x, float y, float factor)
    {
        Matrix4x4 old = GUI.matrix;
        GUIUtility.RotateAroundPivot(-6, new Vector2(x + 208 * factor, y + 85 * factor));
        GUIUtility.ScaleAroundPivot(new Vector2(factor, factor), new Vector2(x, y));
        Stroke("FIZZ", x, y - 5, 420, 154, 157, White, 11);
        Stroke("LIFT", x + 6, y + 101, 420, 154, 161, Yellow, 11);
        for (int i = 0; i < 3; i++)
        {
            float d = 38 - i * 7;
            RectFill(x + 356 + i * 12, y + 65 - i * 36, d, d, Ink, 50);
            RectFill(x + 362 + i * 12, y + 71 - i * 36, d - 12, d - 12, Mint, 50);
        }
        GUI.matrix = old;
    }
    void Title()
    {
        float x = W * .216f - 208, y = H * .5f - 300;
        Wordmark(x, y, 1);

        float a = x + 46, b = y + 303;
        if (Button(r.won ? "FLIGHT REPORT" : r.day > 0 ? "CONTINUE" : "START HUNT", a, b, 336, 76, Yellow, 38))
            Continue();
        if (Button("HOW TO PLAY", a, b + 92, 336, 58, Paper, 25))
        {
            previous = page;
            SetPage(Page.Help);
        }
        if (Button("SETTINGS", a, b + 165, 336, 58, Mint))
        {
            previous = page;
            SetPage(Page.Settings);
        }
        if (Application.platform != RuntimePlatform.WebGLPlayer && !Mobile &&
            Button("QUIT", W - 131, H - 76, 105, 46, Mid, 19))
            Application.Quit();
        Stroke("FIZZLIFT   /   " + Application.version, 22, H - 48, 181, 32, 16, White, 2);
    }
    void OnGUI()
    {
        if (Event.current.type == EventType.Layout || hideHud)
            return;
        GUI.matrix = Matrix4x4.TRS(new Vector3(safe.x, safe.y, 0), Quaternion.identity, U(scale));
        if (page == Page.Title)
            Title();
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
    void Hud()
    {
        float mid = W / 2, cy = H / 2;
        Card(24, 22, 233, 64, Paper, 22, 3);
        Coin(38, 35, 40);
        Txt(Num(r.score), 88, 22, 151, 63, r.score < 100000 ? 32 : 25, Ink, L);
        Card(mid - 111, 18, 222, 70, Ink, 24, 2);
        Txt("SHIFT " + r.day, mid - 96, 22, 95, 60, 21, Paper);
        Txt(r.left > 1180 ? "1:00" : "0:" + ((r.left + 19) / 20).ToString("00"), mid + 1, 19, 95, 66, 36,
            r.Frenzy ? Yellow : Mint);
        Meter(mid - 95, 74, 190, 10, r.left / (float)Run.Duration, r.Frenzy ? Poppy : Mint);
        float right = W - (Mobile ? 101 : 26);
        Card(right - 276, 22, 276, r.stage > 0 ? 157 : 130, Paper, 18, 3);
        Txt(Run.Places[r.stage].ToUpper(), right - 258, 28, 237, 36, 23, Ink, L);
        void Goal(string name, int value, int max, float y, Color fill)
        {
            Note(name, right - 257, y, 135, 25, 16, Ink);
            Txt(value >= max ? "DONE" : value + " / " + max, right - 135, y, 112, 25, 19,
                value >= max ? Blue : Ink, R);
            Meter(right - 257, y + 25, 235, 9, value / (float)max, fill);
        }
        Goal("Bottles", r.shipped, r.Order, 61, Mint);
        Goal(Run.Fruit[r.stage] + " kills", r.featured, r.Hunt, 100, Poppy);
        if (r.stage > 0)
        {
            Note("Blends", right - 257, 139, 110, 28, 16, Ink);
            Txt(r.mixed >= r.Mix ? "DONE" : r.mixed + " / " + r.Mix, right - 144, 139, 123, 28, 19, Ink, R);
        }
        Stroke(r.crowned    ? "CROWN WON"
               : r.BossHunt ? "BOSS ON DECK"
                            : r.stamps + " / 3   ACES",
               right - 269, r.stage > 0 ? 191 : 164, 264, 30, 21, Yellow);
        if (r.combo > 1)
            Stroke("x" + r.combo + "  CHAIN", 22, 100, 217, 47, 32, Yellow);
        if (r.BossHunt || r.AceHunt)
        {
            int id = r.BossHunt ? r.BossSlot : r.AceSlot;
            var m = r.mobs[id];
            Stroke(r.guard > 0  ? "BREAK SHIELD   /   " + r.guard + " KILLS"
                   : r.BossHunt ? Run.Kings[r.stage]
                                : Run.Aces[r.AceKind] + " Ace",
                   mid - 158, 98, 316, 34, 25, Paper);
            Meter(mid - 139, 135, 278, 17, (float)m.hp / m.full, Poppy);
            Marker(positions[id] + Vector3.up * sizes[id] * 1.68f, "HUNT", Poppy, 90);
        }
        if (r.bag.Count > 0 || r.todayKills == 0)
            Marker(inlet + Vector3.up * 2.15f, r.bag.Count >= r.Capacity ? "UNLOAD" : "PRESS", Yellow, 100);
        // Crosshair and focused monster health.
        bool locked = r.focus >= 0 && r.mobs[r.focus].Live;
        int offset = whiteHit > 0 ? 19 : 13;
        for (int a = 0; a < 4; a++)
        {
            var old = GUI.matrix;
            GUI.matrix = old * Matrix4x4.Translate(V(mid, cy, 0)) *
                         Matrix4x4.Rotate(Q(0, 0, a * 90 + (whiteHit > 0 ? 45 : 0))) *
                         Matrix4x4.Translate(V(-mid, -cy, 0));
            RectFill(mid + offset - 2, cy - 4, 15, 8, Ink, 4);
            RectFill(mid + offset, cy - 2, 11, 4, locked ? Yellow : White, 4);
            GUI.matrix = old;
        }
        RectFill(mid - 4, cy - 4, 8, 8, Ink, 5);
        RectFill(mid - 2, cy - 2, 4, 4, Yellow, 4);
        if (locked)
        {
            var m = r.mobs[r.focus];
            Meter(mid - 42, cy + 32, 84, 12, m.hp / (float)m.full, Poppy);
        }
        string tip = "";
        bool full = r.bag.Count >= r.Capacity;
        if (r.guard > 0)
            tip = "Kill " + r.guard + " other monsters to break the shield";
        else if (r.Complete)
            tip = "Order complete!  Fly on after this shift";
        else if (r.line.Count + r.bag.Count > 160)
            tip = "Press backed up!  Upgrade rollers between shifts";
        else if (full || r.day == 1 && r.bag.Count > 0 && r.todaySold == 0)
            tip = r.Delivery ? (Mobile ? "Hold SIP to send cores" : "Hold E or right click to send cores")
                             : "Face the yellow press and move closer";
        else if (showGuide && r.day == 1 && r.todayKills < 1)
            tip = Mobile ? "Drag to look   /   Hold POP to kill" : "WASD to move    /    Hold left click to kill";
        else if (showGuide && r.day == 1 && r.todaySold == 0 && r.line.Count == 0)
            tip = Mobile ? "Hold SIP near a core" : "Hold right click or E to vacuum cores";
        else if (showGuide && r.todayKills < 8 && r.stamps < 3 && !r.stamped)
            tip = "Kill " + (8 - r.todayKills) + " more to draw out the " + Run.Aces[r.AceKind] + " Ace";
        else if (r.charge == 100)
            tip = Mobile ? "Tap BURST for a shockwave" : "SPACE   /   Shockwave ready";
        else if (r.rush > 0)
            tip = "OVERDRIVE";
        else if (r.Frenzy)
            tip = "Golden swarm   /   Rare cores pay 4x";
        if (tip != "")
        {
            float width = Mathf.Max(290, tip.Length * 10.9f + 50);
            RectFill(mid - width / 2, H - 169, width, 48, Shade, 23);
            Txt(tip, mid - width / 2, H - 170, width, 48, 21, White);
        }
        if (noticeTime > 0)
            Stroke(notice, mid - 307, 165, 614, 52, 34, Yellow, 4);
        float bx = Mobile ? mid - 256 : 24;
        Card(bx, H - 104, 245, 76, Ink, 21, 3);
        Txt("CORES", bx + 19, H - 100, 100, 39, 23, Mint, L);
        Txt(r.bag.Count + " / " + r.Capacity, bx + 110, H - 101, 114, 40, 26, full ? Yellow : White, R);
        Meter(bx + 15, H - 65, 215, 21, r.bag.Count / (float)r.Capacity, full ? Yellow : Mint);
        Card(bx + 257, H - 104, 235, 76, Paper, 21, 3);
        Txt("PRESS   " + r.line.Count, bx + 275, H - 101, 202, 37, 22, Ink, L);
        Txt(sale > 0 && lastBlend == 1 ? "BLEND!" : r.todaySold + " SOLD", bx + 275, H - 64, 202, 26, 18, Blue,
            L);
        if (sale > 0)
            RectFill(bx + 446, H - 83, 27, 27, FruitColors[saleKind], 17);
        if (!Mobile)
        {
            Card(W - 256, H - 104, 230, 76, r.charge == 100 ? Yellow : Paper, 21, 3);
            Txt("BURST    " + r.charge + "%", W - 240, H - 99, 198, 37, 22, Ink);
            Meter(W - 240, H - 62, 198, 19, r.charge * .01f, Poppy);
            if (showGuide)
                Stroke("LMB  Pop    RMB  Sip    Space  Burst    P  Pause", 540, H - 81, W - 816, 29, 17, White,
                       2);
        }
        else
        {
            var stick = leftId < 0 ? new Vector2(143, H - 139) : origin;
            RectFill(stick.x - 78, stick.y - 78, 156, 156, Shade, 80);
            var knob = stick + touchMove * 58;
            RectFill(knob.x - 36, knob.y - 36, 72, 72, Paper, 38);
            void Pad(float a, float b, int d, string text, Color c)
            {
                Card(a, b, d, d, c, d / 2, 3);
                Txt(text, a, b, d, d, d > 108 ? 28 : 20, Ink);
            }
            Pad(W - 155, H - 153, 124, "POP", Poppy);
            Pad(W - 291, H - 145, 112, "SIP", Mint);
            Pad(W - 125, H - 266, 90, r.charge == 100 ? "BURST" : r.charge + "%", Yellow);
            Pad(W - 83, 24, 59, "II", Paper);
        }
    }
    void Marker(Vector3 p, string text, Color color, float w)
    {
        var screen = eye.WorldToScreenPoint(p);
        float x = (screen.x - safe.x) / scale, y = (Screen.height - screen.y - safe.y) / scale;
        bool off = screen.z <= 0 || x < 65 || x > W - 65;
        if (off)
        {
            bool left = Vector3.Dot(p - transform.position, transform.right) < 0;
            x = left ? 79 : W - 79;
            y = H * .44f + (text == "HUNT" ? -55 : 0);
            text = left ? "< " + text : text + " >";
        }
        y = Mathf.Clamp(y, 167, H - 229);
        Card(x - w / 2, y - 16, w, 32, color, 13, 2);
        Txt(text, x - w / 2, y - 17, w, 32, 17, Ink);
    }
}
}

using System;
using UnityEngine;

namespace Fizzlift
{
public partial class Flight
{
    static readonly Color Ink = C("101D21"), Mid = C("26353A"), Dim = C("526363"), Paper = C("E8E5D7"),
                          Yellow = C("FFB331"), Poppy = C("C14B31"), Mint = C("68C2AE"), Blue = C("205D61");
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
        titleFade = new Texture2D(256, 1, TextureFormat.RGBA32, false);
        titleFade.wrapMode = TextureWrapMode.Clamp;
        for (int i = 0; i < 256; i++)
            titleFade.SetPixel(i, 0,
                               new Color(.027f, .059f, .067f, .953f * (1 - Mathf.SmoothStep(0, 1, i / 164f))));
        titleFade.Apply();
        displayFont = Resources.Load<Font>("Type/Display");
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
                        Mathf.Min(Mathf.Min(radius, 4), Mathf.Min(w, h) * .5f));
    }
    void Card(float x, float y, float w, float h, Color c, float round = 19, float depth = 6)
    {
        RectFill(x, y + 2, w, h, Soft, 4);
        RectFill(x, y, w, h, c, 4);
        if (page == Page.Play && w > 151)
            RectFill(x, y, 3, h, c == Ink ? Yellow : Ink);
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
        y += down ? 2 : hover ? -1 : 0;
        Card(x, y, w, h, hover ? Color.Lerp(color, White, .22f) : color, Mathf.Min(h * .36f, 19), down ? 1 : 5);
        if (color == White || color == Paper || color == Mint)
            RectFill(x, y + h - 2, w, 2, Soft);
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
    void Wordmark(float x, float y, float factor)
    {
        var old = GUI.matrix;
        GUIUtility.ScaleAroundPivot(new Vector2(factor, factor), new Vector2(x, y));
        RectFill(x + 4, y + 38, 32, 4, Yellow);
        RectFill(x + 4, y + 48, 32, 4, Yellow);
        Txt("AIRBORNE BOTTLING WORKS", x + 48, y + 29, 391, 32, 18, Paper, L, bold);
        Txt("FIZZLIFT", x - 3, y + 39, 539, 173, 139, Paper, L);
        RectFill(x + 7, y + 211, 317, 2, new Color(1, 1, 1, .36f));
        for (int i = 0; i < 6; i++)
            RectFill(x + 340 + i * 11, y + 206, 6, 11, Yellow);
        Txt("OPERATIONS     /     " + Application.version, x + 7, y + 222, 336, 27, 15, Mint, L, book);
        GUI.matrix = old;
    }
    void Title()
    {
        GUI.DrawTexture(new Rect(-safe.x / scale, -safe.y / scale, Screen.width / scale, Screen.height / scale),
                        titleFade);
        float x = W * .216f - 168, y = H * .5f - 298;
        Wordmark(x, y, 1);

        float a = x + 5, b = y + 299;
        if (Button(r.won ? "FLIGHT REPORT" : r.day > 0 ? "CONTINUE" : "START HUNT", a, b, 336, 76, Yellow, 38))
            Continue();
        if (Button("HOW TO PLAY", a, b + 92, 336, 58, Paper, 25))
        {
            previous = page;
            SetPage(Page.Help);
        }
        if (Button("FIELD GUIDE", a, b + 165, 181, 58, Mint, 22))
        {
            species = r.stage;
            form = 0;
            SetPage(Page.Guide);
        }
        if (Button("SETTINGS", a + 191, b + 165, 145, 58, Mid, 22))
        {
            previous = page;
            SetPage(Page.Settings);
        }
        if (Application.platform != RuntimePlatform.WebGLPlayer && !Mobile &&
            Button("QUIT", W - 131, H - 76, 105, 46, Mid, 19))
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
    void Hud()
    {
        float mid = W / 2, cy = H / 2;
        int seconds = (Math.Max(0, r.left - (r.Night ? 0 : Run.LastCall)) + 19) / 20;
        float right = W - (Mobile ? 101 : 21);
        Card(18, 18, 186, 53, Ink, 18, 2);
        Txt("$", 33, 17, 28, 51, 26, Yellow);
        Txt(Num(r.score), 63, 17, 126, 53, r.score > 999999 ? 21 : 27, Paper, L);
        Card(right - 182, 18, 182, 53, Ink, 18, 2);
        Txt(r.Night ? "NIGHT" : "DAY " + r.day, right - 173, 18, 80, 50, 18, r.Night ? Mint : Yellow);
        Txt((seconds / 60) + ":" + (seconds % 60).ToString("00"), right - 102, 16, 98, 53, 31,
            r.Frenzy || r.Night ? Yellow : Paper);
        if (r.combo > 1)
            Stroke("x" + r.combo + "  CHAIN", 20, 81, 167, 34, 23, Yellow, 3);
        if (sale > 0)
            Stroke("+$" + Num(salePrice) + (lastBlend > 0 ? "  BLEND" : ""), 202, 23, 167, 40, 25, Yellow, 3);
        if (Input.GetKey(KeyCode.Tab))
        {
            Card(20, 124, 257, 235, Paper, 19, 4);
            Txt(Run.Places[r.stage], 32, 134, 230, 37, 25, Ink);
            string[] goals = { "Shipped", Run.Fruit[r.stage] + " kills", "Blends", "Aces", "Crown" };
            int[] need = { r.Order, r.Hunt, r.Mix, 3, 1 },
                  done = { r.shipped, r.featured, r.mixed, r.stamps, r.crowned ? 1 : 0 };
            for (int i = 0; i < 5; i++)
            {
                Txt(goals[i], 38, 172 + i * 34, 112, 32, 17, Ink, L, bold);
                Txt(done[i] + "/" + need[i], 136, 172 + i * 34, 119, 32, 18, done[i] >= need[i] ? Blue : Ink, R);
            }
        }
        if (r.BossHunt || r.AceHunt)
        {
            int id = r.BossHunt ? r.BossSlot : r.AceSlot;
            var m = r.mobs[id];
            Stroke(r.guard > 0  ? "BREAK SHIELD   /   " + r.guard + " KILLS"
                   : r.BossHunt ? Run.Kings[r.stage]
                                : Run.Aces[r.AceKind] + " Ace",
                   mid - 158, 20, 316, 34, 25, Paper);
            Meter(mid - 139, 56, 278, 17, (float)m.hp / m.full, Poppy);
            Marker(positions[id] + Vector3.up * sizes[id] * 1.68f, "HUNT", Poppy, 90);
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
        }
        string tip = TaskCue(locked);
        if (noticeTime > 0)
            tip = notice;
        if (tip != "")
        {
            float y = H - (Mobile ? 142 : 104);
            float w = Mathf.Clamp(tip.Length * 10.1f + 32, 204, 598);
            RectFill(mid - w / 2, y, w, 40, Shade, 17);
            Txt(tip, mid - w / 2, y, w, 40, 17, Paper, M, book);
        }
        float bx = Mobile ? mid - 226 : 22;
        float by = H - 74;
        Card(bx, by, 206, 54, Ink, 16, 2);
        Txt("SPRINT", bx + 14, by + 2, 88, 26, 15, Paper, L);
        Txt(r.charge == 100 ? (Mobile ? "BURST!" : "R   BURST!") : "BURST  " + r.charge + "%", bx + 85, by + 2,
            106, 26, 15, Yellow, R);
        Meter(bx + 10, by + 23, 186, 19, (float)r.stamina / r.MaxStamina, Mint);
        float sx = Mobile ? mid + 2 : W - 254;
        Card(sx, by, 232, 54, Ink, 16, 2);
        string item = r.carried.count > 0 ? "CRATE  " + r.carried.count
                      : r.bag.Count > 0   ? "BAG  " + r.bag.Count + "/" + r.Capacity
                      : r.Ready > 0       ? "READY  " + r.Ready
                                          : "PRESS  " + (r.Queued + r.Transit);
        Txt(item, sx + 14, by, 105, 52, 18, Mint, L);
        Txt("SOLD  " + Num(r.todaySold), sx + 99, by, 119, 52, 18, Paper, R);
        if (!Mobile && showGuide)
        {
            RectFill(mid - 118, H - 56, 236, 26, Shade);
            Txt("TAB    Order       /       P    Pause", mid - 144, H - 57, 288, 28, 15, Paper, M, bold);
        }
        if (Mobile)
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
            Pad(W - 155, H - 153, 124, r.HasPopper ? "POP" : "HIT", Poppy);
            Pad(W - 291, H - 145, 112, "GRAB", Mint);
            Pad(W - 125, H - 266, 90, r.charge == 100 ? "BURST" : r.charge + "%", Yellow);
            Pad(W - 218, H - 253, 76, "JUMP", Paper);
            Pad(W - 316, H - 253, 76, "TOSS", Mint);
            Pad(W - 83, 24, 59, "II", Paper);
        }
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
            if (!locked && d > 1940 && r.Elapsed > 43)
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
        bool off = screen.z <= 0 || x < 65 || x > W - 65;
        if (off)
        {
            bool left = Vector3.Dot(p - transform.position, transform.right) < 0;
            x = left ? 79 : W - 79;
            y = H * .44f + (text == "HUNT" ? -55 : 0);
            text = left ? "< " + text : text + " >";
        }
        y = Mathf.Clamp(y, 167, H - 229);
        RectFill(x - w / 2, y - 16, w, 32, Ink, 3);
        RectFill(x - w / 2, y - 16, 3, 32, color);
        Txt(text, x - w / 2, y - 17, w, 32, 17, Paper);
    }
}
}

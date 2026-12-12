using UnityEngine;
using System;
using System.IO;
using System.Collections;

namespace Fizzlift
{
public partial class Flight
{
    bool survey, hideHud;
    string showcase = "";
    void ShowcaseArt()
    {
#if FIZZ_PROOF && UNITY_STANDALONE
        if (showcase == "Hero")
        {
            transform.position = V(-6.118f, 2.24f, 6.48f);
            transform.rotation = Q(-2, 1);
            eye.fieldOfView = 60;
            Scenery();
            Array.Clear(sizes, 0, sizes.Length);
            Monsters(0);
        }
        else
        {
            int k = showcase[0] - '0';
            eye.backgroundColor = C("1B2A2D");
            transform.position = V(0, .15f, -3);
            transform.rotation = Q();
            eye.fieldOfView = new float[] { 62, 54, 74, 56, 58, 61 }[k];
            int strain = showcase.Length == 1 ? 0 : showcase[1] - 48;
            if (strain == 3)
                eye.fieldOfView += k == 2 ? 3 : k == 1 ? 8 : 6;
            if (strain >= 4)
            {
                int n = Run.FirstWild[k] + strain - 4;
                var native = meshes[wildNames[n]];
                // Fit the actual projected silhouette with an equal margin on both sides.
                var angle = Q(n == 11                       ? 14
                              : n == 1 || n == 9 || n == 19 ? 33
                                                            : 23,
                              n == 7 || n == 9                                    ? -24
                              : n == 8 || n == 17 || n == 4 || n == 13 || n == 11 ? -6
                                                                                  : -15);
                var min = Vector3.one * 1000;
                var max = -min;
                var points = native.vertices;
                foreach (var v in points)
                {
                    var p = angle * v;
                    min = Vector3.Min(min, p);
                    max = Vector3.Max(max, p);
                }
                eye.fieldOfView = 27;
                transform.position = V(0, .15f, -6);
                float scale = 2.27f / Mathf.Max(max.x - min.x, max.y - min.y);
                Vector3 pivot = (min + max) * .5f;
                // Clamp the closest point to 86% of the image, accounting for depth.
                float bound = Mathf.Tan(eye.fieldOfView * Mathf.Deg2Rad * .5f) * .86f;
                foreach (var v in points)
                {
                    Vector3 p = angle * v - pivot;
                    float half = Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.y)) - p.z * bound;
                    if (half > 0)
                        scale = Mathf.Min(scale, 6 * bound / half);
                }
                Beast(k, strain, V(0, .15f, 0) - pivot * scale, angle, U(scale), Vector4.zero, Color.white);
                return;
            }
            Beast(k, strain,
                  V(.053f,
                    k == 5   ? -.317f
                    : k == 4 ? -.357f
                             : -.106f,
                    0),
                  Q(15, 3, 0), U(1), Vector4.zero, Color.white);
        }
#endif
    }
    bool quickProof, touchProof, orderProof;
    void StartSurvey()
    {
#if FIZZ_PROOF && UNITY_STANDALONE
        var args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, "-proof");
        if (i < 0)
            return;
        survey = true;
        Application.runInBackground = true;
        Application.logMessageReceived += (msg, trace, type) =>
        {
            if (type == LogType.Exception || type == LogType.Error || type == LogType.Assert)
                Application.Quit(1);
        };
        quickProof = Array.IndexOf(args, "-look") >= 0;
        touchProof = Array.IndexOf(args, "-touchProof") >= 0;
        gore = 2;
        motion = true;
        fov = 65;
        SetEco(false);
        StartCoroutine(Array.IndexOf(args, "-pulp") >= 0 ? PulpTest(args[i + 1]) : Checks(args[i + 1]));
#endif
    }
    void Survey() {}
#if FIZZ_PROOF && UNITY_STANDALONE
    readonly System.Collections.Generic.HashSet<string> measured =
        new System.Collections.Generic.HashSet<string>();
    void CheckText(string s, float w, float h, bool wrapped)
    {
        if (!survey || !quickProof || !measured.Add(page + "|" + s + "|" + w + "|" + h + "|" + type.fontSize))
            return;
        var label = new GUIContent(s);
        float extent = wrapped ? type.CalcHeight(label, w) : type.CalcSize(label).x;
        if (extent > (wrapped ? h : w) + 2)
            Debug.LogWarning($"Text fit {page}: {s} needs {extent:F1}, has {(wrapped?h:w):F1}");
    }
#endif
#if FIZZ_PROOF && UNITY_STANDALONE
    IEnumerator Checks(string dir)
    {
        yield return new WaitForSeconds(quickProof ? .32f : 1);
        foreach (string name in new[] {
                     "0",        "1",        "2",        "3",      "4",       "5",     "01",    "02",
                     "11",       "12",       "21",       "22",     "31",      "32",    "41",    "42",
                     "51",       "52",       "03",       "13",     "23",      "33",    "43",    "53",
                     "04",       "05",       "06",       "14",     "15",      "16",    "24",    "25",
                     "26",       "34",       "35",       "36",     "44",      "45",    "46",    "47",
                     "54",       "55",       "56",       "57",     "Hero",    "Title", "Guide", "BossGuide",
                     "Gauntlet", "Popper",   "Dash",     "Shell",  "Spark",   "Stamp", "Deck",  "Play",
                     "Floor",    "Lift",     "Balcony",  "Hunt",   "Freight", "Night", "Swarm", "Packed",
                     "Shop",     "Shop2",    "Board",    "Atlas",  "Help",    "Peak",  "Burst", "Order",
                     "Pause",    "Settings", "Continue", "Finale", "Confirm"
                 })
        {
            orderProof = name == "Order";
            showcase = char.IsDigit(name[0]) || name == "Hero" ? name : "";
            hideHud = name == "Deck" || name == "Balcony" || showcase != "";
            factoryShop = name == "Shop2";
            noticeTime = shake = blast = sale = swingTime = recoil = 0;
            effects.Clear();
            ClearPulp();
            string save = name;
            if (showcase == "")
            {
                if (name == "Shop2")
                    save = "Shop";
                if (name == "Guide" || name == "BossGuide")
                {
                    species = name == "Guide" ? 4 : 3;
                    form = name == "Guide" ? 1 : 3;
                }
                if (Enum.TryParse(name, out Page parsed))
                    page = parsed;
                else
                    page = name == "Shop2" ? Page.Shop : name == "BossGuide" ? Page.Guide : Page.Play;
                if (name == "Continue")
                {
                    page = Page.Title;
                    save = "Board";
                }
                if (name == "Confirm")
                    save = "Finale";
                if (name == "Order")
                    save = "Peak";
                if (name == "Settings" || name == "Pause")
                    save = "Hunt";
                if (name == "Packed")
                    save = "Wave";
                if (name == "Burst")
                    save = "Swarm";
                if (!File.Exists(Path.Combine(dir, save + ".run")) && page == Page.Play)
                    save = "Play";
                string path = Path.Combine(dir, save + ".run");
                if (File.Exists(path))
                {
                    journal = Journal.Read(File.ReadAllText(path));
                    r.onEvent = Respond;
                    selected = r.stage;
                }
                yaw = r.heading;
                pitch = r.tilt;
                switch (name)
                {
                case "Dash":
                case "Shell":
                case "Spark":
                    r.stamps = Array.IndexOf(Run.Aces, name);
                    r.todayKills = 4;
                    journal.Input(0, 360, 0, 4);
                    r.x = 0;
                    r.z = 1125;
                    yaw = 0;
                    pitch = 6;
                    break;
                case "Stamp":
                    r.x = -2496;
                    r.z = -1326;
                    yaw = 281;
                    pitch = -9;
                    break;
                case "Gauntlet":
                case "Popper":
                    r.rank[0] = 4;
                    r.rank[2] = 3;
                    r.rank[15] = name == "Popper" ? 1 : 0;
                    r.charge = 51;
                    r.x = 389;
                    r.z = 533;
                    yaw = 194;
                    pitch = 6;
                    break;
                case "Floor":
                    r.x = -489;
                    r.z = 1212;
                    yaw = 159;
                    pitch = 6;
                    break;
                case "Lift":
                    r.x = 526;
                    r.z = -1102;
                    yaw = 207;
                    pitch = 0;
                    break;
                case "Night":
                    r.left = 162;
                    r.x = 703;
                    r.z = 647;
                    yaw = 214;
                    pitch = 0;
                    break;
                case "Balcony":
                case "Packed":
                    r.x = -2494;
                    r.z = 1723;
                    r.y = 690;
                    yaw = 127;
                    pitch = 16;
                    r.focus = -1;
                    break;
                case "Burst":
                    journal.Input(r.heading, 360, 7);
                    break;
                }
                transform.position = V(r.x * .01f, 1.72f + r.y * .01f, r.z * .01f);
                Array.Clear(sizes, 0, sizes.Length);
            }
            yield return new WaitForSeconds(name == "Burst" ? .12f : quickProof ? .095f : .38f);
            yield return new WaitForEndOfFrame();
            var image = ScreenCapture.CaptureScreenshotAsTexture();
            if (char.IsDigit(name[0]))
            {
                int h = image.height;
                var square = new Texture2D(h, h, TextureFormat.RGB24, false);
                square.SetPixels(image.GetPixels((image.width - h) / 2, 0, h, h));
                square.Apply();
                File.WriteAllBytes(Path.Combine(dir, name + ".png"), square.EncodeToPNG());
                Destroy(square);
            }
            else
                File.WriteAllBytes(Path.Combine(dir, name + ".png"), image.EncodeToPNG());
            Destroy(image);
        }
        if (quickProof)
        {
            orderProof = false;
            page = Page.Guide;
            for (species = 0; species < Run.Count; species++)
            {
                for (form = 0; form < 4 + Run.WildCount(species); form++)
                {
                    yield return new WaitForEndOfFrame();
                    if (form == 3)
                        Capture(dir, "King" + species);
                    if (form >= 4)
                        Capture(dir, "Wild" + WildId);
                }
            }
            species = form = 0;
            page = Page.Shop;
            journal = Journal.Read(File.ReadAllText(Path.Combine(dir, "Finale.run")));
            factoryShop = false;
            yield return new WaitForEndOfFrame();
            Capture(dir, "FullShop");
            factoryShop = true;
            yield return new WaitForEndOfFrame();
            Capture(dir, "FullFactory");
            page = Page.Atlas;
            for (selected = 0; selected < Run.Count; selected++)
            {
                yield return new WaitForEndOfFrame();
                Capture(dir, "Map" + selected);
            }
            page = Page.Board;
            yield return new WaitForEndOfFrame();
            Capture(dir, "Clear");
            page = Page.Title;
            for (int k = 0; k < Run.Count; k++)
            {
                PoseCrew(k);
                yield return new WaitForEndOfFrame();
                Capture(dir, "Crew" + k);
            }
            page = Page.Help;
            for (lesson = 0; lesson < 5; lesson++)
            {
                yield return new WaitForEndOfFrame();
                Capture(dir, "Lesson" + lesson);
            }
            lesson = selected = 0;
            page = Page.Play;
            journal = Journal.Read(File.ReadAllText(Path.Combine(dir, "Peak.run")));
            r.mobs[r.BossSlot] =
                new Run.Mob { x = 0, z = 1550, kind = r.stage, boss = true, hp = 80, full = 160 };
            r.guard = 3 + r.stage;
            r.focus = -1;
            r.x = 0;
            r.z = 765;
            yaw = 0;
            pitch = 0;
            yield return new WaitForEndOfFrame();
            Capture(dir, "Shield");
        }
        orderProof = false;
        if (Directory.Exists(Path.Combine(dir, "bench")))
        {
            yield return MeasureCrowd(dir);
            yield return MeasureImpacts(dir);
        }
        if (Directory.Exists(Path.Combine(dir, "take")))
            yield return Film(dir);
        Application.Quit();
    }
    // Measure the cost of drawing a moving crowd at the last stop. Simulation is
    // frozen after the first pod empties, so the camera and population stay fixed.
    IEnumerator MeasureCrowd(string dir)
    {
        page = Page.Play;
        Array.Clear(sizes, 0, sizes.Length);
        noticeTime = 0;
        // Stress the highest legal feed capacity independently of the pilot's purchase order.
        journal = new Journal();
        r.stage = 5;
        Array.Copy(Run.Caps, r.rank, Run.Gear.Length);
        journal.Start(1);
        for (int t = 0; t < 120; t++)
            journal.Input(14, 360, 0, 4);
        if (Array.FindAll(r.mobs, m => m.Live).Length != r.Slots)
            throw new Exception("Incomplete last pod");
        r.x = 0;
        r.z = 450;
        transform.position = V(0, 1.72f, 4.5f);
        yaw = 0;
        pitch = 4;
        int count = 0;
        foreach (var m in r.mobs)
            if (m.Live)
                count++;
        SetEco(false);
        for (int i = 0; i < 45; i++)
            yield return null;
        var times = new double[240];
        double last = Time.realtimeSinceStartupAsDouble;
        for (int i = 0; i < times.Length; i++)
        {
            yield return null;
            double now = Time.realtimeSinceStartupAsDouble;
            times[i] = (now - last) * 1000;
            last = now;
        }
        Array.Sort(times);
        Debug.Log(
            $"Crowd {count} mobs, {Screen.width}x{Screen.height}, {SystemInfo.graphicsDeviceName}, 240 frames p50 {times[119]:F2} ms p95 {times[227]:F2} ms");
        yield return new WaitForEndOfFrame();
        var image = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Path.Combine(dir, "Crowd.png"), image.EncodeToPNG());
        Destroy(image);
    }
    IEnumerator Film(string dir)
    {
        RandomSeed();
        Time.captureFramerate = 30;
        page = Page.Play;
        showGuide = false;
        hideHud = false;
        string[] scenes = { "Play", "Peak" };
        int frame = 0;
        foreach (string scene in scenes)
        {
            journal = Journal.Read(File.ReadAllText(Path.Combine(dir, scene + ".run")));
            r.onEvent = Respond;
            effects.Clear();
            ClearPulp();
            Array.Clear(sizes, 0, sizes.Length);
            anim = 4;
            noticeTime = bob = sale = swingTime = 0;
            pitch = r.tilt;
            yaw = r.heading;
            transform.position = V(r.x * .01f, 1.72f, r.z * .01f);
            string[] trace = File.ReadAllLines(Path.Combine(dir, scene + ".trace"));
            int tick = 0;
            for (int local = 0; local < trace.Length * 3 / 2; local++, frame++)
            {
                if (local % 3 != 2)
                {
                    int[] cmd = Array.ConvertAll(trace[tick++].Split(' '), int.Parse);
                    if (!journal.Input(cmd[0], cmd[1], cmd[2], cmd[3]))
                        throw new Exception("Bad replay command");
                    if (cmd[1] != 360)
                        bob += .5f;
                    noticeTime -= .05f;
                    yaw = cmd[0];
                    pitch = cmd[3];
                }
                yield return new WaitForEndOfFrame();
                var texture = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(dir, "take", frame.ToString("D4") + ".jpg"),
                                   texture.EncodeToJPG(94));
                Destroy(texture);
            }
            Debug.Log("Filmed " + r.todayKills + " kills and " + r.todaySold + " sales at " +
                      Run.Places[r.stage] + " through frame " + frame);
        }
        Time.captureFramerate = 0;
    }
    void RandomSeed()
    {
        UnityEngine.Random.InitState(617);
    }
#endif
}
}

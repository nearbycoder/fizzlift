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
            transform.position = V(-1.69f, 2.08f, -6.72f);
            transform.rotation = Q(-6, 5);
            eye.fieldOfView = 60;
            Scenery();
            void Monster(int k, float a, float b, float c, float size, float roll, bool king = false)
            {
                Vector3 p = transform.TransformPoint(V(a, b, c));
                var rot = Q(3 + 12 * a, 0, roll);
                Draw(mobNames[k], p, rot, U(size));
                if (king)
                    Draw("crown", p + rot * V(0, .94f * size, 0), rot, U(size * 1.15f));
                Shadow(p, 2.56f * size, 1.73f * size);
            }
            Monster(1, .145f, -.46f, 3.78f, 1.07f, -16);
            Monster(2, 3.07f, .67f, 4.71f, 1.06f, 16);
            Monster(4, 2.26f, -.654f, 3.736f, 1.11f, -12);
            Monster(0, .903f, -.314f, 2.774f, 1.099f, 10, true);
            for (int i = 0; i < 13; i++)
                Prop("star",
                     transform.TransformPoint(
                         V(.912f + 1.068f * Mathf.Sin(i * 2.4f), .12f + .86f * Mathf.Cos(i * 2.4f), 2.34f)),
                     0, .116f + i % 4 * .04f);
        }
        else
        {
            int k = showcase[0] - '0';
            eye.backgroundColor = C(new[] { "40DEC9", "FEC62A", "FF8556", "63D7F4", "FFCD2C", "70E5CC" }[k]);
            transform.position = V(0, .15f, -3);
            transform.rotation = Q();
            eye.fieldOfView = 37;
            Draw(mobNames[k], Vector3.zero, Q(9, 0, 9), U(1));
        }
#endif
    }
    void StartSurvey()
    {
#if FIZZ_PROOF && UNITY_STANDALONE
        var args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, "-proof");
        if (i < 0)
            return;
        survey = true;
        Application.runInBackground = true;
        StartCoroutine(Checks(args[i + 1]));
#endif
    }
    void Survey() {}
#if FIZZ_PROOF && UNITY_STANDALONE
    IEnumerator Checks(string dir)
    {
        yield return new WaitForSeconds(1);
        foreach (string name in new[] { "0", "1", "2", "3", "4", "5", "Hero", "Title", "Deck", "Play", "Shop",
                                        "Board", "Atlas", "Help", "Peak", "Burst", "Finale" })
        {
            showcase = name.Length == 1 || name == "Hero" ? name : "";
            hideHud = name == "Deck" || showcase != "";
            if (showcase == "")
                switch (name)
                {
                case "Deck":
                case "Play":
                    page = Page.Play;
                    yaw = 0;
                    pitch = 9;
                    transform.position = V(0, 1.82f, -6.5f);
                    break;
                case "Peak":
                case "Burst":
                    page = Page.Play;
                    pitch = 12;
                    yaw = 0;
                    break;
                default:
                    page = (Page)Enum.Parse(typeof(Page), name);
                    break;
                }
            string path = Path.Combine(dir, name + ".run");
            if (File.Exists(path))
            {
                journal = Journal.Read(File.ReadAllText(path));
                r.onEvent = Respond;
                selected = r.stage;
            }
            if (name == "Burst")
            {
                for (int i = 0; i < 4; i++)
                    journal.Input(0, 360, 7);
            }
            if (name == "Peak" || name == "Burst")
                transform.position = V(r.x * .01f, 1.82f, r.z * .01f);
            yield return new WaitForSeconds(name == "Burst" ? .12f : .38f);
            yield return new WaitForEndOfFrame();
            var image = ScreenCapture.CaptureScreenshotAsTexture();
            if (name.Length == 1)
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
        if (Directory.Exists(Path.Combine(dir, "take")))
            yield return Film(dir);
        Application.Quit();
    }
    IEnumerator Film(string dir)
    {
        RandomSeed();
        Time.captureFramerate = 30;
        page = Page.Play;
        showGuide = false;
        hideHud = false;
        string[] scenes = { "Play", "Peak" };
        for (int scene = 0; scene < scenes.Length; scene++)
        {
            journal = Journal.Read(File.ReadAllText(Path.Combine(dir, scenes[scene] + ".run")));
            r.onEvent = Respond;
            effects.Clear();
            anim = 4;
            noticeTime = 0;
            pitch = 9;
            yaw = 0;
            transform.position = V(0, 1.82f, -6.5f);
            for (int frame = 0; frame < 240; frame++)
            {
                if (frame % 3 != 2)
                {
                    int best = 99999;
                    float target = 0, tilt = 9;
                    int move = 360;
                    foreach (var m in r.mobs)
                    {
                        if (!m.Live)
                            continue;
                        int dx = m.x - r.x, dz = m.z - r.z, n = Run.Len(dx, dz);
                        float a = Mathf.Atan2(dx, dz) * Mathf.Rad2Deg;
                        int score =
                            (int)(Mathf.Abs(Mathf.DeltaAngle(yaw, a)) * 14 + n * .24f) - (m.ace ? 630 : 0);
                        if (score < best)
                        {
                            best = score;
                            target = a;
                            tilt = Mathf.Clamp(Mathf.Atan2(85, n) * Mathf.Rad2Deg, 5, 26);
                        }
                    }
                    if (r.bag.Count >= r.Capacity || frame % 120 > 93 && r.bag.Count > 0)
                    {
                        target = Mathf.Atan2(-r.x, Run.Hopper - r.z) * Mathf.Rad2Deg;
                        tilt = 7;
                    }
                    if (frame > 11 && frame < 34)
                        move = 0;
                    if (frame > 120 && frame < 144)
                        move = 90;
                    yaw = Mathf.MoveTowardsAngle(yaw, target, 5.4f);
                    pitch = Mathf.MoveTowards(pitch, tilt, 2.3f);
                    journal.Input(Degree(yaw), move, 7, Mathf.RoundToInt(pitch));
                    noticeTime -= .05f;
                }
                yield return new WaitForEndOfFrame();
                var texture = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(dir, "take", (frame + 240 * scene).ToString("D4") + ".jpg"),
                                   texture.EncodeToJPG(95));
                Destroy(texture);
            }
            Debug.Log("Filmed " + r.todayKills + " kills and " + r.todaySold + " sales at " +
                      Run.Places[r.stage]);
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

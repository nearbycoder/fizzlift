#if FIZZ_PROOF && UNITY_STANDALONE
using UnityEngine;
using System;
using System.IO;
using System.Collections;

namespace Fizzlift
{
public partial class Flight
{
    // Replay the same legal inputs under each effects setting. Only the renderer changes.
    IEnumerator MeasureImpacts(string dir)
    {
        string start = File.ReadAllText(Path.Combine(dir, "Peak.run"));
        int[][] trace = Array.ConvertAll(File.ReadAllLines(Path.Combine(dir, "Peak.trace")),
                                         line => Array.ConvertAll(line.Split(' '), int.Parse));
        string result = null;
        var endOfFrame = new WaitForEndOfFrame();
        Time.captureFramerate = 60;
        page = Page.Play;
        hideHud = showGuide = false;
        for (gore = 0; gore < 3; gore++)
        {
            journal = Journal.Read(start);
            r.onEvent = Respond;
            ClearPulp();
            RandomSeed();
            Array.Clear(sizes, 0, sizes.Length);
            effects.Clear();
            yaw = r.heading;
            pitch = r.tilt;
            anim = 4;
            shake = noticeTime = bob = sale = swingTime = blast = recoil = 0;
            transform.position = V(r.x * .01f, 1.72f, r.z * .01f);
            for (int w = 0; w < 30; w++)
                yield return endOfFrame;
            var times = new double[trace.Length * 3];
            int peak = 0, frame = 0;
            double last = Time.realtimeSinceStartupAsDouble;
            foreach (var cmd in trace)
            {
                if (!journal.Input(cmd[0], cmd[1], cmd[2], cmd[3]))
                    throw new Exception("Invalid trace input");
                yaw = cmd[0];
                pitch = cmd[3];
                if (cmd[1] != 360)
                    bob += .5f;
                noticeTime -= .05f;
                for (int w = 0; w < 3; w++)
                {
                    yield return endOfFrame;
                    double now = Time.realtimeSinceStartupAsDouble;
                    times[frame++] = (now - last) * 1000;
                    last = now;
                    if (gore != 0)
                        peak = Math.Max(peak, quadPos.Count / 4);
                }
            }
            var state =
                $"{r.todayKills} kills, {r.todayLoaded} loaded, {r.todaySold} sold, {r.todayCoins} coins, {r.Queued} queued, {r.left} remaining";
            if (result != null && state != result)
                throw new Exception("Effects changed the replay result");
            result = state;
            if ((gore == 2) != (poolIndex > 0) || (gore != 0) != (sprayIndex > 0))
                throw new Exception("Incorrect impact mode");
            Array.Sort(times);
            Debug.Log(
                $"Impacts {gore}: {state}, {peak} peak quads, {frame} frames p50 {times[frame/2-1]:F2} ms p95 {times[(frame*95-1)/100]:F2} ms");
        }
        gore = 2;
        Time.captureFramerate = 0;
    }
    IEnumerator PulpTest(string dir)
    {
        Directory.CreateDirectory(dir);
        Time.captureFramerate = 60;
        for (int i = 0; i < 10; i++)
            yield return null;
        for (int k = 0; k < 6; k++)
        {
            SetupPulp(k);
            yield return new WaitForEndOfFrame();
            if (!journal.Input(0, 360, Run.Attack, 28) || r.todayKills != 1)
                throw new Exception("Expected a single kill");
            for (int frame = 1; frame <= 99; frame++)
            {
                yield return new WaitForEndOfFrame();
                if (frame == 6 || frame == 15 || frame == 35 || frame == 99)
                    Capture(dir, k + "-" + frame);
            }
        }
        // Check all new meshes through the live hit, collapse and pickup path.
        for (int k = 0; k < Run.Count; k++)
            for (int n = Run.FirstWild[k]; n < Run.FirstWild[k + 1]; n++)
            {
                SetupPulp(k);
                r.mobs[0].wild = n;
                r.mobs[0].beat = -1;
                r.mobs[0].hand = 1;
                yield return new WaitForEndOfFrame();
                Capture(dir, "Target" + n);
                journal.Input(0, 360, Run.Attack, 28);
                if (r.todayKills != 1)
                    throw new Exception("New arrival kill " + n);
                for (int i = 0; i < 35; i++)
                    yield return new WaitForEndOfFrame();
                Capture(dir, "Husk" + n);
                journal.Input(0, 360, Run.Vacuum, 28);
                if (r.bag.Count != 1 || r.bag[0].wild != n)
                    throw new Exception("New arrival pickup " + n);
                yield return new WaitForEndOfFrame();
            }
        string baseline = null;
        for (gore = 2; gore >= 0; gore--)
        {
            SetupPulp(0);
            yield return new WaitForEndOfFrame();
            journal.Input(0, 360, Run.Attack, 28);
            for (int i = 0; i < 11; i++)
                yield return new WaitForEndOfFrame();
            Capture(dir, "Mode" + gore);
            if ((poolIndex > 0) != (gore == 2) || (sprayIndex > 0) != (gore > 0))
                throw new Exception("Gore mode");
            journal.Input(0, 360, Run.Vacuum, 28);
            for (int i = 0; i < 21; i++)
                yield return new WaitForEndOfFrame();
            Capture(dir, "Carry" + gore);
            yaw = 180;
            pitch = 36;
            for (int i = 0; i < 26; i++)
            {
                journal.Input(180, 180, 0, 36);
                for (int j = 0; j < 3; j++)
                    yield return new WaitForEndOfFrame();
            }
            for (int i = 0; i < 26; i++)
                yield return new WaitForEndOfFrame();
            Capture(dir, "Feed" + gore);
            if (r.Queued != 1 || (rollers[0] > 0) != (gore == 2))
                throw new Exception("Feed failed");
            if (baseline != null && baseline != journal.Encode())
                throw new Exception("Visual settings changed commands");
            baseline = journal.Encode();
        }
        gore = 2;
        SetupPulp(4);
        r.left = 138;
        r.rank[15] = 1;
        r.rank[1] = 3;
        r.rank[0] = 6;
        r.mobs[0].boss = true;
        r.mobs[0].full = 100;
        r.mobs[0].hp = 1;
        r.z = 660;
        transform.position = V(0, 1.72f, 6.6f);
        pitch = 8;
        yield return new WaitForEndOfFrame();
        journal.Input(0, 360, Run.Attack, 4);
        for (int i = 0; i < 14; i++)
            yield return new WaitForEndOfFrame();
        Capture(dir, "NightBoss");
        if (!r.crowned)
            throw new Exception("Night test");
        page = Page.Settings;
        yield return new WaitForEndOfFrame();
        Capture(dir, "Settings");
        Debug.Log("Pulp tests complete");
        Application.Quit();
    }
    void SetupPulp(int k)
    {
        RandomSeed();
        page = Page.Play;
        showGuide = hideHud = false;
        journal = new Journal();
        journal.Start(0);
        r.onEvent = Respond;
        for (int l = 1; l < Run.Max; l++)
            r.mobs[l].wait = -1;
        r.x = 0;
        r.z = 890;
        r.mobs[0] = new Run.Mob { x = 0, z = 1100, hp = 1, full = 20, kind = k, turn = 34 };
        yaw = 0;
        pitch = 28;
        transform.position = V(0, 1.72f, 8.9f);
        shake = noticeTime = bob = whiteHit = sale = blast = recoil = swingTime = 0;
        swing = 0;
        effects.Clear();
        ClearPulp();
        Array.Clear(sizes, 0, sizes.Length);
        anim = 1;
    }
    static void Capture(string dir, string name)
    {
        var screenshot = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Path.Combine(dir, name + ".jpg"), screenshot.EncodeToJPG(94));
        Destroy(screenshot);
    }
}
}
#endif

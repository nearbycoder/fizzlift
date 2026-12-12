using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace Fizzlift
{
public partial class Flight : MonoBehaviour
{
    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
    static Vector3 U(float n) => Vector3.one * n;
    static Quaternion Q(float yaw = 0, float pitch = 0, float roll = 0) => Quaternion.Euler(pitch, yaw, roll);
    static Color C(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        return c;
    }
    static readonly Color[] FruitColors = { C("EC8335"), C("8AA94D"), C("6E99AF"),
                                            C("A180BC"), C("D5666E"), C("E9B450") };
    static readonly string[] Trees = { "palm", "limeTree", "shard", "cap", "cactus", "solar" };
    static readonly string[] Sky = { "29B1F5", "12C6CD", "528DEC", "8363C0", "FF8094", "429EDD" };
    static readonly string[] Fog = { "FFF2CB", "FFFACA", "FFEBD9", "FFCFAF", "FFE984", "FFF2B3" };
    static readonly string[] Deck = { "F7BB79", "FFCF8D", "EAB08C", "ED987B", "FFBF80", "FFCF75" };
    Dictionary<string, Mesh> meshes = new Dictionary<string, Mesh>();
    Material candy, sky, floor, pool, hand, surface, vapor;
    readonly Material[] skins = new Material[6];
    MaterialPropertyBlock block;
    Camera eye;
    class Effect
    {
        public string name;
        public Vector3 start, speed, goal;
        public float t, duration, scale, spin;
        public int type;
    }
    readonly List<Effect> effects = new List<Effect>();
    readonly Vector3[] positions = new Vector3[Run.Max];
    readonly float[] sizes = new float[Run.Max], headings = new float[Run.Max];
    static readonly string[] AceFins = { "dashFins", "shellFins", "sparkFins" };
    readonly string[] distantNames = new string[6], bossNames = new string[6];
    readonly string[] husks = new string[6], rinds = new string[6], remnants = new string[6];
    int gore = 2;
    readonly string[] wildNames = new string[Run.Wild.Length], farWild = new string[Run.Wild.Length];
    readonly string[] wildHusks = new string[Run.Wild.Length], wildParts = new string[Run.Wild.Length];
    string Husk(int kind, int wild) => wild != 0 ? wildHusks[wild] : husks[kind];
    string Cargo(Run.Seed fruit) => gore == 2         ? Husk(fruit.kind, fruit.wild)
                                    : fruit.wild != 0 ? wildNames[fruit.wild]
                                                      : mobNames[fruit.kind];
    readonly string[] mobNames = new string[6], dropNames = new string[6];
    readonly string[,] traits = new string[6, 3];
    static readonly Color[] Strains = { Color.white, new Color(1.166f, .936f, .792f),
                                        new Color(.84f, 1.032f, 1.23f) };
    float anim, recoil, shake, whiteHit, sale, blast, bob;
    int saleKind, lastBlend;
    static Vector3 Intake(int lane) => V(Run.LaneX[lane] * .01f, .318f, Run.Hopper * .01f);
    int salePrice, swing;
    float swingTime;
    void LoadArt()
    {
        eye = gameObject.AddComponent<Camera>();
        eye.nearClipPlane = .045f;
        eye.farClipPlane = 180;
        eye.clearFlags = CameraClearFlags.SolidColor;
        eye.backgroundColor = C("EBFFFA");
        var shader = Resources.Load<Shader>("Sherbet");
        Shader.SetGlobalTexture("_Wear", WearMap());
        surface = new Material(shader);
        surface.SetFloat("_Mode", 5);
        for (int k = 0; k < skins.Length; k++)
        {
            skins[k] = new Material(shader);
            skins[k].SetFloat("_Mode", 4);
            skins[k].SetFloat("_Species", k);
        }
        candy = new Material(shader);
        hand = new Material(shader) { renderQueue = 3100 };
        hand.SetFloat("_Mode", 3);
        sky = new Material(shader);
        sky.SetFloat("_Mode", 1);
        floor = new Material(shader);
        floor.SetFloat("_Mode", 2);
        vapor = new Material(Resources.Load<Shader>("Vapor"));
        pool = new Material(Resources.Load<Shader>("Pool"));
        block = new MaterialPropertyBlock();
        using (var br = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Fizz").bytes)))
        {
            while (br.BaseStream.Position < br.BaseStream.Length)
            {
                string key = br.ReadString();
                int n = br.ReadInt32(), num = br.ReadInt32();
                var vs = new Vector3[n];
                var ns = new Vector3[n];
                var cs = new Color32[n];
                for (int i = 0; i < n; i++)
                {
                    vs[i] = V(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
                    ns[i] = V(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
                    cs[i] = new Color32(br.ReadByte(), br.ReadByte(), br.ReadByte(), br.ReadByte());
                }
                var ix = new int[num];
                for (int i = 0; i < num; i++)
                    ix[i] = br.ReadInt32();
                var m = new Mesh { name = key, vertices = vs, normals = ns, colors32 = cs, triangles = ix };
                m.RecalculateBounds();
                meshes[key] = m;
            }
        }
        // Draw the sky sphere from the inside.
        var dome = meshes["sky"];
        var ts = dome.triangles;
        Array.Reverse(ts);
        dome.triangles = ts;
        var plane =
            new Mesh { vertices = new[] { V(-.5f, 0, -.5f), V(-.5f, 0, .5f), V(.5f, 0, .5f), V(.5f, 0, -.5f) },
                       triangles = new[] { 0, 1, 2, 0, 2, 3 } };
        meshes["plane"] = plane;
        for (int k = 0; k < 6; k++)
        {
            husks[k] = "husk" + k;
            rinds[k] = "rind" + k;
            remnants[k] = "remnant" + k;
            mobNames[k] = "mob" + k;
            distantNames[k] = "distant" + k;
            bossNames[k] = "boss" + k;
            dropNames[k] = "core" + k;
            for (int t = 1; t <= 2; t++)
                traits[k, t] = "trait" + k + t;
        }
        for (int n = 1; n < Run.Wild.Length; n++)
        {
            wildNames[n] = "mobWild" + n;
            farWild[n] = "farWild" + n;
            wildParts[n] = "remnantWild" + n;
            wildHusks[n] = "huskWild" + n;
        }
        BuildHall();
        InitPulp();
    }
    void Draw(string model, Vector3 pos, Quaternion rot, Vector3 scale, Material mat = null, float flash = 0,
              Color? tint = null, Vector4 pose = default, float wound = 0)
    {
        block.Clear();
        if (pose != Vector4.zero)
            block.SetVector("_Pose", pose);
        if (gore == 2 && wound > .001f)
            block.SetFloat("_Wound", wound);
        if (flash > 0)
            block.SetFloat("_Flash", flash);
        if (tint.HasValue)
            block.SetColor("_Tint", tint.Value);
        var matrix = Matrix4x4.TRS(pos, rot, scale);
        if (exposure != null)
            Expose(model, matrix);
        Graphics.DrawMesh(meshes[model], matrix, mat ?? candy, 0, eye, 0, block, ShadowCastingMode.Off, false,
                          null, LightProbeUsage.Off);
    }
    void Shadow(Vector3 pos, float w, float d, float alpha = .33f)
    {
        Draw("plane", V(pos.x, .021f, pos.z), Quaternion.identity, V(w, 1, d), pool, 0,
             new Color(.058f, .095f, .094f, alpha));
    }
    void Prop(string key, Vector3 pos, float yaw = 0, float scale = 1) => Draw(key, pos, Q(yaw), U(scale));
    static Vector3 Place(Run.Mob m) => V(m.x * .01f, .79f, m.z * .01f);
    void Beast(int k, int strain, Vector3 pos, Quaternion rot, Vector3 size, Vector4 pose, Color coat,
               float flash = 0, float wound = 0)
    {
        if (strain >= 4)
        {
            int n = Run.FirstWild[k] + strain - 4;
            float reach = eco ? 8 : 12;
            Draw((pos - transform.position).sqrMagnitude > reach * reach * size.y * size.y ? farWild[n]
                                                                                           : wildNames[n],
                 pos, rot, size, skins[k], flash, coat, pose, wound);
            return;
        }
        bool boss = strain == 3;
        if (boss)
            strain = 2;
        Color color = boss ? coat : coat * Strains[strain];
        float cutoff = eco ? 8 : 12;
        bool far = (pos - transform.position).sqrMagnitude > cutoff * cutoff * size.y * size.y;
        // Shared sheen, with distinct skin grain on citrus, berries and rind.
        var skin = skins[k];
        Draw(far ? distantNames[k] : mobNames[k], pos, rot, size, skin, flash, color, pose, wound);
        if (strain > 0)
            Draw(traits[k, strain], pos, rot, size, skin, flash, color, pose, wound);
        if (boss)
            Draw(bossNames[k], pos, rot, size, skin, flash, color, pose, wound);
    }
    void Monsters(float dt)
    {
        var r = page == Page.Title ? display : this.r;
        for (int i = 0; i < Run.Max; i++)
        {
            var m = r.mobs[i];
            if (m.wait != 0)
            {
                sizes[i] = 0;
                continue;
            }
            float phase = anim * (m.kind == 5 ? 5.8f : m.kind == 2 ? 12 : 10.47f) + i * 92.61f;
            float stride = Mathf.Sin(phase), beat = Mathf.Cos(phase);
            float variation = page == Page.Title ? 0 : ((i * 7 + r.day * 3) % 9 - 4) * .21f;
            float warn = m.Tell ? 1 : 0;
            float h = m.Core ? .576f : m.boss ? 2.23f : m.ace ? 1.343f : m.rare ? 1.119f : .854f;
            h *= 1 + variation * .095f;
            float hop = .037f * Mathf.Abs(stride);
            if (m.kind == 1)
                hop = .427f * Mathf.Max(0, Mathf.Sin(m.turn * Mathf.PI / 10));
            if (m.kind == 2)
                hop = .428f + .12f * beat;
            if (m.kind == 3)
                hop -= warn * .094f;
            if (m.wild != 0)
            {
                var animal = Run.Wild[m.wild];
                hop = animal.lift > 0 ? animal.lift * .01f + .094f * beat - .117f * warn
                                      : .054f * Mathf.Abs(stride) - .037f * warn;
                if (m.wild == 4 || m.wild == 14 || m.wild == 17)
                    hop += .186f * Mathf.Max(0, stride) * (1 - warn);
            }
            float y = m.Core ? .306f : .667f * h + hop;
            if (page == Page.Title && m.kind == 2)
                y += 2.32f + .18f * Mathf.Sin(anim * 1.682f);
            Vector3 target = V(m.x * .01f, y, m.z * .01f);
            float travel = Mathf.Atan2(-m.vx, -m.vz) * Mathf.Rad2Deg;
            if (sizes[i] == 0)
                headings[i] = travel;
            else
                headings[i] = Mathf.LerpAngle(headings[i], travel, 1 - Mathf.Exp(-dt * 8.5f));
            if (sizes[i] == 0 || !r.Playing)
                positions[i] = target;
            else
                positions[i] = Vector3.Lerp(positions[i], target, 1 - Mathf.Exp(-dt * 24));
            sizes[i] = h;
            Vector3 pos = positions[i];
            float range = (pos - transform.position).sqrMagnitude;
            collapsed[i] = Mathf.Max(0, collapsed[i] - dt);
            if (Vector3.Dot(pos - transform.position, transform.forward) < -2.5f * h)
                continue;
            if (!eco && range < 225)
                Shadow(pos + V(.42f, 0, -.286f) * y, 2.11f * h, 1.84f * h, .346f);
            Shadow(pos, 2.57f * h, 1.917f * h, .567f - .36f * hop);
            if (m.Core)
            {
                float rotation = i * 137.5f;
                if (gore == 2)
                {
                    var size = m.boss ? 1.76f : m.ace ? 1.284f : m.rare ? 1.066f : .88f;
                    float remaining = collapsed[i] / .381f;
                    float tumble = Mathf.Sin(remaining * Mathf.PI);
                    var resting = V(pos.x, pos.y - .297f + size * .295f + tumble * .19f, pos.z);
                    Draw(Husk(m.kind, m.wild), resting,
                         Q(rotation + remaining * 49, tumble * 18, tumble * (i % 2 == 0 ? 31 : -31)), U(size));
                }
                else
                    Draw(m.wild != 0  ? farWild[m.wild]
                         : range > 56 ? distantNames[m.kind]
                                      : mobNames[m.kind],
                         pos, Q(rotation, 39 + 16 * Mathf.Sin(i), 68 + i % 4 * 13), V(h, h * .57f, h * .64f),
                         null, 0, new Color(.73f, .68f, .61f));

                if (m.rare || m.ace || m.boss)
                    Prop("halo", pos, 0, .89f);
                continue;
            }
            Vector3 face = pos - transform.position;
            float yaw = Mathf.Atan2(face.x, face.z) * Mathf.Rad2Deg;
            // A sidestepping crab watches the player. The runners lean into their actual turns.
            if (page != Page.Title)
            {
                float follow = m.kind == 0 ? .27f : m.kind == 3 ? .98f : m.kind == 2 ? .82f : .68f;
                float attention = m.flash > 0 ? .17f : Mathf.Lerp(.43f, 1, Mathf.InverseLerp(3, 46, range));
                yaw = Mathf.LerpAngle(yaw, headings[i], follow * attention);
            }
            float force = m.flash > 0 ? .916f : 1;
            float lean = m.kind == 2 ? stride * 9 : m.kind == 3 ? 0 : stride * 2;
            float tuck = m.kind == 3 ? warn * 14 : m.kind == 5 ? warn * -8 : 0;
            if (m.wild != 0)
            {
                var animal = Run.Wild[m.wild];
                tuck = warn * 11;
                force *= 1 - warn * .124f;
                lean = animal.lift > 0 ? stride * 7 + m.hand * 4 : stride * 2;
                if (m.wild == 2 && m.beat == 0)
                    tuck = (animal.steps[0].ticks - m.turn) * -30;
            }
            Color coat = Color.Lerp(new Color(.87f, .934f, 1.081f), new Color(1.151f, .999f, .768f),
                                    .5f + .5f * variation);
            if (m.rare)
                coat = new Color(1.27f, 1.16f, .647f);
            if (m.ace)
                coat = new Color(1.22f, .849f, .704f);
            var pose = new Vector4(stride, beat, warn, m.boss ? 1.2f : variation);
            int strain = m.wild != 0 ? 4 + m.wild - Run.FirstWild[m.kind]
                         : m.boss    ? 3
                         : m.ace     ? 1
                                     : (i + r.day - 1 + m.kind) % 3;
            Beast(m.kind, strain, pos, Q(yaw, tuck, lean), V(h * (1 - variation * .069f), h * force, h), pose,
                  coat, m.flash > 0 ? .53f : warn * .076f, m.full > 0 ? 1 - (float)m.hp / m.full : 0);
            if (m.ace && page != Page.Title)
                Draw(AceFins[r.AceKind], pos, Q(yaw, tuck, lean), U(h), skins[m.kind], m.flash > 0 ? .53f : 0,
                     Color.white, pose);
            if (m.boss && r.guard > 0)
                for (int g = 0; g < 3; g++)
                    Draw("halo", pos + V(0, g - .7f, 0), Q(0, Mathf.Sin(anim * 5) * 19), U(4.33f));
            if (m.rare || m.ace || m.boss)
            {
                if (page != Page.Title)
                    Prop("halo", V(pos.x, .077f, pos.z), 0, h * 2.06f);
            }
        }
    }
    void FX(string key, Vector3 p, Vector3 v, float time, float size, int type = 0)
    {
        if (effects.Count < 480)
            effects.Add(new Effect { name = key, start = p, speed = v, duration = time, scale = size,
                                     spin = Random.value * 360, type = type });
    }
    void Respond(int ev, int i, int k)
    {
        Vector3 at = i >= 0 && i < Run.Max ? Place(r.mobs[i]) : Vector3.zero;
        switch (ev)
        {
        case Run.Hit:
            whiteHit = .118f;
            recoil = 1;
            if (r.mobs[i].Live)
                Spurt(i, false);
            if (!r.HasPopper)
                Swing();
            if (r.HasPopper)
                FX("bit5", at, Vector3.zero, .089f, .054f, 4);
            break;
        case Run.Kill:
            bool big = r.mobs[i].ace || r.mobs[i].boss;
            if (big)
            {
                Banner(r.mobs[i].boss ? "CROWN WON!" : "ACE DOWN   " + r.stamps + "/3");
                shake = .18f;
            }
            Spurt(i, true);
            break;
        case Run.Grab:
            if (k < 0)
                FeedSplash(-k - 1, r.mobs[i].kind, 1, .23f);
            FX(gore == 2 ? Husk(r.mobs[i].kind, r.mobs[i].wild) : dropNames[r.mobs[i].kind], at,
               k < 0 ? Intake(-k - 1) : transform.TransformPoint(V(-.211f, -.25f, .649f)), .277f, .61f,
               k < 0 ? 2 : 5);
            break;
        case Run.Empty:
            // The front of the queue may still hold fruit from a previous delivery.
            var queue = r.bays[k].line;
            int skip = queue.Count - i, shown = 0;
            foreach (var seed in queue)
            {
                if (skip-- > 0)
                    continue;
                if (shown == 0)
                    FeedSplash(k, seed.kind, i, .42f);
                FX(Cargo(seed), transform.position + transform.forward * .74f - transform.up * .34f,
                   Intake(k) - V(0, .984f, 0), .502f + .053f * shown, .58f, 2);
                if (++shown == 8)
                    break;
            }
            break;
        case Run.Sale:
            sale = 1.06f;
            saleKind = i;
            lastBlend = k;
            break;
        case Run.Packed:
            FX(dropNames[k], V(Run.LaneX[i] * .01f, 1.33f, -7.49f), V(0, 1, 0), .19f, .19f);
            break;
        case Run.Shipped:
            salePrice = i;
            for (int j = 0; j < 5; j++)
                FX("star", V(0, 1.58f, -21.26f), Random.insideUnitSphere * 3 + V(0, 5, 0), .73f, .34f);
            break;
        case Run.Charged:
            Banner("SKY DECK    /    BURST READY");
            break;
        case Run.Siren:
            Banner("LAST CALL    /    12s TO SHIP");
            break;
        case Run.Landed:
            Banner("MISSED    /    PICK IT BACK UP");
            break;
        case Run.Surge:
            blast = .52f;
            shake = .117f;
            break;
        case Run.Boss:
            Banner(i == r.BossSlot ? Run.Kings[r.stage] + " HAS LANDED"
                                   : Run.Aces[r.AceKind].ToUpper() + " ACE INBOUND");
            break;
        case Run.Shield:
            Banner("SHIELD UP!");
            break;
        case Run.Bump:
            shake = .076f;
            break;
        }
    }
    void Particles(float dt)
    {
        for (int j = effects.Count - 1; j >= 0; j--)
        {
            var e = effects[j];
            e.t += dt;
            float t = e.t / e.duration;
            if (t >= 1)
            {
                effects[j] = effects[effects.Count - 1];
                effects.RemoveAt(effects.Count - 1);
                continue;
            }
            var p = e.start;
            float h = e.scale * (1 - t * t);
            switch (e.type)
            {
            case 0:
                p += e.speed * e.t - Vector3.up * (10 * e.t * e.t);
                break;
            case 1:
                h = e.scale * Mathf.Min(1, (1 - t) * 6);
                break;
            case 2:
                p = Vector3.Lerp(p, e.speed, t) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * 1.42f);
                break;
            case 5:
                p = Vector3.Lerp(p, transform.TransformPoint(V(-.221f, -.302f, .633f)), t);
                h *= 1 - .69f * t;
                break;
            case 4:
                var start = transform.TransformPoint(V(.253f, -.189f, .968f));
                var d = p - start;
                Draw(e.name, (p + start) / 2, Quaternion.LookRotation(d), V(h, h, d.magnitude));
                continue;
            }
            if ((p - transform.position).sqrMagnitude < .138f)
                continue;
            Prop(e.name, p, e.type == 1 ? e.spin : anim * 126 + e.spin, h);
        }
        if (blast > 0)
            Prop("halo", V(r.x * .01f, .391f, r.z * .01f), 0, (.56f - blast) * 34);
    }
    void View(float dt)
    {
        anim += dt;
        swingTime = Mathf.Max(0, swingTime - dt);
        shake = Mathf.Max(0, shake - dt);
        whiteHit -= dt;
        sale -= dt;
        blast -= dt;
        recoil = Mathf.Max(0, recoil - 7 * dt);
        bool title = page == Page.Title;
        eye.fieldOfView = title ? 60 : fov + (r.rush > 0 && motion ? 4 : 0);
        if (showcase != "")
        {
            ShowcaseArt();
            return;
        }
        if (page == Page.Guide)
        {
            Inspect();
            return;
        }
        if (title)
        {
            transform.position = V(-6.118f, 2.24f, 6.48f - Mathf.Clamp((1.83f - eye.aspect) * 4.22f, 0, 3.25f));
            transform.rotation = Q(-1 + Mathf.Sin(anim * .42f) * 1.61f, .2f);
        }
        else
        {
            var target = V(r.x * .01f, 1.72f + r.y * .01f + (motion ? .035f * Mathf.Sin(bob) : 0), r.z * .01f);
            transform.position = Vector3.Lerp(transform.position, target, 1 - Mathf.Exp(-dt * 25));
            transform.rotation = Q(yaw, pitch + (motion ? shake * 8 * Mathf.Sin(anim * 170) : 0));
        }
        Scenery();
        Monsters(dt);
        if (!title)
            Particles(dt);
        RenderPulp(dt);
        if (page == Page.Play && !hideHud)
            Hands();
    }
    void Swing()
    {
        if (swingTime > .186f)
            return;
        swing = swing == 1 ? -1 : 1;
        swingTime = .323f;
    }
    void Hands()
    {
        float f = Mathf.Tan(eye.fieldOfView * Mathf.Deg2Rad * .5f) / .637f;
        float sway = motion ? .009f * Mathf.Sin(bob * .5f) : 0;
        float bounce = motion ? .008f * Mathf.Cos(bob) : 0;
        Vector3 carry = V(sway, (-.242f + bounce) * f, .624f);
        Quaternion facing = transform.rotation;
        bool showCargo = r.carried.count > 0 || r.bag.Count > 0 && !r.HasPopper;
        if (r.CollectedCount > 0)
        {
            if (r.carried.count > 0)
                Basket(transform.TransformPoint(carry - V(0, .053f, 0)), facing * Q(0, 6), .259f, r.carried,
                       hand);
            else if (showCargo)
            {
                int k = r.bag[0].kind;
                if (gore == 2)
                    Draw(Cargo(r.bag[0]), transform.TransformPoint(carry), facing * Q(-13, -7, 6), U(.208f),
                         hand);
                else
                    Draw(Cargo(r.bag[0]), transform.TransformPoint(carry), facing * Q(-6, 21, 52),
                         U(k == 2 ? .109f : .166f), hand, 0, new Color(.72f, .68f, .64f));
            }
            if (showGuide)
            {
                Vector3 land = V(r.LandX * .01f, .159f, r.LandZ * .01f);
                bool ok = r.carried.count > 0
                              ? Run.Len(r.LandX, r.LandZ - Run.Lift) < 348
                              : Run.Len(r.LandX - Run.LaneX[r.NearLane(r.LandX)], r.LandZ - Run.Hopper) <= 267;
                Prop("halo", land, 0, 1.24f);
                if (ok)
                    Prop("star", land + Vector3.up * .471f, anim * 126, .544f);
            }
        }
        for (int j = -1; j <= 1; j += 2)
        {
            bool loaded = showCargo;
            if (j == 1 && r.HasPopper && !loaded)
            {
                var pos = V(.363f + sway, (-.277f + bounce) * f, .587f - .046f * recoil);
                var tool = transform.TransformPoint(pos);
                var axis = facing * Q(-15, -8 - recoil * 6, 3);
                var size = U(.464f);
                Draw("nozzle", tool, axis, size, hand, wound: rightStain);
                Draw("syrup", tool, axis * Q(0, 0, -anim * 137), size, hand, 0, FruitColors[r.stage] * 1.6f);
                Draw("popRotor", tool, axis * Q(0, 0, anim * (r.rush > 0 ? 289 : 62)), size, hand);
                if (r.rank[1] > 0)
                    Draw("carousel", tool, axis, size, hand);
                if (r.rank[1] >= 3)
                    Draw("popCrest", tool, axis * Q(0, 0, anim * 29), size, hand);
                int pips = r.rush > 0 ? 8 : r.charge * 8 / 100;
                for (int q = 0; q < pips; q++)
                    Draw("box", tool + axis * V(0, .308f, -.168f + .038f * q) * size.x, axis,
                         V(.139f, .009f, .025f) * size.x, hand, 0, q < 7 ? C("AAFFF5") : Yellow);
                continue;
            }
            float punch = !r.HasPopper && swing == j ? Mathf.Sin(swingTime / .323f * Mathf.PI) : 0;
            float side = loaded ? .204f : .299f;
            var at = V(j * (side - punch * .208f) + sway,
                       ((loaded ? -.311f : -.277f) + bounce + punch * .211f) * f, .427f + .218f * punch);
            Vector3 elbow = V(.474f * j, -.545f * f, .155f);
            var arm = at - elbow;
            var angle = Quaternion.Slerp(Q(-j * 23, -13), Quaternion.LookRotation(arm), punch);
            float glove = .514f + .137f * punch;
            if (punch > .043f)
            {
                Vector3 wrist = at - angle * Vector3.forward * .242f * glove;
                Vector3 sleeve = wrist - elbow;
                Draw("pad", transform.TransformPoint((wrist + elbow) * .5f),
                     facing * Quaternion.FromToRotation(Vector3.up, sleeve),
                     V(.236f * glove, sleeve.magnitude * .534f, .236f * glove), hand, 0, C("354747"));
            }
            Draw(j == 1 ? "right" : "left", transform.TransformPoint(at), facing * angle * Q(0, 0, j * 18),
                 U(glove), hand, wound: j == 1 ? rightStain : leftStain);
            var wristRotation = facing * angle * Q(0, 0, j * 18);
            if (r.rank[0] >= 1)
                Draw("gauntlet", transform.TransformPoint(at), wristRotation, U(glove), hand,
                     wound: j == 1 ? rightStain : leftStain);
            if (r.rank[0] >= 3)
            {
                Vector3 center = transform.TransformPoint(at);
                Draw("pistonCuff", center, wristRotation, U(glove), hand, wound: j == 1 ? rightStain : leftStain);
                int cells = r.rush > 0 ? 5 : r.charge / 20;
                for (int n = 0; n < cells; n++)
                {
                    var pip = V((n - 2) * .029f, .169f, .035f);
                    Draw("box", center + wristRotation * pip * glove, wristRotation,
                         V(.021f, .007f, .012f) * glove, hand, 0, cells == 5 ? Warm : C("AAFFF5"));
                }
            }
            if (j == -1 && r.rank[2] > 0)
            {
                Draw("vortexCuff", transform.TransformPoint(at), wristRotation, U(glove), hand);
                if (r.rank[2] >= 3)
                    Draw("vortexHalo", transform.TransformPoint(at), wristRotation * Q(0, 0, anim * 96), U(glove),
                         hand);
            }
        }
    }
}
}

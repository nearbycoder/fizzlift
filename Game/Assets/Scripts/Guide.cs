using UnityEngine;

namespace Fizzlift
{
public partial class Flight
{
    int species, form;
    static readonly string[,] Forms = {
        { "Orchard crab", "Peelback", "Thorn claw" }, { "Reed hopper", "Fan cheek", "Lantern frog" },
        { "Cave glider", "Split wing", "Moon spot" }, { "Orchard boar", "Curl horn", "Razorback" },
        { "Seed mantis", "Sunburst", "Twin sickle" }, { "Rind guardian", "Pike shoulder", "Gold plume" }
    };
    static readonly string[] Behavior = {
        "One claw crushes and the other hooks. Watch the front legs. Tangs sidestep when you get close.",
        "A low crouch comes just before a spring. Cut across the leap instead of chasing the last landing.",
        "Look above the floor. Bluebats approach in a spiral and their wingtips can hide the rest of the flock.",
        "The head drops before a charge. Step aside, then turn to catch the boar as it slows.",
        "The sickles open wide before a sprint. Get close as it slows and strike the seed plate.",
        "Heavy shoulders rise before it reverses direction. Expect more than one hit to bring it down."
    };
    float spin, dragAngle;
    bool turning;
    void ResetGuide()
    {
        spin = dragAngle = 0;
        turning = false;
    }
    int WildId => form < 4 ? 0 : Run.FirstWild[species] + form - 4;
    void TurnPage(int step)
    {
        species = (species + step + Run.Count) % Run.Count;
        form = Mathf.Min(form, 3 + Run.WildCount(species));
        ResetGuide();
    }
    void Inspect()
    {
        eye.backgroundColor = C("1B2A2D");
        eye.fieldOfView = 46;
        transform.position = V(0, .12f, -4.079f);
        transform.rotation = Q();
        Shader.SetGlobalFloat("_Night", 0);
        float t = anim * 2.931f;
        var pose = new Vector4(Mathf.Sin(t), Mathf.Cos(t), .29f, 0);
        if (form >= 4)
        {
            // Use the center of the viewing frame, above the name and rotate hint.
            Layout();
            var pivot = eye.ScreenToWorldPoint(
                V(safe.x + W * .7365f * scale, Screen.height - safe.y - (H * .5f - 35) * scale, 4.079f));
            var bounds = meshes[wildNames[WildId]].bounds;
            float span = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
            float fit = Mathf.Min(.899f, 1.82f / span) * Mathf.Min(1, 720f / H);
            var rot = Q(Mathf.Rad2Deg * Mathf.Atan2(pivot.x, 4.079f) + 20 + spin +
                            (motion ? Mathf.Sin(anim * .53f) * 12 : 0),
                        -10);
            Beast(species, form, pivot - rot * bounds.center * fit, rot, U(fit), pose, Color.white);
            return;
        }
        float height = species == 5 ? -.302f : species == 4 ? -.297f : species == 2 ? .132f : 0;
        float size = species == 2 ? .754f : species == 1 ? 1.055f : .912f;
        if (form == 3)
            size *= .881f;
        float x = (eye.aspect * .473f) * 1.723f;
        size *= Mathf.Min(.963f, eye.aspect * .556f);
        Beast(species, form, V(x, height + .132f + .019f * Mathf.Cos(t), 0),
              Q(18 + spin + (motion ? 16 * Mathf.Sin(anim * .53f) : 0), 7), U(size), pose, Color.white);
    }
    void FieldGuide()
    {
        float a = W * .5f - 558, top = H * .5f - 294;
        float center = W * .7365f;
        RectFill(a - 29, top - 10, 535, 602, Ink, 8);
        RectFill(a - 28, top + 14, 5, 65, Yellow);
        Icon(Sign.Book, a, top + 15, 30, Mint);
        Txt("FIELD GUIDE     /     0" + (species + 1) + "   OF   06", a + 45, top + 7, 406, 48, 21, Mint, L,
            bold);
        bool extra = form >= 4;
        var animal = Run.Wild[WildId];
        var name = extra ? animal.name : Run.Fruit[species];
        Txt(name.ToUpperInvariant(), a - 3, top + 47, 478, 88, name.Length > 10 ? 63 : 75, Frost, L);
        Txt(Run.Places[species].ToUpperInvariant() + "    /    " + Num(r.kills[species]) + " LOCAL KILLS", a,
            top + 135, 477, 31, 19, Yellow, L);
        RectFill(a, top + 179, 472, 2, LineColor);
        Note(extra ? animal.tip
             : form == 3
                 ? Run.Kings[species] + (" lands after the order and all three aces. At half health the shield " +
                                         "goes up. Kill the reinforcements to finish the fight.")
                 : Behavior[species],
             a, top + 183, 469, 100, 20, Paper);
        if (Button(Run.Fruit[species].ToUpperInvariant() + " FORMS", a, top + 293, 231, 49, extra ? Mid : Paper,
                   20))
            form = 0;
        if (Button("NEW ARRIVALS   /   " + Run.WildCount(species), a + 240, top + 293, 232, 49,
                   extra ? Mint : Mid, 19))
            form = 4;
        if (extra)
        {
            for (int i = 0; i < Run.WildCount(species); i++)
            {
                int n = Run.FirstWild[species] + i;
                float w = i == 2 && Run.WildCount(species) == 3 ? 472 : 232;
                if (Button(Run.Wild[n].name, a + i % 2 * 240, top + 355 + i / 2 * 60, w, 52,
                           form == 4 + i ? Yellow : Mid, 22))
                    form = 4 + i;
            }
        }
        else
        {
            for (int i = 0; i < 3; i++)
                if (Button(Forms[species, i], a + i * 160, top + 355, 152, 52, i == form ? Mint : Mid, 20))
                    form = i;
            if (ActionButton(Sign.Crown, "BOSS    /    " + Run.Kings[species].ToUpperInvariant(), a, top + 415,
                             472, 52, form == 3 ? Yellow : Mid, 21))
                form = 3;
        }
        if (ActionButton(Sign.Prev, "PREVIOUS", a, top + 491, 167, 65, Paper, 21))
            TurnPage(-1);
        if (ActionButton(Sign.Next, "NEXT", a + 178, top + 491, 141, 65, Yellow, 22))
            TurnPage(1);
        if (ActionButton(Sign.Back, "BACK", a + 330, top + 491, 142, 65, Mid, 22))
            SetPage(Page.Title);
        float width = Mathf.Min(490, W * .4f);
        Corners(center - width * .5f, top + 17, width, 485, 26, Steel);
        Txt((form >= 4   ? Run.Wild[WildId].name
             : form == 3 ? Run.Kings[species]
                         : Forms[species, form])
                .ToUpperInvariant(),
            center - 209, top + 514, 418, 43, 27, Paper);
        Txt("DRAG TO ROTATE", center - 179, top + 555, 358, 29, 17, Mint, M, bold);
        var ev = Event.current;
        var area = new Rect(center - width * .5f, top + 17, width, 485);
        if (ev.type == EventType.MouseDown && area.Contains(ev.mousePosition))
        {
            turning = true;
            dragAngle = ev.mousePosition.x;
            ev.Use();
        }
        else if (turning && ev.type == EventType.MouseDrag)
        {
            spin -= (ev.mousePosition.x - dragAngle) * .58f;
            dragAngle = ev.mousePosition.x;
            ev.Use();
        }
        else if (ev.type == EventType.MouseUp)
            turning = false;
    }
}
}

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
    bool turning, magnified;
    Page guideReturn;
    void OpenGuide(int stop, int shape = 0)
    {
        guideReturn = page;
        species = stop;
        form = shape;
        ResetGuide();
        SetPage(Page.Guide);
    }
    void SelectForm(int n)
    {
        form = n;
        ResetGuide();
    }
    void ResetGuide()
    {
        spin = dragAngle = 0;
        turning = magnified = false;
    }
    int WildId => form < 4 ? 0 : Run.FirstWild[species] + form - 4;
    void TurnPage(int step)
    {
        species = (species + step + Run.Count) % Run.Count;
        form = Mathf.Min(form, 3 + Run.WildCount(species));
        ResetGuide();
    }
    void NextUnlogged()
    {
        int k = species, n = form;
        do
        {
            if (++n == 4 + Run.WildCount(k))
            {
                k = (k + 1) % Run.Count;
                n = 0;
            }
            if (r.formKills[k, n] == 0)
            {
                species = k;
                SelectForm(n);
                return;
            }
        } while (k != species || n != form);
    }
    void Inspect()
    {
        eye.backgroundColor = C("1B2A2D");
        eye.fieldOfView = 46;
        transform.position = V(0, .12f, -4.079f);
        transform.rotation = Q();
        Shader.SetGlobalFloat("_Night", 0);
        var pivot = eye.ScreenToWorldPoint(
            V(safe.x + W * .7365f * scale, Screen.height - safe.y - (H * .5f - 23) * scale, 4.079f));
        if (!guideSky)
        {
            guideSky = new Material(Resources.Load<Shader>("Study"));
            guideSky.SetTexture("_Stops", stops);
        }
        guideSky.SetVector("_Frame", new Vector4((safe.x + W * .7365f * scale) / Screen.width,
                                                 1 - (safe.y + (H * .5f - 23) * scale) / Screen.height,
                                                 eye.aspect, species));
        Draw("plane", V(0, 0, 5), Q(), U(10), guideSky);
        float t = anim * 2.931f;
        var pose = new Vector4(Mathf.Sin(t), Mathf.Cos(t), .22f, 0);
        var bounds = meshes[form >= 4 ? wildNames[WildId] : mobNames[species]].bounds;
        if (form == 1 || form == 2 || form == 3)
            bounds.Encapsulate(meshes[traits[species, Mathf.Min(2, form)]].bounds);
        if (form == 3)
            bounds.Encapsulate(meshes[bossNames[species]].bounds);
        float longest = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
        float fit = Mathf.Min(1.14f, (form >= 4 ? 1.81f : 1.84f) / longest) * Mathf.Min(1, 720f / H);
        float angle = spin + 17 + (motion ? Mathf.Sin(anim * .5f) * 11 : 0);
        var rot = Q(Mathf.Rad2Deg * Mathf.Atan2(pivot.x, 4.079f) + angle, -9);
        if (magnified)
            fit *= 1.34f;
        Beast(species, form, pivot - rot * bounds.center * fit, rot, U(fit), pose, Color.white);
    }
    bool Specimen(int n, string name, float x, float y, float w)
    {
        var rect = new Rect(x, y, w, 53);
        bool pick = form == n, hover = !Mobile && rect.Contains(Event.current.mousePosition);
        var tint = pick ? (n == 3 ? Yellow : Mint) : hover ? LineColor : Dusk;
        RectFill(x, y, w, 53, tint, 5);
        if (pick)
            RectFill(x + 1, y + 9, 3, 35, Ink);
        PrintFruit(species, x + 6, y + 5, 43, n);
        if (r.formKills[species, n] > 0)
        {
            RectFill(x + 4, y + 30, 20, 20, Ink, 10);
            Icon(Sign.Done, x + 6, y + 32, 16, Mint);
        }
        Txt(name, x + 53, y - 1, w - 58, 54, name.Length > 10 && w < 166 ? 17 : 20, pick ? Ink : Frost, L);
        return GUI.Button(rect, GUIContent.none, GUIStyle.none);
    }
    void FieldGuide()
    {
        float a = W * .5f - 558, top = H * .5f - 294;
        float center = W * .7365f;
        Card(a - 28, top - 12, 535, 610, Ink, 9, 6);
        Icon(Sign.Book, a, top + 12, 26, Yellow);
        Txt("FIELD GUIDE    /    0" + (species + 1) + "   OF   06", a + 38, top + 3, 277, 44, 19, Mint, L, bold);
        int count = r.Discovered;
        if (count == 44)
        {
            Icon(Sign.Cup, a + 331, top + 13, 23, Yellow);
            Txt("44 / 44  LOGGED", a + 352, top + 4, 121, 42, 17, Warm, R, bold);
        }
        else
        {
            if (Button("", a + 304, top + 3, 168, 43, Dusk))
                NextUnlogged();
            Txt(count + " / 44   LOGGED", a + 309, top + 4, 124, 42, 17, Warm, M, bold);
            Icon(Sign.Next, a + 437, top + 13, 23, Yellow);
        }
        bool extra = form >= 4;
        var animal = Run.Wild[WildId];
        var name = extra ? animal.name : form == 3 ? Run.Kings[species] : Run.Fruit[species];
        Txt(name.ToUpperInvariant(), a - 2, top + 42, 481, 79,
            name.Length > 13  ? 51
            : name.Length > 9 ? 59
                              : 68,
            Frost, L);
        RectFill(a, top + 127, 472, 42, Dusk, 5);
        Icon(Sign.Kill, a + 10, top + 136, 24, Yellow);
        Txt(Num(r.formKills[species, form]) + " KILLS", a + 43, top + 126, 157, 43, 19, Frost, L, bold);
        RectFill(a + 183, top + 137, 2, 22, LineColor);
        Txt(Num(r.BaseHealth(species, form)) + " HP", a + 200, top + 126, 106, 43, 19, Cool, L, bold);
        RectFill(a + 303, top + 137, 2, 22, LineColor);
        Txt(form == 3                                  ? "BOSS"
            : (extra ? animal.lift > 0 : species == 2) ? "AIRBORNE"
                                                       : "GROUND",
            a + 313, top + 126, 150, 43, 19, Warm, M, bold);
        Note(extra ? animal.tip
             : form == 3
                 ? Run.Kings[species] + (" lands after the order and all three aces. At half health the shield " +
                                         "goes up. Kill the reinforcements to finish the fight.")
                 : Behavior[species],
             a, top + 175, 469, 106, 20, Paper);
        for (int i = 0; i < 2; i++)
        {
            bool pick = extra == (i == 1);
            float left = a + 239 * i;
            RectFill(left, top + 286, 233, 51, pick ? Mid : Deep, 4);
            Txt(i == 0 ? Run.Fruit[species].ToUpperInvariant() + " FORMS"
                       : "NEW ARRIVALS    /    " + Run.WildCount(species),
                left, top + 284, 233, 51, 20, pick ? Frost : Steel);
            if (pick)
                RectFill(left + 8, top + 334, 217, 3, Yellow);
            if (GUI.Button(new Rect(left, top + 286, 233, 51), GUIContent.none, GUIStyle.none))
                SelectForm(4 * i);
        }
        if (extra)
        {
            for (int i = 0; i < Run.WildCount(species); i++)
                if (Specimen(4 + i, Run.Wild[Run.FirstWild[species] + i].name, a + 240 * (i % 2),
                             top + 349 + 62 * (i / 2), i == 2 && Run.WildCount(species) == 3 ? 472 : 232))
                    SelectForm(i + 4);
        }
        else
        {
            for (int i = 0; i < 3; i++)
                if (Specimen(i, Forms[species, i], a + 160 * i, top + 349, 152))
                    SelectForm(i);
            if (Specimen(3, "BOSS    /    " + Run.Kings[species].ToUpperInvariant(), a, top + 411, 472))
                SelectForm(3);
        }
        if (ActionButton(Sign.Prev, "PREVIOUS", a, top + 491, 167, 65, Paper, 21))
            TurnPage(-1);
        if (ActionButton(Sign.Next, "NEXT", a + 178, top + 491, 141, 65, Yellow, 22))
            TurnPage(1);
        if (ActionButton(Sign.Back, "BACK", a + 330, top + 491, 142, 65, Mid, 22))
            SetPage(guideReturn);
        float width = Mathf.Min(490, W * .4f);
        float edge = center - width * .5f;
        Corners(edge, top + 17, width, 485, 26, Steel);
        Card(edge + 12, top + 29, 239, 36, Ink);
        Icon(Sign.Route, edge + 19, top + 36, 21, Yellow);
        Txt(Run.Places[species].ToUpperInvariant(), edge + 49, top + 29, 196, 36, 18, Paper, L);
        var zoomBox = new Rect(edge + width - 110, top + 26, 99, 43);
        if (Button(magnified ? "FIT" : "ZOOM  +", zoomBox.x, zoomBox.y, zoomBox.width, zoomBox.height,
                   magnified ? Mint : Ink, 18))
            magnified = !magnified;
        string label = form >= 4 ? Run.Wild[WildId].name : form == 3 ? Run.Kings[species] : Forms[species, form];
        Card(center - 173, top + 508, 346, 48, Ink, 6);
        Txt(label.ToUpperInvariant(), center - 170, top + 508, 340, 46, 26, Paper);
        Txt("DRAG TO ROTATE", center - 179, top + 558, 358, 29, 17, Mint, M, bold);
        var ev = Event.current;
        var area = new Rect(center - width * .5f, top + 17, width, 485);
        if (ev.type == EventType.MouseDown && area.Contains(ev.mousePosition) &&
            !zoomBox.Contains(ev.mousePosition))
        {
            turning = true;
            dragAngle = ev.mousePosition.x;
            ev.Use();
        }
        else if (ev.type == EventType.ScrollWheel && area.Contains(ev.mousePosition))
        {
            magnified = ev.delta.y < 0;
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

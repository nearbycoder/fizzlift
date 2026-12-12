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
    void Inspect()
    {
        eye.backgroundColor = C("1B2A2D");
        eye.fieldOfView = 46;
        transform.position = V(0, .12f, -4.079f);
        transform.rotation = Q();
        Shader.SetGlobalFloat("_Night", 0);
        float t = anim * 2.931f;
        float height = species == 5 ? -.302f : species == 4 ? -.297f : species == 2 ? .132f : 0;
        float size = species == 2 ? .754f : species == 1 ? 1.055f : .912f;
        if (form == 3)
            size *= .881f;
        float x = (eye.aspect * .451f) * 1.723f;
        var pose = new Vector4(Mathf.Sin(t), Mathf.Cos(t), .29f, 0);
        Beast(species, form, V(x, height + .132f + .019f * Mathf.Cos(t), 0),
              Q(18 + 23 * Mathf.Sin(anim * .67f), 7), U(size), pose, Color.white);
    }
    void FieldGuide()
    {
        float a = W * .069f, top = H * .5f - 287;
        Txt("FIELD GUIDE     /     0" + (species + 1) + "   OF   06", a, top, 466, 39, 21, Mint, L, bold);
        Txt(Run.Fruit[species].ToUpperInvariant(), a - 3, top + 43, 513, 114, 90, Paper, L);
        Txt(Run.Places[species].ToUpperInvariant() + "     /     " + Num(r.kills[species]) + " KILLS", a,
            top + 166, 482, 44, 24, Yellow, L);
        Note(form == 3 ? Run.Kings[species] + (" lands after the order and all three aces. At half health the " +
                                               "shield goes up. Kill the reinforcements to finish the fight.")
                       : Behavior[species],
             a, top + 212, 458, 118, 20, Paper);
        for (int i = 0; i < 3; i++)
        {
            if (Button(Forms[species, i], a + i * 159, top + 340, 151, 51, i == form ? Mint : Mid, 20))
                form = i;
        }
        if (Button("BOSS    /    " + Run.Kings[species].ToUpperInvariant(), a, top + 398, 469, 51,
                   form == 3 ? Mint : Mid, 21))
            form = 3;
        if (Button("PREVIOUS", a, top + 471, 158, 67, Paper, 23))
            species = (species + 5) % 6;
        if (Button("NEXT", a + 169, top + 471, 158, 67, Yellow, 23))
            species = (species + 1) % 6;
        if (Button("BACK", a + 338, top + 471, 131, 67, Mid, 23))
            SetPage(Page.Title);
        Txt(form == 3 ? Run.Kings[species].ToUpperInvariant() : Forms[species, form].ToUpperInvariant(),
            W * .725f - 225, top + 528, 450, 45, 20, Mint, M, bold);
    }
}
}

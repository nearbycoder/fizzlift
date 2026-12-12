using UnityEngine;

namespace Fizzlift
{
public partial class Flight
{
    void Sheet(float x, float y, string name, string tag)
    {
        Card(x, y, 1074, 632, Paper, 34, 10);
        Txt(name, x + 40, y + 17, 700, 77, 47, Ink, L);
        RectFill(x + 40, y + 96, 994, 4, Ink, 2);
        Txt(tag, x + 624, y + 25, 406, 58, 24, Blue, R);
    }
    void Board(float x, float y)
    {
        Sheet(x, y, r.Complete ? "CLEAR FOR TAKEOFF!" : "SHIFT " + r.day + "  /  CLOSED", Run.Places[r.stage]);
        string[] labels = { "KILLS", "SOLD", "BEST CHAIN", "EARNED" };
        string[] amounts = { Num(r.todayKills), Num(r.todaySold), "x" + r.todayBest, "$" + Num(r.todayCoins) };
        for (int i = 0; i < 4; i++)
        {
            float a = x + 40 + i * 251;
            RectFill(a, y + 122, 239, 100, i == 3 ? Yellow : Ink, 19);
            Txt(labels[i], a, y + 134, 239, 29, 20, i == 3 ? Ink : Mint);
            Txt(amounts[i], a, y + 158, 239, 56, 38, i == 3 ? Ink : White);
        }
        Txt("FLIGHT ORDER", x + 44, y + 239, 394, 42, 25, Ink, L);
        string[] terms = { "Sodas shipped", Run.Fruit[r.stage] + " kills",
                           r.stage == 0 ? "Single flavor" : "Blends", "Aces slain", Run.Kings[r.stage] };
        int[] actual = { r.shipped, r.featured, r.mixed, r.stamps, r.crowned ? 1 : 0 };
        int[] need = { r.Order, r.Hunt, r.Mix, 3, 1 };
        for (int i = 0; i < 5; i++)
        {
            float b = y + 282 + i * 38;
            Note(terms[i], x + 45, b, 181, 32, 20, Ink);
            Meter(x + 235, b + 7, 161, 18, need[i] == 0 ? 1 : actual[i] / (float)need[i], Mint);
            Txt(actual[i] >= need[i] ? "DONE"
                : i == 4             ? r.Qualified ? "HUNT" : "LOCKED"
                                     : actual[i] + "/" + need[i],
                x + 399, b, 108, 32, 18, actual[i] >= need[i] ? Blue : Dim, R);
        }
        string hint = r.Complete     ? "Crown secured. Spend your coins here or take them to the next stop."
                      : r.Qualified  ? "The boss is waiting. Follow HUNT and finish it before the bell."
                      : r.stamps < 3 ? "Kill " + r.AceThreshold +
                                           " to summon an ace. Take down one per shift. Three aces and a " +
                                           "full order call out the boss."
                      : r.mixed < r.Mix
                          ? "Alternate core colors in the press. Each change makes a blend for double pay."
                          : "Keep shipping and hunt the local species to summon the boss.";
        Note(hint, x + 545, y + 233, 473, 93, 19, Ink);
        Txt("NEXT SHIFT PERK", x + 544, y + 339, 425, 36, 22, Blue, L);
        for (int i = 0; i < 3; i++)
        {
            float a = x + 541 + i * 165;
            if (Button(Run.Perks[i], a, y + 382, 158, 49, perk == i ? Mint : White, 19))
                perk = i;
            Note(Run.PerkText[i], a, y + 439, 158, 27, 16, Ink, M);
        }
        string bonus = r.Bonus && r.todaySold > 0
                           ? "Chain tip earned    +$" + Num(r.Gift)
                           : "Chain " + r.BonusGoal + " kills and ship for a $" + Num(r.Gift) + " tip";
        Note(bonus + "      /      " + r.Queued + " cores queued      /      $" + Num(r.score) + " to spend",
             x + 42, y + 471, 989, 42, 19, Blue);
        if (Button("UPGRADES", x + 37, y + 530, 235, 65, Mint, 26))
        {
            back = page;
            SetPage(Page.Shop);
        }
        if (Button("ROUTE", x + 284, y + 530, 155, 65, White, 24))
        {
            back = page;
            selected = r.stage;
            SetPage(Page.Atlas);
        }
        if (Button("HOME", x + 451, y + 530, 142, 65, White, 24))
            SetPage(Page.Title);
        if (Button(r.Complete ? r.stage == 5 ? "LIGHT THE FESTIVAL" : "FLY TO NEXT STOP"
                              : "START SHIFT " + (r.day + 1),
                   x + 608, y + 530, 428, 65, Yellow, 29))
            BoardAction();
    }
    string Gain(int i)
    {
        int n = r.rank[i];
        switch (i)
        {
        case 0:
            return "Damage   " + r.Power + " to " + (r.Power + n + 2);
        case 1:
            return "Hit " + (n + 1) + " extra " + (n == 0 ? "foe" : "foes");
        case 2:
            return "Pull range   " + ((345 + (n + 1) * 122) * .01f).ToString("0.0") + " m";
        case 3:
            return "Carry " + (r.Capacity + n + 2) + " kills";
        case 4:
            return "Press " + (6 + (n + 1) * 4 + (n + 1) * (n + 1) / 2) * 5 + " / min";
        case 5:
            return (n + 2) + " bottles per kill";
        case 6:
            return "Walk at " + ((r.Speed + 3) * .2f).ToString("0.0") + " m/s";
        case 8:
            return n == 2 ? "Ship straight to the lift" : "Add 3.06 m of belt";
        case 9:
            return (r.Presses + 1) + " parallel lines";
        case 10:
            return "Add 12s of daylight";
        case 11:
            return (10 + 4 * n) + " more per delivery";
        case 12:
            return "+1.1s of sprint";
        case 13:
            return "+1.6 m throw distance";
        case 14:
            return "Case fits " + (r.CaseSize + 15);
        case 15:
            return "Fire from 18 m away";
        default:
            return "Fly " + (n + 1) * 12 + " cores / min";
        }
    }
    bool factoryShop;
    void Shop(float x, float y)
    {
        Sheet(x, y, factoryShop ? "WORKSHOP   /   2" : "WORKSHOP   /   1", "$" + Num(r.score) + "   IN POCKET");
        for (int slot = 0; slot < 8; slot++)
        {
            int i = slot + (factoryShop ? 8 : 0);
            float a = x + 36 + (slot % 2) * 506, b = y + 120 + (slot / 2) * 99;
            bool max = r.rank[i] >= Run.Caps[i], locked = r.Need(i) > r.stage,
                 can = !max && !locked && r.score >= r.Cost(i);
            RectFill(a, b, 493, 91, White, 16);
            Txt(Run.Gear[i], a + 17, b + 7, 197, 36, 24, Ink, L);
            Txt(r.rank[i] + " / " + Run.Caps[i], a + 190, b + 7, 87, 34, 17, Blue, R);
            Note(max ? "Fully upgraded" : Gain(i), a + 17, b + 42, 284, 35, 18, Dim);
            string text = max ? "MAX" : locked ? "STOP " + (r.Need(i) + 1) : "$" + Num(r.Cost(i));
            if (Button(text, a + 298, b + 14, 179, 58,
                       max   ? Mint
                       : can ? Yellow
                             : C("DCD7D0"),
                       23, can) &&
                journal.Buy(i))
            {
                dirty = true;
                Save();
            }
        }
        if (Button("1    HUNT & BOTTLE", x + 37, y + 531, 333, 63, factoryShop ? White : Mint, 23))
            factoryShop = false;
        if (Button("2    FACTORY & GEAR", x + 388, y + 531, 353, 63, factoryShop ? Mint : White, 23))
            factoryShop = true;
        if (Button("BACK", x + 785, y + 531, 249, 63, Yellow))
            SetPage(back);
    }
    void Atlas(float x, float y)
    {
        Sheet(x, y, "THE SKY ROUTE", "STOP  " + (r.stage + 1) + "  /  6");
        for (int i = 0; i < 6; i++)
        {
            float b = y + 119 + 66 * i;
            if (Button((i + 1) + "    " + Run.Places[i], x + 39, b, 355, 56,
                       i == selected  ? FruitColors[i]
                       : i <= r.stage ? White
                                      : C("DBD8CF"),
                       23))
                selected = i;
        }
        int k = selected;
        RectFill(x + 422, y + 119, 610, 385, Ink, 23);
        Txt(Run.Places[k], x + 455, y + 143, 539, 60, 40, FruitColors[k], L);
        Note(Run.Notes[k], x + 456, y + 210, 537, 115, 22, Paper);
        Note("Local monster     " + Run.Fruit[k] + "     /     " + "Kills  " + Num(r.kills[k]), x + 456, y + 337,
             551, 39, 19, Mint);
        Note("Boss     " + Run.Kings[k], x + 456, y + 377, 549, 36, 20, Paper);
        Txt(r.logStars[k] > 0 ? r.logStars[k] + " / 3 STARS"
            : k == r.stage    ? "YOU ARE HERE"
                              : "CLEAR STOP " + k + " TO UNLOCK",
            x + 456, y + 431, 526, 45, 23, Yellow, L);
        Note("Earn three stars in 6 shifts or fewer. Earn two in 7 to 9.", x + 45, y + 527, 725, 65, 19, Blue);
        if (Button("BACK", x + 785, y + 531, 249, 63, Yellow))
            SetPage(back);
    }
    void Pause(float x, float y)
    {
        x += 297;
        Card(x, y + 45, 480, 542, Paper, 28);
        Txt("ON A BREAK", x, y + 68, 480, 83, 48, Ink);
        if (Button("RESUME", x + 40, y + 170, 400, 63, Yellow, 30))
            SetPage(Page.Play);
        if (Button("HOW TO PLAY", x + 40, y + 250, 400, 63, Mint))
        {
            previous = page;
            SetPage(Page.Help);
        }
        if (Button("ROUTE", x + 40, y + 330, 190, 63, White))
        {
            selected = r.stage;
            back = page;
            SetPage(Page.Atlas);
        }
        if (Button("SETTINGS", x + 240, y + 330, 200, 63, White))
        {
            previous = page;
            SetPage(Page.Settings);
        }
        if (Button("SAVE & HOME", x + 40, y + 410, 400, 63, Mid))
            SetPage(Page.Title);
        Note("Kills  " + r.totalKills + "    /    Sold  " + r.totalSold + "    /    Blends  " + r.totalMix,
             x + 17, y + 500, 446, 45, 18, Blue, M);
    }
    void Help(float x, float y)
    {
        Sheet(x, y, "HOW TO PLAY", "80s DAY   +   12s LAST CALL");
        string[] head = { "01   HUNT", "02   LOAD", "03   SHIP", "04   BURST", "05   FLY" };
        string[] body = {
            (Mobile ? "Move left stick, drag right to look. Push all the way to sprint. Hold HIT"
                    : "WASD to move, mouse to look, Shift to sprint, Space to jump. Hold left click or F") +
                " to punch up close. Gold halos mark valuable kills.",
            (Mobile ? "Hold GRAB" : "Hold right click or E") +
                " near a fallen monster. Walk it to the striped rollers behind the press, or throw it with " +
                (Mobile ? "TOSS." : "Q.") + " Missed throws can be picked up again.",
            "Follow the belt. Grab the crate when a bottle lands, then walk or throw it into DISPATCH. Mixed " +
                "flavors pay double. Unfinished orders carry over.",
            "Chain kills and make a sale for a tip. At full charge, " + (Mobile ? "tap BURST" : "press R") +
                " to blast nearby enemies and speed up the line. No more deliveries after dark.",
            "Kill four in a shift to summon an ace, eight on later stops. Kill three aces on separate shifts " +
                "and fill the local order. Defeat the boss to fly onward."
        };
        for (int i = 0; i < 5; i++)
        {
            float b = y + 111 + i * 81;
            Txt(head[i], x + 40, b, 200, 76, 27, Blue, L);
            Note(body[i], x + 249, b, 775, 76, 19, Ink);
        }
        Note(Mobile ? "Tap II to pause and save."
                    : "P or Esc pauses. Hold Tab for live orders. Arrow keys also aim.",
             x + 41, y + 530, 695, 67, 19, Dim);
        if (Button("GOT IT", x + 783, y + 531, 249, 63, Yellow))
            CloseSheet();
    }
    void Settings(float x, float y)
    {
        Sheet(x, y, "SETTINGS", "LOCAL TO THIS DEVICE");
        string[] labels = { "Look sensitivity", "Field of view", "Camera motion", "Combined controls",
                            "On-screen tips",   "Battery saver", "Fruit gore" };
        string[] values = { sensitivity.ToString("0.0"),
                            fov.ToString(),
                            motion ? "On" : "Off",
                            simple ? "Hit and grab" : "Separate",
                            showGuide ? "On" : "Off",
                            eco ? "30 fps" : "60 fps",
                            gore == 2   ? "Full"
                            : gore == 1 ? "Light"
                                        : "Off" };
        for (int i = 0; i < labels.Length; i++)
        {
            float b = y + 108 + i * 59;
            Txt(labels[i], x + 44, b, 473, 53, 27, Ink, L);
            if (i < 2)
            {
                for (int j = -1; j <= 1; j += 2)
                    if (Button(j == 1 ? "+" : "-", x + 812 + j * 141, b, 79, 52, White))
                    {
                        if (i == 0)
                            sensitivity = Mathf.Clamp(sensitivity + .3f * j, .5f, 6);
                        else
                            fov = Mathf.Clamp(fov + 5 * j, 55, 90);
                    }
                Txt(values[i], x + 777, b, 146, 54, 26, Blue);
            }
            else if (Button(values[i], x + 670, b, 362, 52, Mint, 23))
            {
                if (i == 2)
                    motion = !motion;
                if (i == 3)
                    simple = !simple;
                if (i == 4)
                    showGuide = !showGuide;
                if (i == 5)
                    SetEco(!eco);
                if (i == 6)
                {
                    gore = (gore + 2) % 3;
                    effects.Clear();
                    ClearPulp();
                }
            }
        }
        Note(gore == 2   ? "Torn fruit, spray and lingering stains"
             : gore == 1 ? "A small splash of fruit juice"
                         : "No splashes or torn fruit",
             x + 44, y + 529, 689, 60, 19, Dim);
        if (Button("DONE", x + 782, y + 531, 249, 63, Yellow))
            CloseSheet();
    }
    void Ending(float x, float y)
    {
        Sheet(x, y, "THE SKY IS FIZZING!", r.stars + " / 18 STARS");
        Txt("Six crowns. One last toast.", x + 41, y + 129, 992, 74, 43, Blue);
        Note("Every tap from Tangerine Pier to Solar Summit is flowing. The festival can begin.", x + 94, y + 198,
             886, 68, 23, Ink, M);
        RectFill(x + 40, y + 295, 992, 148, Ink, 22);
        string[] names = { "SHIFTS", "KILLS", "SOLD", "BLENDS", "BEST CHAIN" };
        int[] v = { r.day, r.totalKills, r.totalSold, r.totalMix, r.record };
        for (int i = 0; i < 5; i++)
        {
            Txt(names[i], x + 43 + i * 197, y + 311, 195, 51, 21, Mint);
            Txt(Num(v[i]), x + 43 + i * 197, y + 353, 195, 68, 38, Yellow);
        }
        if (page == Page.Confirm)
        {
            Note("Replace this route? Keep your chain record and start with $" + r.stars * 15 + ".", x + 44,
                 y + 461, 983, 48, 20, Ink);
            if (Button("KEEP REPORT", x + 48, y + 530, 397, 65, White))
                SetPage(Page.Finale);
            if (Button("NEW SEASON", x + 549, y + 530, 482, 65, Poppy) && journal.Season())
            {
                r.onEvent = Respond;
                dirty = true;
                perk = 0;
                Begin();
            }
        }
        else
        {
            Note("Another season raises monster health and delivery goals up to three times the original.",
                 x + 43, y + 459, 981, 50, 19, Ink);
            if (Button("HOME", x + 48, y + 530, 226, 65, White))
                SetPage(Page.Title);
            if (Button("ROUTE", x + 289, y + 530, 224, 65, Mint))
            {
                back = page;
                selected = 5;
                SetPage(Page.Atlas);
            }
            if (Button("ANOTHER SEASON", x + 549, y + 530, 482, 65, Yellow))
                SetPage(Page.Confirm);
        }
    }
}
}

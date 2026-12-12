using UnityEngine;

namespace Fizzlift
{
public partial class Flight
{
    void Sheet(float x, float y, string name, string tag)
    {
        RectFill(x - 5, y - 5, 1084, 647, Deep, 12);
        RectFill(x, y, 1074, 632, Paper, 8);
        RectFill(x, y, 1074, 95, Ink, 6);
        RectFill(x, y + 86, 1074, 10, Ink);
        RectFill(x, y + 94, 1074, 4, Yellow);
        RectFill(x + 33, y + 18, 58, 58, Yellow, 6);
        var icon = page == Page.Atlas      ? Sign.Route
                   : page == Page.Board    ? Sign.List
                   : page == Page.Help     ? Sign.Book
                   : page == Page.Shop     ? Sign.Factory
                   : page == Page.Settings ? Sign.Adjust
                                           : Sign.Cup;
        Icon(icon, x + 44, y + 29, 36, Ink);
        Txt(name, x + 112, y + 7, 599, 77, 44, Frost, L);
        Txt(tag, x + 621, y + 15, 406, 63, 24, Cool, R, bold);
        RectFill(x + 36, y + 511, 1002, 2, Rule);
    }
    void Board(float x, float y)
    {
        Sheet(x, y, r.Complete ? "CLEAR FOR TAKEOFF" : "SHIFT " + r.day + "    /    REPORT",
              Run.Places[r.stage].ToUpperInvariant());
        string[] labels = { "KILLS", "SOLD", "BEST CHAIN", "EARNED" };
        string[] amounts = { Num(r.todayKills), Num(r.todaySold), "x" + r.todayBest, "$" + Num(r.todayCoins) };
        Sign[] symbols = { Sign.Kill, Sign.Bottle, Sign.Link, Sign.Coin };
        RectFill(x + 36, y + 117, 1002, 95, Ink, 6);
        for (int i = 0; i < 4; i++)
        {
            float a = x + 36 + i * 250;
            if (i == 3)
                RectFill(a, y + 117, 252, 95, Yellow, 5);
            else if (i > 0)
                RectFill(a, y + 134, 2, 61, LineColor);
            Icon(symbols[i], a + 18, y + 144, 39, i == 3 ? Ink : Cool);
            Txt(labels[i], a + 71, y + 126, 163, 27, 18, i == 3 ? Ink : Cool, L, bold);
            Txt(amounts[i], a + 70, y + 150, 180, 50, amounts[i].Length > 8 ? 28 : 36, i == 3 ? Ink : Frost, L);
        }
        Txt("FLIGHT ORDER", x + 43, y + 224, 236, 44, 27, Ink, L);
        RectFill(x + 527, y + 233, 2, 207, Rule);
        string[] terms = { "Sodas shipped", "Local kills", r.stage == 0 ? "Single flavor" : "Blends",
                           "Aces slain", Run.Kings[r.stage] };
        int[] actual = { r.shipped, r.featured, r.mixed, r.stamps, r.crowned ? 1 : 0 };
        int[] need = { r.Order, r.Hunt, r.Mix, 3, 1 };
        for (int i = 0; i < 5; i++)
        {
            float b = y + 267 + i * 36;
            Note(terms[i], x + 45, b, 181, 32, 20, Ink);
            Meter(x + 235, b + 9, 159, 15, need[i] == 0 ? 1 : actual[i] / (float)need[i], Mint);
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
        Note(hint, x + 556, y + 223, 470, 91, 20, Ink);
        Txt("NEXT SHIFT PERK", x + 556, y + 320, 425, 36, 22, Blue, L);
        for (int i = 0; i < 3; i++)
        {
            float a = x + 555 + i * 162;
            if (Button(Run.Perks[i], a, y + 363, 152, 50, perk == i ? Blue : White, 19))
                perk = i;
            Note(Run.PerkText[i], a, y + 419, 152, 27, 17, Ink, M);
        }
        string bonus = r.Bonus && r.todaySold > 0
                           ? "Chain tip earned    +$" + Num(r.Gift)
                           : "Chain " + r.BonusGoal + " kills and ship for a $" + Num(r.Gift) + " tip";
        RectFill(x + 37, y + 457, 1000, 44, C("D7E5D9"), 5);
        Icon(Sign.Star, x + 49, y + 467, 23, Blue);
        Note(bonus + "      /      " + r.Queued + " cores queued      /      $" + Num(r.score) + " to spend",
             x + 84, y + 457, 944, 44, 19, Blue);
        if (ActionButton(Sign.Factory, "UPGRADES", x + 37, y + 530, 235, 65, Mint, 26))
        {
            back = page;
            SetPage(Page.Shop);
        }
        if (ActionButton(Sign.Route, "ROUTE", x + 284, y + 530, 155, 65, White, 24))
        {
            back = page;
            selected = r.stage;
            SetPage(Page.Atlas);
        }
        if (ActionButton(Sign.Home, "HOME", x + 451, y + 530, 142, 65, White, 24))
            SetPage(Page.Title);
        if (ActionButton(Sign.Play,
                         r.Complete ? r.stage == 5 ? "LIGHT THE FESTIVAL" : "FLY TO NEXT STOP"
                                    : "START SHIFT " + (r.day + 1),
                         x + 608, y + 530, 428, 65, Yellow, 27, true))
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
        Sheet(x, y, factoryShop ? "FACTORY & GEAR" : "HUNT & BOTTLE", "WORKSHOP    /    $" + Num(r.score));
        for (int slot = 0; slot < 8; slot++)
        {
            int i = slot + (factoryShop ? 8 : 0);
            float a = x + 32 + (slot % 2) * 511, b = y + 115 + slot / 2 * 98;
            bool max = r.rank[i] >= Run.Caps[i], locked = r.Need(i) > r.stage,
                 can = !max && !locked && r.score >= r.Cost(i);
            RectFill(a, b + 2, 496, 88, Rule, 5);
            RectFill(a, b, 496, 88, locked ? C("E1DED2") : White, 5);
            var tile = locked ? Dim : can ? Blue : Ink;
            RectFill(a + 11, b + 11, 65, 66, tile, 5);
            Icon((Sign)i, a + 24, b + 18, 39, can ? Yellow : locked ? Paper : Cool);
            Rail(a + 15, b + 64, 57, r.rank[i], Run.Caps[i], Yellow, Steel);
            Txt(Run.Gear[i], a + 91, b + 8, 192, 36, 25, Ink, L);
            Txt(r.rank[i] + " / " + Run.Caps[i], a + 252, b + 9, 74, 34, 17, Blue, R, bold);
            Note(max ? "Fully upgraded" : Gain(i), a + 92, b + 40, 244, 36, 19, Dim);
            float left = a + 341;
            if (max || locked)
            {
                RectFill(left, b + 15, 142, 58, max ? Cool : Rule, 5);
                Icon(max ? Sign.Done : Sign.Lock, left + 13, b + 33, 22, max ? Blue : Dim);
                Txt(max ? "MAX" : "STOP " + (r.Need(i) + 1), left + 38, b + 14, 93, 58, 21, max ? Blue : Dim);
            }
            else if (can)
            {
                if (Button("$" + Num(r.Cost(i)), left, b + 14, 142, 58, Yellow, 24) && journal.Buy(i))
                {
                    dirty = true;
                    Save();
                }
            }
            else
            {
                RectFill(left, b + 13, 142, 62, Paper, 5);
                Txt("$" + Num(r.Cost(i)), left, b + 14, 142, 32, 22, Ink);
                Txt("$" + Num(r.Cost(i) - r.score) + " short", left, b + 43, 142, 25, 16, Dim, M, bold);
            }
        }
        if (ActionButton(Sign.Glove, "HUNT & BOTTLE", x + 36, y + 531, 309, 63, factoryShop ? White : Dusk, 23))
            factoryShop = false;
        if (ActionButton(Sign.Factory, "FACTORY & GEAR", x + 358, y + 531, 322, 63, factoryShop ? Dusk : White,
                         23))
            factoryShop = true;
        if (ActionButton(Sign.Back, "BACK", x + 848, y + 531, 189, 63, Yellow))
            SetPage(back);
    }
    void Atlas(float x, float y)
    {
        Sheet(x, y, "SKY ROUTE",
              r.won ? "ALL STOPS CLEARED" : "CURRENT STOP    /    0" + (r.stage + 1) + "   OF   06");
        float first = y + 120;
        RectFill(x + 62, first + 28, 3, 320, Rule);
        RectFill(x + 62, first + 28, 3, 64 * r.stage, Blue);
        for (int i = 0; i < 6; i++)
        {
            float b = first + 64 * i;
            bool cleared = r.logStars[i] > 0, here = i == r.stage && !r.won, pick = i == selected;
            RectFill(x + 46, b + 11, 34, 34, here ? Yellow : cleared ? Blue : Rule, 17);
            if (cleared)
                Icon(Sign.Done, x + 52, b + 17, 22, Frost);
            else if (here)
                Icon(Sign.Route, x + 51, b + 16, 24, Ink);
            else
                Icon(Sign.Lock, x + 53, b + 18, 20, Dim);
            var rect = new Rect(x + 93, b, 340, 55);
            bool hover = !Mobile && rect.Contains(Event.current.mousePosition);
            RectFill(rect.x, b, rect.width, 55, pick ? Ink : hover ? White : here ? Warm : Paper, 5);
            Txt("0" + (i + 1), x + 105, b, 41, 54, 20, pick ? Cool : Blue, M, bold);
            Txt(Run.Places[i], x + 157, b, 232, 54, 25, pick ? Paper : Ink, L);
            if (pick || hover)
                Icon(Sign.Next, x + 395, b + 16, 23, pick ? Yellow : Ink);
            if (GUI.Button(rect, GUIContent.none, GUIStyle.none))
                selected = i;
        }
        int k = selected;
        float a = x + 457;
        RectFill(a, first, 582, 376, Ink, 7);
        RectFill(a + 25, first + 25, 56, 6, FruitColors[k]);
        Txt(Run.Places[k].ToUpperInvariant(), a + 23, first + 33, 543, 65, 41, Frost, L);
        PrintFruit(k, a + 291, first + 65, 283);
        Txt(Run.Fruit[k].ToUpperInvariant() + "   +   " + Run.WildCount(k) + " NEW ARRIVALS", a + 26, first + 108,
            268, 27, 17, Cool, L, bold);
        Txt("Local kills    /    " + Num(r.kills[k]), a + 26, first + 130, 289, 38, 23, Frost, L);
        Txt("BOSS", a + 26, first + 175, 240, 28, 17, Cool, L, bold);
        Txt(Run.Kings[k], a + 26, first + 197, 277, 37, 23, Frost, L);
        for (int n = 0; n < 3; n++)
            Icon(Sign.Star, a + 25 + n * 31, first + 250, 25, n < r.logStars[k] ? Yellow : Steel);
        Txt(r.logStars[k] > 0 ? "CLEARED"
            : k == r.stage    ? "YOU ARE HERE"
                              : "CLEAR STOP " + k,
            a + 129, first + 244, 176, 38, 19, Yellow, L);
        RectFill(a + 25, first + 292, 532, 1, LineColor);
        Note(Run.Notes[k], a + 26, first + 296, 528, 73, 18, Paper);
        Note("Finish in 6 shifts for three stars or 9 shifts for two.", x + 42, y + 531, 726, 65, 20, Dim);
        if (ActionButton(Sign.Back, "BACK", x + 848, y + 531, 189, 63, Yellow))
            SetPage(back);
    }
    void Pause(float x, float y)
    {
        x += 107;
        y += 49;
        Card(x, y, 860, 529, Ink, 9, 7);
        Icon(Sign.Pause, x + 25, y + 23, 46, Yellow);
        Txt("PAUSED", x + 85, y + 9, 429, 73, 46, Frost, L);
        Txt("SHIFT  " + r.day + "    /    " + Run.Places[r.stage].ToUpperInvariant(), x + 345, y + 19, 476, 47,
            21, Mint, R, bold);
        RectFill(x + 31, y + 88, 798, 2, LineColor);
        if (ActionButton(Sign.Play, "RESUME", x + 32, y + 120, 413, 71, Yellow, 29, true))
            SetPage(Page.Play);
        if (ActionButton(Sign.Book, "HOW TO PLAY", x + 32, y + 207, 413, 62, Paper, 23, true))
        {
            previous = page;
            SetPage(Page.Help);
        }
        if (ActionButton(Sign.Route, "ROUTE", x + 32, y + 285, 185, 62, Mid))
        {
            selected = r.stage;
            back = page;
            SetPage(Page.Atlas);
        }
        if (ActionButton(Sign.Adjust, "SETTINGS", x + 230, y + 285, 215, 62, Mid))
        {
            previous = page;
            SetPage(Page.Settings);
        }
        if (ActionButton(Sign.Home, "SAVE & HOME", x + 32, y + 363, 413, 62, Mid))
            SetPage(Page.Title);
        RectFill(x + 472, y + 113, 358, 306, Dusk, 8);
        OrderCard(x + 490, y + 131);
        RectFill(x + 31, y + 454, 798, 2, LineColor);
        Txt("CAREER", x + 34, y + 464, 168, 50, 19, Mint, L, bold);
        Txt("Kills   " + Num(r.totalKills) + "      /      Sold   " + Num(r.totalSold) +
                "      /      Blends   " + Num(r.totalMix),
            x + 154, y + 464, 670, 50, 21, Paper, R, bold);
    }
    void Help(float x, float y)
    {
        Sheet(x, y, "HOW TO PLAY", ((r.ShiftLength - Run.LastCall) / Run.Hz) + "s DAY    /    12s LAST CALL");
        string[] head = { "HUNT", "LOAD", "SHIP", "BURST", "FLY" };
        Sign[] icons = { Sign.Glove, Sign.Load, Sign.Case, Sign.Bolt, Sign.Route };
        string[] body = {
            Mobile ? "Move with the left stick. Push to its edge to sprint. Drag on the right to aim. Hold HIT " +
                         "at close range."
                   : "Move with WASD and aim with the mouse. Shift sprints and Space jumps. Get close and hold " +
                         "left click or F to punch.",
            (Mobile ? "Hold GRAB" : "Hold E or right click") +
                " beside a kill. Carry it to the striped rollers behind the press or throw it with " +
                (Mobile ? "TOSS" : "Q") + ". You can pick up a missed throw.",
            "Follow the belt. Grab the crate when a bottle lands. Walk or throw it into Dispatch. Alternate " +
                "flavors in a press for double pay.",
            "Chain kills and ship a crate for a tip. When the yellow bar fills, " +
                (Mobile ? "tap BURST" : "press R") + " to hit nearby enemies and speed up the line.",
            "Kill " + r.AceThreshold +
                (" in one shift to call an ace. Beat three aces on separate shifts and fill the order. Defeat " +
                 "the boss to fly to the next stop.")
        };
        for (int i = 0; i < 5; i++)
        {
            float b = y + 110 + i * 80;
            RectFill(x + 38, b + 10, 54, 54, Ink, 6);
            Icon(icons[i], x + 49, b + 21, 32, i % 2 == 0 ? Yellow : Mint);
            Txt(head[i], x + 111, b, 105, 73, 27, Ink, L);
            Note(body[i], x + 226, b, 805, 74, 21, Ink);
            if (i < 4)
                RectFill(x + 226, b + 75, 805, 1, Rule);
        }
        Note(Mobile ? "Tap the cash counter for orders. Tap pause to save."
                    : "Hold Tab for orders. P or Esc pauses and saves. The arrow keys also aim.",
             x + 41, y + 530, 706, 67, 19, Dim);
        if (ActionButton(Sign.Done, "GOT IT", x + 823, y + 531, 212, 63, Yellow))
            CloseSheet();
    }
    int Choose(float x, float y, int current, string first, string second, string third = null)
    {
        int count = third == null ? 2 : 3;
        float dx = 408f / count;
        for (int i = 0; i < count; i++)
            if (Button(i == 0   ? first
                       : i == 1 ? second
                                : third,
                       x + i * dx, y, dx - 7, 46, current == i ? Blue : White, 21))
                current = i;
        return current;
    }
    void Settings(float x, float y)
    {
        Sheet(x, y, "SETTINGS", "THIS DEVICE");
        string[] labels = { "Look sensitivity", "Field of view", "Camera motion", "Controls",
                            "On-screen tips",   "Frame rate",    "Fruit gore" };
        string[] desc = { "Turning speed",
                          "Width of the view",
                          "Camera shake and visor drops",
                          "Combine attack and pickup",
                          "Hints and pickup directions",
                          "30 fps saves battery",
                          "Spray, torn shells and surface stains" };
        for (int i = 0; i < labels.Length; i++)
        {
            float b = y + 110 + i * 57;
            float a = x + 637;
            Txt(labels[i], x + 42, b, 225, 48, 24, Ink, L);
            Note(desc[i], x + 265, b, 360, 48, 18, Dim);
            if (i < 2)
            {
                float value = i == 0 ? sensitivity : fov;
                float low = i == 0 ? .5f : 55, high = i == 0 ? 6 : 90;
                for (int j = -1; j <= 1; j += 2)
                {
                    bool enabled = j == 1 ? value < high : value > low;
                    if (Button(j == 1 ? "+" : "-", a + (j == 1 ? 319 : 0), b, 82, 46, enabled ? White : Rule, 24,
                               enabled))
                    {
                        if (i == 0)
                            sensitivity = Mathf.Clamp(sensitivity + .3f * j, low, high);
                        else
                            fov = Mathf.Clamp(fov + 5 * j, low, high);
                    }
                }
                Txt(i == 0 ? sensitivity.ToString("0.0") : fov + "°", a + 102, b - 3, 199, 39, 24, Blue);
                RectFill(a + 115, b + 37, 171, 5, Rule, 2);
                RectFill(a + 115, b + 37, 171 * Mathf.InverseLerp(low, high, value), 5, Blue, 2);
            }
            else if (i == 2)
                motion = Choose(a, b, motion ? 1 : 0, "Off", "On") == 1;
            else if (i == 3)
                simple = Choose(a, b, simple ? 1 : 0, "Separate", "Hit + grab") == 1;
            else if (i == 4)
                showGuide = Choose(a, b, showGuide ? 1 : 0, "Off", "On") == 1;
            else if (i == 5)
            {
                bool limit = Choose(a, b, eco ? 0 : 1, "30 fps", "60 fps") == 0;
                if (limit != eco)
                    SetEco(limit);
            }
            else
            {
                int level = Choose(a, b, gore, "Off", "Light", "Full");
                if (level != gore)
                {
                    gore = level;
                    effects.Clear();
                    ClearPulp();
                }
            }
        }
        Icon(Sign.Flash, x + 41, y + 549, 27, Blue);
        Note(gore == 2   ? "Full gore leaves stains on your gear and the rollers."
             : gore == 1 ? "Light gore keeps a small splash of fruit juice."
                         : "Gore off keeps the fruit intact.",
             x + 81, y + 529, 713, 60, 19, Dim);
        if (ActionButton(Sign.Done, "DONE", x + 824, y + 531, 214, 63, Yellow))
            CloseSheet();
    }
    void Ending(float x, float y)
    {
        Sheet(x, y, page == Page.Confirm ? "START A NEW SEASON?" : "SIX CROWNS. ONE TOAST.",
              r.stars + " / 18 STARS");
        RectFill(x + 36, y + 119, 1001, 193, Dusk, 6);
        for (int i = 0; i < 6; i++)
        {
            float a = x + 46 + i * 165;
            PrintFruit(i, a + 3, y + 121, 148);
            for (int j = 0; j < 3; j++)
                Icon(Sign.Star, a + 36 + 29 * j, y + 268, 24, j < r.logStars[i] ? Yellow : Steel);
        }
        RectFill(x + 36, y + 324, 1001, 112, Ink, 6);
        string[] names = { "SHIFTS", "KILLS", "SOLD", "BLENDS", "BEST CHAIN" };
        int[] v = { r.day, r.totalKills, r.totalSold, r.totalMix, r.record };
        for (int i = 0; i < 5; i++)
        {
            Txt(names[i], x + 43 + i * 197, y + 329, 195, 39, 19, Mint);
            Txt(Num(v[i]), x + 43 + i * 197, y + 361, 195, 62, 35, Yellow);
        }
        if (page == Page.Confirm)
        {
            Note("This replaces your route and upgrades. You keep your best chain and start with $" +
                     r.stars * 15 + ".",
                 x + 44, y + 449, 983, 48, 20, Ink);
            if (ActionButton(Sign.Back, "KEEP REPORT", x + 48, y + 530, 397, 65, White))
                SetPage(Page.Finale);
            if (ActionButton(Sign.Turn, "REPLACE ROUTE", x + 549, y + 530, 482, 65, Poppy) && journal.Season())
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
                 x + 43, y + 449, 981, 50, 19, Ink);
            if (ActionButton(Sign.Home, "HOME", x + 48, y + 530, 226, 65, White))
                SetPage(Page.Title);
            if (ActionButton(Sign.Route, "ROUTE", x + 289, y + 530, 224, 65, Mint))
            {
                back = page;
                selected = 5;
                SetPage(Page.Atlas);
            }
            if (ActionButton(Sign.Turn, "ANOTHER SEASON", x + 549, y + 530, 482, 65, Yellow))
                SetPage(Page.Confirm);
        }
    }
}
}

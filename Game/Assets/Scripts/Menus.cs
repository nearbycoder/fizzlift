using UnityEngine;

namespace Fizzlift
{
public partial class Flight
{
    void Sheet(float x, float y, string name, string tag)
    {
        Card(x - 4, y - 4, 1082, 641, Deep, 12, 8);
        RectFill(x, y, 1074, 632, Paper, 8);
        RectFill(x, y, 1074, 95, Ink, 6);
        RectFill(x, y + 86, 1074, 10, Ink);
        int station = page == Page.Atlas ? selected : r.stage;
        Panorama(station, x + 533, y, 540, 95, .89f);
        GUI.DrawTexture(new Rect(x + 533, y, 380, 95), titleFade);
        RectFill(x, y + 94, 1074, 4, Yellow);
        RectFill(x + 31, y + 18, 59, 58, Yellow, 29);
        RectFill(x + 35, y + 22, 51, 50, Ink, 25);
        var icon = page == Page.Atlas      ? Sign.Route
                   : page == Page.Board    ? Sign.List
                   : page == Page.Help     ? Sign.Book
                   : page == Page.Shop     ? Sign.Factory
                   : page == Page.Settings ? Sign.Adjust
                                           : Sign.Cup;
        Icon(icon, x + 44, y + 30, 33, Yellow);
        Txt(name, x + 112, y + 8, 608, 76, 43, Frost, L);
        float tw = Mathf.Clamp(tag.Length * 11.3f + 56, 196, 416);
        Card(x + 1046 - tw, y + 28, tw, 41, Ink, 4);
        RectFill(x + 1054 - tw, y + 38, 3, 21, Yellow);
        Txt(tag, x + 1063 - tw, y + 27, tw - 24, 42, 21, Paper, M, bold);
        // Perforation on the detachable stub.
        for (int j = 0; j < 68; j++)
            RectFill(x + 36 + j * 14.79f, y + 511, 8, 2, Rule);
        for (int j = 0; j < 2; j++)
            RectFill(x - 9 + j * 1074, y + 503, 18, 18, Deep, 9);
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
        int filled = (r.shipped >= r.Order ? 1 : 0) + (r.featured >= r.Hunt ? 1 : 0) + (r.stamps == 3 ? 1 : 0) +
                     (r.crowned ? 1 : 0) + (r.Mix > 0 && r.mixed >= r.Mix ? 1 : 0);
        Txt(filled + " / " + (r.Mix == 0 ? 4 : 5) + "   COMPLETE", x + 287, y + 222, 220, 46, 18, Blue, R, bold);
        RectFill(x + 527, y + 233, 2, 207, Rule);
        string[] terms = { "Sodas shipped", "Local kills", r.stage == 0 ? "Single flavor" : "Blends",
                           "Aces slain", Run.Kings[r.stage] };
        int[] actual = { r.shipped, r.featured, r.mixed, r.stamps, r.crowned ? 1 : 0 };
        int[] need = { r.Order, r.Hunt, r.Mix, 3, 1 };
        for (int i = 0; i < 5; i++)
        {
            float b = y + 267 + i * 36;
            bool met = actual[i] >= need[i];
            Sign id = i == 0   ? Sign.Bottle
                      : i == 1 ? Sign.Kill
                      : i == 2 ? Sign.Flask
                      : i == 3 ? Sign.Target
                               : Sign.Crown;
            Icon(met && need[i] > 0 ? Sign.Done : id, x + 44, b + 5, 22, met ? Blue : Dim);
            Txt(terms[i], x + 75, b, 173, 32, 19, Ink, L, bold);
            float pct = need[i] == 0 ? 0 : Mathf.Clamp01(actual[i] / (float)need[i]);
            if (i == 3)
                Rail(x + 248, b + 11, 133, actual[i], 3, Blue, Rule, 10);
            else
            {
                RectFill(x + 248, b + 11, 133, 10, Rule, 4);
                RectFill(x + 248, b + 11, 133 * pct, 10, met ? Blue : Poppy, 4);
            }
            Txt(need[i] == 0 ? "N/A"
                : met        ? "DONE"
                : i == 4     ? r.Qualified ? "HUNT" : "LOCKED"
                             : Num(actual[i]) + " / " + Num(need[i]),
                x + 384, b, 123, 32, need[i] >= 10000 ? 16 : 18, met ? Blue : Dim, R);
        }
        string hint =
            r.Complete        ? "Crown secured. Take your coins to the next stop or upgrade here."
            : r.Qualified     ? "The boss has landed. Break its shield by hunting the reinforcements."
            : r.stamps < 3    ? "Kill " + r.AceThreshold + " in one shift to call the " + Run.Aces[r.AceKind] +
                                    " ace. Earn one stamp per shift."
            : r.mixed < r.Mix ? "Change flavors in a press to earn double pay and finish your blend target."
            : r.shipped < r.Order
                ? "Ship " + Num(r.Order - r.shipped) +
                      " more bottles. Follow the belt and carry the case to Dispatch."
                : "Hunt " + Num(r.Hunt - r.featured) + " more local fruit to call " + Run.Kings[r.stage] + ".";
        if (r.Complete || r.Qualified)
            PrintFruit(r.stage, x + 542, y + 219, 93, 3);
        else if (r.stamps < 3)
            PrintFruit(r.stage, x + 549, y + 219, 87, 1);
        else
            PrintProp("basket", x + 549, y + 219, 87);
        Note(hint, x + 646, y + 217, 387, 97, 19, Ink);
        Txt("NEXT SHIFT PERK", x + 551, y + 313, 354, 33, 21, Blue, L);
        for (int i = 0; i < 3; i++)
        {
            float a = x + 550 + 164 * i;
            bool chosen = perk == i;
            var rect = new Rect(a, y + 350, 156, 93);
            bool over = rect.Contains(Event.current.mousePosition) && !Mobile;
            Card(a, rect.y, 156, 93, chosen ? Blue : over ? C("F7F4E4") : White, 6, 2);
            Icon(i == 0   ? Sign.Coin
                 : i == 1 ? Sign.Kill
                          : Sign.Factory,
                 a + 13, rect.y + 9, 23, chosen ? Yellow : Blue);
            if (chosen)
                Icon(Sign.Done, a + 122, rect.y + 9, 24, Cool);
            Txt(Run.Perks[i], a + 12, rect.y + 32, 142, 29, 21, chosen ? Frost : Ink, L);
            Txt(Run.PerkText[i], a + 12, rect.y + 60, 142, 26, 17, chosen ? Cool : Dim, L, bold);
            if (GUI.Button(rect, GUIContent.none, GUIStyle.none))
                perk = i;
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
    int purchased = -1;
    float purchaseTime;
    int Available(int first)
    {
        int count = 0;
        for (int i = first; i < first + 8; i++)
            if (r.rank[i] < Run.Caps[i] && r.Need(i) <= r.stage && r.Cost(i) <= r.score)
                count++;
        return count;
    }
    string CurrentGain(int i)
    {
        switch (i)
        {
        case 0:
            return r.Power + " damage";
        case 1:
            return r.rank[i] + " extra foes";
        case 2:
            return (r.Reach * .01f).ToString("0.0") + " m pull range";
        case 3:
            return "Carry " + r.Capacity + " kills";
        case 4:
            return (6 + 4 * r.rank[4] + r.rank[4] * r.rank[4] / 2) * 5 + " per minute";
        case 5:
            return r.Multi + " bottles per kill";
        case 6:
            return (r.Speed * .2f).ToString("0.0") + " m/s";
        case 7:
            return r.rank[i] * 12 + " cores per minute";
        case 8:
            return "Automatic delivery";
        case 9:
            return r.Presses + " production lines";
        case 10:
            return ((r.ShiftLength - Run.LastCall) / Run.Hz) + "s daylight";
        case 11:
            return "All chutes active";
        case 12:
            return (r.MaxStamina * .05f).ToString("0.0") + "s sprint";
        case 13:
            return "Full throwing range";
        case 14:
            return r.CaseSize + " per crate";
        default:
            return "18 m range";
        }
    }
    void Shop(float x, float y)
    {
        bool recent = purchased >= 0 && Time.unscaledTime - purchaseTime < 1.35f;
        Sheet(x, y,
              recent ? Run.Gear[purchased].ToUpperInvariant() + "   /   RANK " + r.rank[purchased]
                     : (factoryShop ? "FACTORY & GEAR" : "HUNT & BOTTLE"),
              "WORKSHOP    /    $" + Num(r.score));
        for (int slot = 0; slot < 8; slot++)
        {
            int i = slot + (factoryShop ? 8 : 0);
            float a = x + 32 + (slot % 2) * 511, b = y + 115 + slot / 2 * 98;
            bool max = r.rank[i] >= Run.Caps[i], locked = r.Need(i) > r.stage,
                 can = !max && !locked && r.score >= r.Cost(i);
            bool bought = recent && i == purchased;
            RectFill(a, b + 2, 496, 88, can ? C("C9984F") : Rule, 5);
            RectFill(a, b, 496, 88, bought ? C("DAEBE2") : locked ? C("E1DED2") : can ? C("FFF3CB") : White, 5);
            var tile = locked ? Dim : can ? Blue : Ink;
            RectFill(a + 11, b + 11, 65, 66, tile, 5);
            Icon((Sign)i, a + 24, b + 18, 39, can ? Yellow : locked ? Paper : Cool);
            Rail(a + 15, b + 64, 57, r.rank[i], Run.Caps[i], Yellow, Steel);
            Txt(Run.Gear[i], a + 91, b + 8, 192, 36, 25, Ink, L);
            Txt(r.rank[i] + " / " + Run.Caps[i], a + 252, b + 9, 74, 34, 17, Blue, R, bold);
            Note(max ? CurrentGain(i) : Gain(i), a + 92, b + 40, 244, 36, 19, Dim);
            float left = a + 341;
            if (max || locked)
            {
                RectFill(left, b + 15, 142, 58, max ? Cool : Rule, 5);
                Icon(max ? Sign.Done : Sign.Lock, left + 13, b + 33, 22, max ? Blue : Dim);
                Txt(max ? "MAX" : "STOP " + (r.Need(i) + 1), left + 38, b + 14, 93, 58, 21, max ? Blue : Dim);
            }
            else if (can)
            {
                if (ActionButton(Sign.Coin, Num(r.Cost(i)), left, b + 14, 142, 58, Yellow,
                                 r.Cost(i) > 999999 ? 18 : 22) &&
                    journal.Buy(i))
                {
                    purchased = i;
                    purchaseTime = Time.unscaledTime;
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
        for (int i = 0; i < 2; i++)
        {
            int count = Available(8 * i);
            float end = x + (i == 0 ? 302 : 636);
            if (count > 0)
            {
                RectFill(end, y + 546, 31, 31, Yellow, 16);
                Txt(count.ToString(), end, y + 544, 31, 33, 19, Ink);
            }
        }
        Txt((Available(0) + Available(8)) + " AVAILABLE", x + 689, y + 535, 149, 56, 18, Dim, M, bold);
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
        RectFill(a, first, 582, 376, Ink, 6);
        Panorama(k, a + 3, first + 3, 576, 167);
        GUI.DrawTexture(new Rect(a + 3, first + 3, 530, 167), titleFade);
        Txt("STOP   0" + (k + 1), a + 23, first + 15, 230, 32, 19, Warm, L, bold);
        Txt(Run.Places[k].ToUpperInvariant(), a + 22, first + 45, 466, 59, 39, Frost, L);
        for (int n = 0; n < 3; n++)
            Icon(Sign.Star, a + 26 + n * 34, first + 119, 28, n < r.logStars[k] ? Yellow : Steel);
        Txt(r.logStars[k] > 0 ? "CLEARED"
            : k == r.stage    ? "YOU ARE HERE"
                              : "CLEAR STOP " + k,
            a + 142, first + 111, 205, 45, 20, Paper, L);
        PrintFruit(k, a + 374, first + 3, 181, 3);
        Txt("BOSS", a + 25, first + 179, 173, 27, 16, Mint, L, bold);
        Txt(Run.Kings[k], a + 25, first + 205, 264, 38, 25, Frost, L);
        RectFill(a + 272, first + 188, 2, 47, LineColor);
        Txt("LOCAL KILLS", a + 297, first + 179, 142, 27, 16, Mint, L, bold);
        Txt(Num(r.kills[k]), a + 297, first + 205, 136, 38, 25, Frost, L);
        Txt("LOGGED", a + 452, first + 179, 118, 27, 16, Mint, L, bold);
        int found = 0, forms = 4 + Run.WildCount(k);
        for (int n = 0; n < forms; n++)
            if (r.formKills[k, n] > 0)
                found++;
        Txt(found + " / " + forms, a + 452, first + 205, 117, 38, 25, Paper, L);
        RectFill(a + 24, first + 250, 534, 1, LineColor);
        Note(Run.Notes[k], a + 26, first + 255, 530, 73, 18, Paper);
        for (int i = 0; i < forms; i++)
            RectFill(a + 27 + 65 * i, first + 349, 54, 6, r.formKills[k, i] > 0 ? Yellow : LineColor, 3);
        Note("Three stars in 6 shifts. Two stars in 9 shifts.", x + 39, y + 531, 454, 65, 20, Dim);
        if (ActionButton(Sign.Book, "FIELD GUIDE", x + 538, y + 531, 290, 63, Dusk, 24))
            OpenGuide(k);
        if (ActionButton(Sign.Back, "BACK", x + 848, y + 531, 189, 63, Yellow))
            SetPage(back);
    }
    void Pause(float x, float y)
    {
        x += 107;
        y += 49;
        Card(x, y, 860, 529, Ink, 9, 7);
        Panorama(r.stage, x + 319, y + 1, 538, 87, .69f);
        GUI.DrawTexture(new Rect(x + 319, y + 1, 513, 87), titleFade);
        RectFill(x + 449, y + 24, 380, 43, Shade, 4);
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
        if (ActionButton(Sign.Book, "GUIDE", x + 32, y + 363, 185, 62, Mid))
            OpenGuide(r.stage);
        if (ActionButton(Sign.Home, "SAVE & HOME", x + 230, y + 363, 215, 62, Mid, 20))
            SetPage(Page.Title);
        RectFill(x + 472, y + 113, 358, 316, Dusk, 8);
        OrderCard(x + 490, y + 131);
        RectFill(x + 31, y + 454, 798, 2, LineColor);
        Txt("CAREER", x + 34, y + 464, 168, 50, 19, Mint, L, bold);
        Txt("Kills   " + Num(r.totalKills) + "      /      Sold   " + Num(r.totalSold) +
                "      /      Blends   " + Num(r.totalMix),
            x + 154, y + 464, 670, 50, 21, Paper, R, bold);
    }
    int lesson;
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
            float b = y + 118 + i * 78;
            bool active = lesson == i;
            if (Button("", x + 36, b, 257, 68, active ? Blue : White))
                lesson = i;
            Icon(icons[i], x + 54, b + 17, 35, active ? Warm : Blue);
            Txt("0" + (i + 1) + "   /   " + head[i], x + 104, b, 147, 66, 24, active ? Frost : Ink, L);
            if (active)
                Icon(Sign.Next, x + 250, b + 22, 24, Frost);
        }
        float a = x + 316;
        RectFill(a, y + 118, 722, 380, Ink, 6);
        Panorama(r.stage, a, y + 118, 722, 192, .72f);
        GUI.DrawTexture(new Rect(a, y + 118, 395, 192), titleFade);
        string[] titles = { "Close the gap", "Feed the press", "Cash out", "Clear the floor", "Earn a crown" };
        Txt("LESSON   0" + (lesson + 1) + "   /   05", a + 28, y + 159, 268, 36, 20, Warm, L, bold);
        Txt(titles[lesson].ToUpperInvariant(), a + 27, y + 190, 410, 66, 43, Frost, L);
        if (lesson == 0 || lesson == 4)
            PrintFruit(r.stage, a + 479, y + 118, 194, lesson == 4 ? 3 : 0);
        else if (lesson < 3)
            PrintProp(lesson == 1 ? "hatch" : "basket", a + 462, y + 116, 196);
        else
        {
            RectFill(a + 504, y + 147, 132, 132, Yellow, 66);
            Icon(Sign.Bolt, a + 520, y + 163, 100, Ink);
        }
        RectFill(a, y + 306, 722, 4, Yellow);
        Note(body[lesson], a + 29, y + 319, 666, 107, 23, Frost);
        Rail(a + 29, y + 454, 438, lesson + 1, 5, Mint, LineColor, 6);
        if (ActionButton(Sign.Next, lesson < 4 ? "NEXT" : "REPLAY", a + 514, y + 429, 182, 53, Mint, 21))
            lesson = (lesson + 1) % 5;
        Note(Mobile ? "Tap the cash counter for orders. Tap pause to save."
                    : "Hold Tab for orders. P or Esc pauses and saves. The arrow keys also aim.",
             x + 41, y + 530, 706, 67, 19, Dim);
        if (ActionButton(Sign.Done, "GOT IT", x + 823, y + 531, 212, 63, Yellow))
            CloseSheet();
    }
    float DragSetting(Rect area, float value, float low, float high, float steps)
    {
        int id = GUIUtility.GetControlID(FocusType.Passive, area);
        Event e = Event.current;
        if (e.type == EventType.MouseDown && e.button == 0 && area.Contains(e.mousePosition))
            GUIUtility.hotControl = id;
        if (GUIUtility.hotControl == id &&
            (e.type == EventType.MouseDown || e.type == EventType.MouseDrag || e.type == EventType.MouseUp))
        {
            float t = Mathf.InverseLerp(area.x + 11, area.xMax - 11, e.mousePosition.x);
            value = Mathf.Round(Mathf.Lerp(low, high, t) * steps) / steps;
            if (e.type == EventType.MouseUp)
                GUIUtility.hotControl = 0;
            e.Use();
        }
        return value;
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
        Sign[] symbols = { Sign.Turn, Sign.Target, Sign.Flash, Sign.Glove, Sign.Book, Sign.Watch, Sign.Kill };
        for (int i = 0; i < labels.Length; i++)
        {
            float b = y + 110 + i * 57;
            float a = x + 637;
            if (i > 0)
                RectFill(x + 41, b - 6, 560, 1, Rule);
            Icon(symbols[i], x + 41, b + 9, 28, Blue);
            Txt(labels[i], x + 85, b, 200, 48, 23, Ink, L);
            Note(desc[i], x + 295, b, 323, 48, 18, Dim);
            if (i < 2)
            {
                float value = i == 0 ? sensitivity : fov;
                float low = i == 0 ? .5f : 55, high = i == 0 ? 6 : 90;
                value = DragSetting(new Rect(a + 104, b, 193, 48), value, low, high, i == 0 ? 10 : 1);
                if (i == 0)
                    sensitivity = value;
                else
                    fov = value;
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
                RectFill(a + 107 + 171 * Mathf.InverseLerp(low, high, value), b + 31, 17, 17, Blue, 9);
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
             x + 81, y + 529, 503, 60, 19, Dim);
        if (ActionButton(Sign.Turn, "DEFAULTS", x + 602, y + 531, 207, 63, White, 21))
        {
            sensitivity = 2.3f;
            fov = 65;
            motion = showGuide = true;
            simple = Application.isMobilePlatform;
            SetEco(false);
            gore = 2;
        }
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
            Panorama(i, a, y + 127, 156, 138, .45f);
            PrintFruit(i, a + 6, y + 118, 144, 3);
            RectFill(a + 2, y + 236, 152, 27, Shade, 4);
            Txt(Run.Kings[i], a + 4, y + 236, 148, 26, 16, Paper, M, bold);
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
            RectFill(x + 33, y + 445, 1003, 59, C("F6DFCB"), 5);
            Note("Your route, guide counts and upgrades reset. You keep your best chain and start with $" +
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
            Note("Next season    /    $" + Num(r.stars * 15) + " starting cash     /     " +
                     (100 + 25 * Mathf.Min(8, r.cycle + 1)) + "% health and order targets     /     " +
                     r.Discovered + " of 44 logged",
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

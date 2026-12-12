# Fizzlift 1.4 playtest

All 43 command-driven campaigns earned the six crowns and reached the festival. The median finish took 27 shifts. Across 1,179 shifts, the pilots recorded 416,529 kills and shipped 2,215,197 bottles. The simulation ran 2,751,360 ticks at 20 Hz, equivalent to 38.21 hours of play. Menus and pauses are excluded.

## Thirty more refinements in 1.4

Each number identifies a design change. Related changes were built and tested together. The links show Unity captures.

| Pass | Change |
|---|---|
| 01 | [Title](docs/art/Title.webp) shows all six legs of the current route. |
| 02 | Browse six posed crews without altering the campaign. Select the crew name to inspect its boss. |
| 03 | [How to Play](Game/Assets/Scripts/Menus.cs) has five selectable lessons with the local enemy, rollers, cargo and boss. |
| 04 | [Settings](docs/art/Settings.webp) accepts direct slider input and restores device defaults. |
| 05 | [Flight sheets](docs/art/Board.webp) use perforated stubs and a destination stamp. |
| 06 | Six original [panoramas](Art/postcards.cjs) follow the player between stops. |
| 07 | [Sky route](docs/art/Atlas.webp) maps the stops and shows the crown, kills and discovered forms for each. |
| 08 | Open a stop’s field guide directly from the route or from Pause and return to the same screen. |
| 09 | [Specimens](docs/art/Guide.webp) stand against their home landscape with a ring marking the inspection area. |
| 10 | Fit or enlarge a rotating specimen with a button, the wheel or Z. |
| 11 | Form selectors use portraits rendered from the body, strain and boss layers together. |
| 12 | Each form shows its base health, movement class and season kill count. |
| 13 | Checkmarks identify logged forms. The counter or N finds the next missing one. |
| 14 | The [shift report](docs/art/Board.webp) counts completed objectives and illustrates the next one. |
| 15 | Perk cards highlight the selected bonus. The ticket stub records any chain tip. |
| 16 | [Workshop](docs/art/Shop.webp) tabs count affordable upgrades and show final stats at maximum rank. |
| 17 | The [festival](docs/art/Finale.webp) displays the six bosses with earned stars and previews next season’s terms. |
| 18 | The [hunt](docs/art/Play.webp) tracks how many more kills bring in the next ace. |
| 19 | Ace and boss gauges include portraits. The shield switches to one segment for each required kill. |
| 20 | Direction markers include floor distance. Focus labels identify the exact strain and mark rares. |
| 21 | Chain feedback distinguishes a qualifying streak from a secured tip after a sale. |
| 22 | Segmented stamina and Burst gauges show a full-charge prompt and an active countdown. |
| 23 | A second freight readout flags a waiting case when the player is already carrying cargo. |
| 24 | The touch stick signals sprint and the action pads distinguish a ready Burst and an available throw. |
| 25 | The first six families gained citrus ridges, cheek rings, wing supports, bristles, seed plates and shell details. |
| 26 | Strain and [boss](docs/art/53.webp) layers carry new fins, crests and ornamental growths. |
| 27 | All [20 additional enemies](README.md#the-new-arrivals) have individual secondary anatomy, with curved and staggered teeth on biting forms. |
| 28 | Vertex colors change with height and local surface variation on skins, torn flesh and props. |
| 29 | [Gloves](docs/art/Gauntlet.webp) gained rolled edges and layered trim. The [popper](docs/art/Popper.webp) gained a recessed dial and casing details. |
| 30 | The [factory](docs/art/Packed.webp) gained press pipework, freight trim, drone lights, crate fittings and dock lighting. |

All 43 pilots logged 44 of 44 forms. The sum of the form counts in every campaign matched total kills less the 18 aces. [The replay test](Tools/Pilot.cs) compares every cell with the original run and checks that a new season clears the log. The full campaign output was byte-for-byte identical to the 1.3 baseline. These tests measure progression and consistency. Player feedback is still needed to judge enjoyment.

Run `python3 Tools/check-art.py --compare v1.3.0` with the earlier tag available to compare mesh exports. Of 236 meshes, 217 changed and 102 have different vertex or triangle counts. Those 102 include all six basic bodies, 12 variant layers, six boss layers and 20 additional species. The checker also verifies finite coordinates, triangle indices and the presence of the creature layers.

The Mac proof player checked the updated menus at 1440 × 900 and 1280 × 600 with touch controls. Both sets include every form, all six crew poses, a completed save, all five lessons and the eight-segment shield. No measured label exceeded its bounds.

## Twenty new enemies

Every campaign pilot killed all 20 new enemies. They accounted for 208,853 kills. Zestwing appeared at the first stop and Durian Rex entered the rotation at the sixth. The [roster](README.md#the-new-arrivals) links to a portrait for each. The tests run a full movement cycle for each animal, check the wind-up, floor bounds, local kill credit and collected fruit, and reject ace or crown credit. The new animals change encounters without changing order targets, prices, or progression gates. The fastest finish moved from 25 shifts in version 1.2 to 24. The median stayed at 27.

## Reproduce the runs

Run `Tools/test.sh --sweep` for the full suite or `Tools/test.sh -v` for three campaigns with purchases, downtime and queues by shift. [Pilot](Tools/Pilot.cs) runs the same [rules](Game/Assets/Scripts/Core/) used in Unity. The [driver](Tools/Driver.cs) uses legal player commands. Seeds change the pilot's choices. It can see positions and shield state in every direction.

| Driver | Campaigns | Decisions | Shifts |
|---|---:|---|---:|
| Immediate | 1 | Every 50 ms, instant turns, always picks Turbo press | 27 |
| Delayed | 21 | Every 200 ms, limited turns, aim error, varied perks | 24–28 |
| Intermittent | 21 | Every 400 ms, larger aim error, skips one decision in five on average, picks Golden hour | 27–30 |

| Shifts to finish | 24 | 25 | 26 | 27 | 28 | 29 | 30 |
|---|---:|---:|---:|---:|---:|---:|---:|
| Campaigns | 1 | 3 | 8 | 10 | 9 | 10 | 2 |

The quickest route to a kill can leave the line idle. In these runs the immediate pilot spent seven shifts at Lime Lagoon, where blends first matter. Some slower pilots finished sooner. All bought all 85 ranks and earned 17 or 18 stars. A useful human test is whether players notice the blend requirement and choose to alternate fruit on their own.

## First trip and late pressure

The campaign drivers made a sale after 12.45–18.35 seconds, enough for the first Thump upgrade at the break. A separate [walkthrough](Tools/Walkthrough.cs) limits turn speed and adds pauses to inspect the press. The second route deliberately misses the throw, recovers the crate and carries it in.

| First trip | Kill | Load | Take crate | Sale | Distance |
|---|---:|---:|---:|---:|---:|
| Guided, 160°/s | 9.15 s | 11.15 s | 17.25 s | 20.70 s | 50.65 m |
| Slower, 80°/s | 17.40 s | 23.90 s | 36.80 s | 46.10 s | 60.51 m |

The [gameplay clip](docs/art/hunt.mp4) replays the guided trip, then cuts to a 13.5-second Solar Summit sample with 106 kills, 45 carried fruit and 54 bottles shipped. The faster pace comes from purchased equipment and full lines. These tests measure reachability and pacing. They cannot establish how enjoyable the game feels to people.

## Progress and saves

A stop requires the shipment, featured kills, blends where applicable, three ace victories on distinct shifts and the boss crown. A new campaign therefore needs at least 18 shifts. The boss stops at half health until the guard is cleared. Overdrive kills cannot refill Burst. A chain tip requires a sale.

The [rule tests](Tools/FactoryChecks.cs) cover gallery access, jumping, stamina, boundaries, throws, missed cargo, unpaid goods, night, multiple lines, delivery upgrades, bosses and save migration. Six idle shifts earned nothing. Holding actions in place for twelve shifts left the pilot at stop one. Buying during a shift, illegal inputs, early departure, truncated histories and a forged departure with a recomputed checksum were rejected. The suite also reloads completed campaigns and starts a harder season.

[Journal](Game/Assets/Scripts/Core/Journal.cs) records commands, then reconstructs the economy and progress through the same rules on load. A checksum catches corruption. Two generated 1.0 saves are part of the tests. Six additional local 1.0 snapshots also loaded and replayed. The FL2 test uses the original first-shift command plus ten local saves from 1.2. The game replays those commands with the original roster before it enables the newcomers. A separate comparison against the 1.2 source matched balances, progress, player positions and all 168 enemy slots in each of the ten saves. Reopening a new FL3 save replays the same historical section first. This is an offline, open-source game. Copying a legal replay, automating inputs or modifying the executable remains possible.

## Fruit gore

In version 1.2, five rounds on six species produced 30 visual revisions. Each round used the same camera and the same finishing hit. The proof player captured frames 6, 15, 35 and 99 at a simulated 60 fps to compare the initial impact, flight, landing and resting pose. The first pass split the bodies. The second added physical debris. The third added wet trails and pools. The fourth refined each interior and added stains to equipment. The fifth tuned the spray and collapse for each species and added press feedback.

| Species | Pieces to look for | Motion |
|---|---|---|
| [Tang](docs/art/04.webp) | Shell segments and a hooked claw | A low crescent spreads sideways |
| [Limeling](docs/art/14.webp) | Sliced lime and a curled tongue | Two jets climb over the back legs |
| [Bluebat](docs/art/24.webp) | Wing membrane and fangs | Both wings fling purple streaks outward |
| [Plumkin](docs/art/34.webp) | Tusks, snout and stone | A second wave travels forward |
| [Pitaya](docs/art/44.webp) | Pink bracts and black seeds | Seven groups spread around the core |
| [Pineking](docs/art/54.webp) | Crown and diamond rind | A central column shoots upward |

Run `Tools/pulp.sh` on macOS to reproduce the final pass. The proof build places a weakened target at a fixed distance. It checks a single kill, pickup and delivery with each setting, compares command histories and captures a night boss kill. The proof setup is excluded from release builds.

`Tools/proof.sh` also replays the same 270 legal Solar Summit commands at three rendered frames per tick under each setting. All three runs gave 106 kills, 54 bottles shipped and 15,672 coins. The 20 new models share the local juice color. Each has a distinct collapsed mesh and flying fragment. The proof also captured 20 final hits and checked that each pickup retained its identity.

| Fruit gore | Frames | Median | 95th percentile | Peak effect quads |
|---|---:|---:|---:|---:|
| [Off](docs/art/Mode0.webp) | 810 | 17.26 ms | 18.63 ms | 0 |
| [Light](docs/art/Mode1.webp) | 810 | 17.29 ms | 18.59 ms | 126 |
| [Full](docs/art/Mode2.webp) | 810 | 17.23 ms | 18.61 ms | 832 |

These frame times include the frame limiter on the same Mac used below. They measure pacing at a 60 fps target and do not isolate the GPU cost of individual effects.

## Version 1.3 refinements

| Passes | What changed |
|---|---|
| 1–5 | Wing emblem and 48 icons, type hierarchy, button feedback, save-aware title screen, WebGL loading and fullscreen controls |
| 6–10 | Cash and kill totals, chain expiration, day and last-call clock, ace and shield display, direction chevrons |
| 11–15 | Sprint and Burst gauges, freight counters, live orders with portraits, touch stick and actions, control prompts |
| 16–20 | Rotatable field guide, route and stop portraits, upgrade rank and cost states, shift report with perks, pause screen with order progress |
| 21–25 | Illustrated help, direct settings choices, end-of-season portraits, season confirmation, anatomy and skin detail across all six families |
| 26–30 | Boss silhouettes and variants, glove and popper detailing, drones and freight pods, bottles and crate markings, press and dock details |

The proof player rendered 44 creature views and the menus at 1440 × 900 on Mac and 1280 × 600 with the touch layout. The label measurement checks reported no overflows. Use `Tools/look.sh desktop` and `Tools/look.sh phone touch` for the captures, including all 20 new guide entries.

## Rendering and platform coverage

`Tools/proof.sh` captures the original families, 20 new arrivals, variants, bosses, ace equipment, first-person upgrades and representative game states on macOS. Its separate rendering test sets all equipment to maximum and uses Swarm call at Solar Summit. It holds the simulation and camera still while 143 live creatures animate. After 45 warm-up frames, 240 frames at 1440 × 900 on an Apple M5 Max measured 17.19 ms median and 18.58 ms at the 95th percentile with a 60 fps target. This measures a specific scene on one machine.

Chrome tests exercised the WebGL player with mouse, keyboard and emulated touch, including pause, reload and resume. The site was checked from 320 to 1920 pixels wide. Windows, Linux, Android and unsigned iOS were compiled and inspected as packages. Those platforms still need native playtesting.

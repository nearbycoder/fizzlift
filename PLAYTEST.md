# Fizzlift 1.2 playtest

All 43 command-driven campaigns earned the six crowns and reached the festival. The median finish took 27 shifts. Across 1,176 shifts, the pilots recorded 402,918 kills and shipped 2,134,537 bottles. The simulation ran 2,738,400 ticks at 20 Hz, equivalent to 38.03 hours of play. Menus and pauses are excluded.

## Reproduce the runs

Run `Tools/test.sh --sweep` for the full suite or `Tools/test.sh -v` for three campaigns with purchases, downtime and queues by shift. [Pilot](Tools/Pilot.cs) runs the same [rules](Game/Assets/Scripts/Core/) used in Unity. The [driver](Tools/Driver.cs) uses legal player commands. Seeds change the pilot's choices. It can see positions and shield state in every direction.

| Driver | Campaigns | Decisions | Shifts |
|---|---:|---|---:|
| Immediate | 1 | Every 50 ms, instant turns, always picks Turbo press | 28 |
| Delayed | 21 | Every 200 ms, limited turns, aim error, varied perks | 25–28 |
| Intermittent | 21 | Every 400 ms, larger aim error, skips one decision in five on average, picks Golden hour | 26–30 |

| Shifts to finish | 25 | 26 | 27 | 28 | 29 | 30 |
|---|---:|---:|---:|---:|---:|---:|
| Campaigns | 2 | 10 | 11 | 12 | 7 | 1 |

The quickest route to a kill can leave the line idle. In these runs the immediate pilot spent eight shifts at Lime Lagoon, where blends first matter. Some slower pilots finished sooner. All bought all 85 ranks and earned 17 or 18 stars. A useful human test is whether players notice the blend requirement and choose to alternate fruit on their own.

## First trip and late pressure

The campaign drivers made a sale after 12.45–16.40 seconds, enough for the first Thump upgrade at the break. A separate [walkthrough](Tools/Walkthrough.cs) limits turn speed and adds pauses to inspect the press. The second route deliberately misses the throw, recovers the crate and carries it in.

| First trip | Kill | Load | Take crate | Sale | Distance |
|---|---:|---:|---:|---:|---:|
| Guided, 160°/s | 9.65 s | 12.15 s | 18.35 s | 21.80 s | 53.30 m |
| Slower, 80°/s | 17.10 s | 23.75 s | 36.70 s | 46.00 s | 61.19 m |

The [gameplay clip](docs/art/hunt.mp4) replays the guided trip, then cuts to a 13.5-second Solar Summit sample with 105 kills, 45 carried fruit and 48 bottles shipped. The faster pace comes from purchased equipment and full lines. These tests measure reachability and pacing. They cannot establish how enjoyable the game feels to people.

## Progress and saves

A stop requires the shipment, featured kills, blends where applicable, three ace victories on distinct shifts and the boss crown. A new campaign therefore needs at least 18 shifts. The boss stops at half health until the guard is cleared. Overdrive kills cannot refill Burst. A chain tip requires a sale.

The [rule tests](Tools/FactoryChecks.cs) cover gallery access, jumping, stamina, boundaries, throws, missed cargo, unpaid goods, night, multiple lines, delivery upgrades, bosses and save migration. Six idle shifts earned nothing. Holding actions in place for twelve shifts left the pilot at stop one. Buying during a shift, illegal inputs, early departure, truncated histories and a forged departure with a recomputed checksum were rejected. The suite also reloads completed campaigns and starts a harder season.

[Journal](Game/Assets/Scripts/Core/Journal.cs) records commands, then reconstructs the economy and progress through the same rules on load. A checksum catches corruption. Two generated 1.0 saves are part of the tests. Six additional local 1.0 snapshots also loaded and replayed. The original rules remain frozen for imports. This is an offline, open-source game. Copying a legal replay, automating inputs or modifying the executable remains possible.

## Fruit gore

Five rounds on six species produced 30 visual revisions. Each round used the same camera and the same finishing hit. The proof player captured frames 6, 15, 35 and 99 at a simulated 60 fps to compare the initial impact, flight, landing and resting pose. The first pass split the bodies. The second added physical debris. The third added wet trails and pools. The fourth refined each interior and added stains to equipment. The fifth tuned the spray and collapse for each species and added press feedback.

| Species | Pieces to look for | Motion |
|---|---|---|
| [Tang](docs/art/04.webp) | Shell segments and a hooked claw | A low crescent spreads sideways |
| [Limeling](docs/art/14.webp) | Sliced lime and a curled tongue | Two jets climb over the back legs |
| [Bluebat](docs/art/24.webp) | Wing membrane and fangs | Both wings fling purple streaks outward |
| [Plumkin](docs/art/34.webp) | Tusks, snout and stone | A second wave travels forward |
| [Pitaya](docs/art/44.webp) | Pink bracts and black seeds | Seven groups spread around the core |
| [Pineking](docs/art/54.webp) | Crown and diamond rind | A central column shoots upward |

Run `Tools/pulp.sh` on macOS to reproduce the final pass. The proof build places a weakened target at a fixed distance. It checks a single kill, pickup and delivery with each setting, compares command histories and captures a night boss kill. The proof setup is excluded from release builds.

`Tools/proof.sh` also replays the same 270 legal Solar Summit commands at three rendered frames per tick under each setting. All three runs gave 105 kills, 48 shipments and 12,390 coins. The 43-campaign test log matched the 1.1 run byte for byte.

| Fruit gore | Frames | Median | 95th percentile | Peak effect quads |
|---|---:|---:|---:|---:|
| [Off](docs/art/Mode0.webp) | 810 | 17.13 ms | 18.60 ms | 0 |
| [Light](docs/art/Mode1.webp) | 810 | 17.06 ms | 18.59 ms | 124 |
| [Full](docs/art/Mode2.webp) | 810 | 17.19 ms | 18.61 ms | 833 |

These frame times include the frame limiter on the same Mac used below. They measure pacing at a 60 fps target and do not isolate the GPU cost of individual effects.

## Rendering and platform coverage

`Tools/proof.sh` captures the six species, variants, bosses, ace equipment, first-person upgrades and representative game states on macOS. Its separate rendering test sets all equipment to maximum and uses Swarm call at Solar Summit. It holds the simulation and camera still while 143 live creatures animate. After 45 warm-up frames, 240 frames at 1440 × 900 on an Apple M5 Max measured 16.97 ms median and 18.58 ms at the 95th percentile with a 60 fps target. This measures a specific scene on one machine.

Chrome tests exercised the WebGL player with mouse, keyboard and emulated touch, including pause, reload and resume. The site was checked from 320 to 1920 pixels wide. Windows, Linux, Android and unsigned iOS were compiled and inspected as packages. Those platforms still need native playtesting.

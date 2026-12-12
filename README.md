# Fizzlift

**[Play in your browser](https://nearbycoder.github.io/fizzlift/play/) · [Game site](https://nearbycoder.github.io/fizzlift/) · [Download 1.4.0](https://github.com/nearbycoder/fizzlift/releases/tag/v1.4.0) · [Playtest report](PLAYTEST.md)**

![Big Zest and the rest of the incoming freight](docs/art/Hero.webp)

Kill mutant fruit and keep an airborne soda factory running. You start with a pair of gloves, one press and an empty crate. By Solar Summit you can have three production lines, a flock of collection drones and a floor full of monsters.

## How to play

1. **Hunt.** Sprint toward the incoming shipment. Get close, aim at a monster and hold Hit until it drops. Hold Grab nearby to pick up the body. At first you can carry one kill.
2. **Load.** Bring the kill to the striped rollers on the hunting side of the press. You can also toss it in. With tips enabled, a star appears on the landing marker when a throw will score. Hold Grab near a miss to recover it.
3. **Ship.** Go around the press and follow the belt. When the first bottle lands, hold Grab by the crate. Walk or throw the crate into Dispatch to get paid. The first shift gives you 80 seconds of daylight and 12 seconds of last call. No new shipments arrive after dark.
4. **Upgrade.** Buy Thump for harder hits, Flask to carry more, or Vortex for a longer pull. Get the Citrus popper to hunt from the gallery. If the queue backs up, buy Rollers. Twin taps add bottles per kill. Alternate flavors on a press to get double-value blends. The third freight belt upgrade sends crates straight to Dispatch.
5. **Charge.** Chain kills and make a sale for a tip. Use a full Burst meter to clear a crowd and temporarily speed up the line. Climb the side stairs for a free charge from the star once per shift. It changes sides each morning.
6. **Fly.** Four kills in a shift summon an ace at Tangerine Pier. Later stops require eight. Defeat Dash, Shell and Spark on separate shifts. Finish the local kill, shipment and blend goals to face the boss. At half health it raises a shield. Kill other monsters to break it. Earn all six crowns to light the festival. Another season raises the targets and awards starting cash from your stars.

| Action | Desktop | Touch in landscape |
|---|---|---|
| Move and sprint | WASD, hold Shift to sprint | Push the left stick to its edge |
| Look | Mouse or arrow keys | Drag on the right |
| Hit or pop | Left mouse or F | Hit or Pop |
| Grab | Right mouse or E | Grab |
| Toss | Q | Toss |
| Jump | Space | Jump |
| Burst | R | Burst at full charge |
| Pause and save | P or Escape | II |
| Workshop | Tab between shifts | Upgrades |

Hold Tab during a hunt for live orders. On touchscreens, tap the cash counter to toggle the order. Pausing also opens the order alongside the save controls. The center display counts kills toward the next ace. During a boss shield, each lit segment represents one kill you still need.

On the title screen, use the left and right arrows to browse the crews. Choose the crew name to study that boss. You can also open the [field guide](docs/art/Guide.webp) from Pause or the [sky route](docs/art/Atlas.webp). Left and right change families, Tab cycles forms, and **New arrivals** shows the other creatures at that stop. Drag to rotate. Use **Z**, the mouse wheel or the zoom button to inspect a detail.

The guide counts 38 regular designs and six bosses. A check appears on each form you kill this season. Select the logged count or press **N** to find the next missing entry. The health in the guide is for a standard specimen at the current season's difficulty. Aces have their own encounter rules and do not count as extra forms. You can preview every creature without unlocking any stops.

## The new arrivals

Twenty other monsters share the freight pods with the original six families. Each has a distinct movement cycle, wind-up, health rating and 3D model. The first local passenger is familiar. Every other regular passenger of that flavor rotates through the new arrivals. Each counts toward its local kill goal and yields that stop's juice. A Zestwing and a Tang make the same flavor, so alternating those two will not earn a blend.

| First available at | New enemies |
|---|---|
| Tangerine Pier | [Zestwing](docs/art/wild04.webp), [Rollquat](docs/art/wild05.webp), [Pomelshell](docs/art/wild06.webp) |
| Lime Lagoon | [Kiwi Stilt](docs/art/wild14.webp), [Pearsaw](docs/art/wild15.webp), [Melonjaw](docs/art/wild16.webp) |
| Bluebell Bluffs | [Bramble Ray](docs/art/wild24.webp), [Currant Coil](docs/art/wild25.webp), [Frost Grape](docs/art/wild26.webp) |
| Plum Hollow | [Fig Widow](docs/art/wild34.webp), [Damson Ram](docs/art/wild35.webp), [Mirecap](docs/art/wild36.webp) |
| Pitaya Peaks | [Lychee Fang](docs/art/wild44.webp), [Cherry Pair](docs/art/wild45.webp), [Rosefin](docs/art/wild46.webp), [Rambutan](docs/art/wild47.webp) |
| Solar Summit | [Starskip](docs/art/wild54.webp), [Cococlaw](docs/art/wild55.webp), [Banana Roc](docs/art/wild56.webp), [Durian Rex](docs/art/wild57.webp) |

See [all twenty arrivals](https://nearbycoder.github.io/fizzlift/#arrivals) or open the [movement tables](Game/Assets/Scripts/Core/Wild.cs).

## Controls and settings

The green meter tracks sprint stamina. The yellow meter fills as you kill fruit. At full charge, press R or tap Burst. The short line under a chain shows how much time you have to extend it. In the workshop, a yellow price means you can buy now. The other tiles show your shortfall or the stop that unlocks the upgrade.

**Fruit gore** defaults to **Full**. Each species breaks apart differently. You can pick up the remains, throw them into a press and watch the rollers spray juice. **Light** keeps a few drops of fruit-colored juice. **Off** keeps the bodies intact and removes splashes. Turning off camera motion also disables droplets on the screen. These choices leave hits, payouts and progress unchanged.

Settings include sensitivity, field of view, reduced camera motion, on-screen tips, a 30 fps mode and combined attack and collection. Drag either slider or use the plus and minus buttons. **Defaults** restores the device settings and leaves the campaign intact. Saves are local to your device or browser profile. Pause before closing a tab. Saves from versions 1.1 and 1.2 replay with the original roster. The new enemies join future deliveries after import. The guide reconstructs kills from version 1.1 and later command histories. Version 1.0 saves lack per-form records, so counts start on migration. An active 1.0 shift resumes at the new entrance with fresh enemies, the popper and at least two Flask ranks.

![The sky deck above the hunting floor and three active presses](docs/art/Packed.webp)

## Builds

[Release files and SHA-256 checksums](https://github.com/nearbycoder/fizzlift/releases/tag/v1.4.0) include universal macOS, Windows x64, Linux x86-64, Android ARM64, iOS ARM64 and WebGL. The Mac app is unnotarized. The Android APK uses a test signature and requires Android 8.0 or later. The iOS zip contains an unsigned device app. To deploy to an iPhone, build the Xcode project with your Apple team and a provisioning profile. The WebGL archive needs an HTTP host that serves WebAssembly.

Version 1.4.0 is silent. Music and sound effects are planned for a later release.

## Build from source

Open **Game** in Unity **6000.3.29f1** and open the Fizzlift scene. Enter Play mode. The runtime assembles the world from the included mesh archive. Install the editor modules for your targets. The scripts default to Unity Hub on macOS. Override UNITY and MONO_HOME for other installations.

```sh
Tools/test.sh --sweep
Tools/unity.sh Mac
Tools/unity.sh Linux
Tools/unity.sh Windows
Tools/unity.sh Android
Tools/unity.sh IOS
Tools/ios.sh
Tools/unity.sh Web
Tools/package.sh
```

Run one Unity editor invocation at a time. The unsigned iOS compile needs Xcode. Packaging uses macOS utilities. Outputs go into Builds. Run `Tools/site.sh` after building Web to assemble a static site from [docs](docs/) and the WebGL player.

### Art and captures

The [Blender library](Art/Fizzlift.blend) contains the editable models grouped by prop. [Art/make.py](Art/make.py) assembles the [original species](Art/orchard.py), [new arrivals and their remains](Art/wild.py), [facial details and boss anatomy](Art/finishing.py), [wing veins, bristles and crests](Art/anatomy.py), [torn fruit and debris](Art/pulp.py), [equipment](Art/equipment.py), [factory](Art/platform.py), [equipment finishes](Art/works.py) and [machinery details](Art/foundry.py), applies [pigment variation](Art/color.py), bakes contact shadows and exports the colored mesh archive. Regeneration overwrites both the Blender file and the archive. Save manual edits separately.

```sh
blender -b -t 6 -P Art/make.py
Tools/pulp.sh
mkdir -p Local/take
Tools/proof.sh
Tools/site-art.sh
```

The 48 [interface symbols](Art/marks.cjs) are included in the project as a single PNG. The [six skyline illustrations](Art/postcards.cjs) share a separate atlas. To regenerate the artwork, install `@resvg/resvg-js@2.6.2`, then run `node Art/marks.cjs` and `node Art/postcards.cjs` from the repository root. No Node dependencies are needed to play or compile the game.

Run `python3 Tools/check-art.py` to validate the exported mesh archive. Add `--compare v1.3.0` to compare against the previous tag.

For a shorter review, `Tools/look.sh desktop` builds a Mac proof player and captures the menus, 44 forms, six crews, five lessons, shield phase and factory views in `Local/looks/desktop`. Follow it with `Tools/look.sh phone touch` to reuse that player at 1280 × 600 with the touch layout. Look for “Text fit” in each render log to find labels that exceed their bounds.

Use Blender 5.3.1 to regenerate. `Tools/pulp.sh` checks all three gore settings and captures the original six families at four phases of a kill and checks all 20 new enemies before and after a hit in `Local/pulp/latest`. The Mac proof build captures representative game states, poses the gallery models and measures a full pod. Creating the take directory also records the gameplay clip from player commands. The site script uses cwebp and FFmpeg. The release player excludes the capture driver. See [scale and design notes](SCALE.md) for the camera and pacing checks.

## License

Original code, models and site material use the [MIT license](LICENSE). Barlow and Barlow Condensed use the [SIL Open Font License](Game/Assets/Resources/Type/OFL.txt). Unity and its runtime components remain subject to their own terms.

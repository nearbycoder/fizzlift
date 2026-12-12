# Fizzlift

**[Play in your browser](https://nearbycoder.github.io/fizzlift/play/) · [Game site](https://nearbycoder.github.io/fizzlift/) · [Download 1.2.0](https://github.com/nearbycoder/fizzlift/releases/tag/v1.2.0) · [Playtest report](PLAYTEST.md)**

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

Hold Tab during a hunt for live orders. Open the Field Guide from the title screen to inspect all 18 regular forms and six bosses. Use the arrows to change species and Tab to cycle forms, or select them directly.

**Fruit gore** defaults to **Full**. Each species breaks apart differently. You can pick up the remains, throw them into a press and watch the rollers spray juice. **Light** keeps a few drops of fruit-colored juice. **Off** keeps the bodies intact and removes splashes. Turning off camera motion also disables droplets on the screen. These choices leave hits, payouts and progress unchanged.

Settings include sensitivity, field of view, reduced camera motion, on-screen tips, a 30 fps mode and combined attack and collection. Saves are local to your device or browser profile. Pause before closing a tab. Version 1.0 saves are replayed under the old rules before import. An active shift resumes at the new entrance with fresh enemies. Existing players get the popper and at least two Flask ranks.

![The sky deck above the hunting floor and three active presses](docs/art/Packed.webp)

## Builds

[Release files and SHA-256 checksums](https://github.com/nearbycoder/fizzlift/releases/tag/v1.2.0) include universal macOS, Windows x64, Linux x86-64, Android ARM64, iOS ARM64 and WebGL. The Mac app is unnotarized. The Android APK uses a test signature and requires Android 8.0 or later. The iOS zip contains an unsigned device app. To deploy to an iPhone, build the Xcode project with your Apple team and a provisioning profile. The WebGL archive needs an HTTP host that serves WebAssembly.

Version 1.2.0 is silent. Music and sound effects are planned for a later release.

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

The [Blender library](Art/Fizzlift.blend) contains the editable models grouped by prop. [Art/make.py](Art/make.py) assembles the [creatures](Art/orchard.py), [torn fruit and debris](Art/pulp.py), [equipment](Art/equipment.py) and [factory](Art/platform.py), bakes contact shadows and exports the colored mesh archive. Regeneration overwrites both the Blender file and the archive. Save manual edits separately.

```sh
blender -b -t 6 -P Art/make.py
Tools/pulp.sh
mkdir -p Local/take
Tools/proof.sh
Tools/site-art.sh
```

Use Blender 5.3.1 to regenerate. `Tools/pulp.sh` checks all three gore settings and captures each species at four phases of a kill in `Local/pulp/latest`. The Mac proof build captures representative game states, poses the gallery models and measures a full pod. Creating the take directory also records the gameplay clip from player commands. The site script uses cwebp and FFmpeg. The release player excludes the capture driver. See [scale and design notes](SCALE.md) for the camera and pacing checks.

## License

Original code, models and site material use the [MIT license](LICENSE). Barlow and Barlow Condensed use the [SIL Open Font License](Game/Assets/Resources/Type/OFL.txt). Unity and its runtime components remain subject to their own terms.

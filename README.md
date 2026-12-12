# Fizzlift

**[Play in your browser](https://nearbycoder.github.io/fizzlift/play/) · [Game site](https://nearbycoder.github.io/fizzlift/) · [Download v1.0.0](https://github.com/nearbycoder/fizzlift/releases/tag/v1.0.0) · [Playtest report](PLAYTEST.md)**

![Tangs swarming the flying soda press](docs/art/Title.webp)

A first-person arcade game about keeping a flying soda factory running. Kill fruit monsters, vacuum up their cores and bottle them for the festival. A shift lasts a minute. The whole route takes you from Tangerine Pier to Solar Summit.

## How to play

1. Aim at a monster and hold **Pop**. Get within 3.45 metres for double damage. Monsters can knock you across the deck.
2. Walk over a dropped core or hold **Sip** nearby. Walk your flask to the striped rollers or face the press within 11 metres and hold Sip. The press bottles and sells automatically. Bagged and queued cores carry over to your next shift. Loose ones disappear.
3. Watch the queue. If cores keep piling up, buy Rollers. If the press is often empty, try a bigger Flask or the longer reach of Vortex. Twin taps make more bottles per core. Change colors between consecutive cores for a blend that pays double. Rare cores pay four times as much.
4. Keep kills less than 2.9 seconds apart to build a chain. Reach the chain target once in a shift for a tip. Spend a full Burst meter on a shockwave and a short sprint with faster firing, suction and bottling. The last 14 seconds of a shift bring more rare monsters.
5. After eight kills, hunt the marked ace. Earn three ace stamps on separate shifts, meet the local kill quota and fill the soda order, including blends where required. The boss arrives on the deck. At half health it shields itself. Kill other monsters to bring its shield down. If the bell rings, the boss returns at full health next shift.
6. Take a crown at all six stops to light the festival. Each stop awards three stars in up to six shifts, two in seven to nine and one after that. Keep the final report or start another season with tougher targets, your best chain and a starting bonus based on your stars.

| Action | Desktop | Touch in landscape |
|---|---|---|
| Move | W A S D | Left stick |
| Look | Mouse or arrows | Drag the right side |
| Pop | Left mouse or F | Pop |
| Sip | Right mouse or E | Sip |
| Burst | Space | Full yellow meter |
| Pause and save | P or Escape | II |
| Workshop | Tab between shifts | Upgrades |

Settings include look sensitivity, field of view, reduced camera motion, tips, a 30 fps mode and combined controls to sip while firing. Saves are local to a device or browser profile. Pause before closing the tab.

![Solar Summit with a full set of taps](docs/art/Peak.webp)

## Builds

[Release files and SHA-256 checksums](https://github.com/nearbycoder/fizzlift/releases/tag/v1.0.0) cover universal macOS, Windows x64, Linux x86-64, Android ARM64, iOS ARM64 and WebGL. The Mac app is unnotarized. The Android APK uses a test signature and requires Android 8.0 or later. The iOS zip contains an unsigned device app. Build the Xcode project with your Apple team and a provisioning profile to install on a device. The WebGL download needs an HTTP host that serves WebAssembly.

Version 1.0.0 is silent. Music and sound effects are planned for a later pass.

## Build from source

Open the **Game** folder in Unity **6000.3.29f1** and open the Fizzlift scene. Enter Play mode. The runtime assembles the world from the Blender meshes when the scene loads. For a build, install the corresponding editor modules. The scripts below default to Unity Hub on macOS. Override UNITY and MONO_HOME for other installations.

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

Run one Unity editor invocation at a time. The unsigned iOS compile needs Xcode. The packaging script uses macOS utilities. Outputs go into Builds. The source for the site is in docs. Copy the contents of Builds/Web to the site's play directory for deployment.

### Art and captures

The [Blender library](Art/Fizzlift.blend) contains the editable models grouped by prop. The [generator](Art/make.py) is the source for the mesh archive. Running it overwrites both the Blender file and the archive. Save manual sculpting changes separately.

```sh
blender -b -t 6 -P Art/make.py
mkdir -p Local/take
Tools/proof.sh
Tools/site-art.sh
```

Use Blender 5.3.1 to regenerate. The proof build runs on macOS and captures representative states from bot replays. Creating the take directory also records the gameplay clip. The site script uses cwebp and FFmpeg. The release player excludes the capture driver.

## License

Original game code, models and site material are under the [MIT license](LICENSE). Nunito and Lilita One use the SIL Open Font License. Both licenses are included with the [fonts](Game/Assets/Resources/Type/). Unity and its runtime components remain subject to their own terms.

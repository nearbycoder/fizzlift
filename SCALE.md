# Designing the flight deck

[Reference video](https://youtu.be/hcsPQMfptlY) · [Opening view](docs/art/Play.webp) · [Gallery view](docs/art/Packed.webp) · [Shift tests](PLAYTEST.md)

## What sets the scale

The early wide view near 0:26 has a distant door, a large expanse of floor and a high window line. The door and trim span roughly 45 pixels in a 480-pixel-high frame, a little over 9%. That fraction is more useful for camera placement than guessing the original building dimensions. The recording has edits, so elapsed video time also gives only an approximate measure of play time.

For Fizzlift the floor spans 60 by 48 metres and the skylight reaches 21.8 metres. The player's eye starts 1.72 metres up, facing 14 degrees to the right with a 65-degree vertical field of view. The central shutter is about 43 metres away. Its 4.44-metre opening projects to about 8% of the screen height, around 9–10% including the housing. The raised walk at 6.9 metres gives a second view along the picking floor. Both side stairs work and the player can jump down.

The dimensions describe the whole building. Fruit stay on the far side of a lit threshold. The near side needs room for three lines, their belts, the turn around the press and the trip back to Dispatch. An empty bay is deliberate at the start. Filling it changes both the view and the route through the building.

## Timing and feedback

| Reference time | What to watch or listen for | Fizzlift's response |
|---|---|---|
| 0:25–0:53 | A short clock, closing distance, repeated hits before the first kill | 80 seconds of daylight. Sprint has a limit. The gloves need several hits at the start. |
| 0:59–1:14 | A carried body, visible intake and a pause while the machine processes it | Carry one kill, see it leave the hands, wait two seconds at base speed and follow the first bottle down a 1.1-second belt. |
| 1:19–1:28 | The player underestimates a throw and has to recover the delivery | Payment happens at the lift. A missed throw leaves a recoverable object. A landing marker can be disabled. |
| 1:36 onward | Closing, a change of light and a chance to spend | A 12-second last call leaves time to ship, followed by a report and the workshop. |
| 3:44–4:42 and 12:50–13:14 | Output per input, moving batches, then less time spent on individual pickups | Twin taps, larger cases, Vortex and the Bee crew remove different parts of the first trip. |
| 23:43–26:00 | Backlogs and time spent near machinery | Each press has a queue, belt and case capacity. A full case can stall production. |
| Around 45:38 | Overlapping targets and a much faster rhythm of impacts and pickups | Staggered pods, distinct movement, a chain meter and a short burst. Wingbeats and lowered horns help read motion in a crowd. |
| From about 1:01:00 through the end | Multiple production lines, automation and a reason to return | Three presses, automatic dispatch, six staged boss encounters and another season with higher goals. |

## Repeating the comparison

Run the proof build at 1440 by 900. Compare the opening before moving, the first pickup, a view back at the press, the gallery at capacity and the shift after dark. A single close-up obscures room scale. Record the time and path to the first sale, then repeat with a missed throw. Check the late crowd from floor height as well as from above.

The reference was analyzed with frame statistics, selected visual sequences, a transcript and audio samples. No reference footage, audio or models are included. The flying bottling works, fruit species and equipment are original. The current build uses visual cues for impacts, charge, machine progress and dispatch. A later sound pass can follow those same events.

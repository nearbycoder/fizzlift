# What the pilots found

The first fast pilot finished the route in seven shifts. Shockwave kills could fill the meter for another shockwave. Production and kill goals fell behind the rising output of the press.

The final rules prevent the meter from charging during overdrive. Each stop requires an order, a hunt, three different aces and a boss. Buying every available upgrade cannot replace these fights. The three ace fights require separate shifts, so even ideal inputs need at least 18 minutes of active play. The sequence gives each new monster a chance to change how you aim before the next species arrives.

## Reproduce the tests

Run `Tools/test.sh --sweep` to compile the same C# simulation used in the player and run 43 campaigns. Use `Tools/test.sh -v` for three representative runs with queue sizes, press downtime, purchases and sales after each shift. The [pilot](Tools/Pilot.cs) chooses legal inputs, buys equipment between shifts and attempts departure both before and after qualification.

| Pilot | Campaigns | Reaction and input model | Shifts to finish |
|---|---:|---|---:|
| Fast | 1 | Aims every 50 ms with immediate turns and Turbo press | 19 |
| Delayed | 21 | Aims every 250 ms with turn limits, aim error and varying perks | 18–22 |
| Intermittent | 21 | Aims every 500 ms with larger errors, skips a quarter of decisions on average and uses Golden hour | 23–25 |

All 43 runs defeated all six bosses. They reached the first purchase price in 13–23 seconds, with purchases available at the next shift break. These bots can see target positions in every direction and know when the shield is up. They test pacing, economy and reachability. Only human players can judge how satisfying the hunts and rewards feel.

The idle test earned nothing over six shifts. A stationary pilot holding all actions stayed at stop one for twelve shifts. The suite also tests impossible input values, buying mid-shift, early departure, truncated saves, a forged departure with a recomputed checksum, reconstruction of finished runs and the next season reset.

## Save model and limits

[Journal.cs](Game/Assets/Scripts/Core/Journal.cs) stores a run-length encoded command history. A checksum catches accidental changes. Loading rebuilds kills, production, upgrades, orders, money and crowns from the recorded commands, rejecting illegal transactions. No wall-clock bonus or editable level field grants progress. This is a local single-player game. Someone can still copy a completed replay, automate valid inputs or modify the program. There is no competitive leaderboard or server authority.

## Player checks

The Mac proof build rendered the opening, shop, route, late swarm and finale. The gameplay clip uses a separate camera pilot driving the same rules in Unity. Chrome exercised WebGL movement, firing, suction, pausing and touch emulation, including a reload and resume. The native Windows, Linux, Android and unsigned iOS builds were compiled and checked as artifacts. They still need native playtesting.

# Way of the Fist

Fist weapons: items equipped in a weapon slot that fight as fists (Martial Arts) and are worn on the hands.

## Shops

`FistWeapons.Sales` adds every fist weapon to two VENDOR_LISTs, each in one change:

| List | Who stocks from it |
| --- | --- |
| `weapon vendor Ronin` (`1026-gamedata.base`) | the Ronin weapon shops and the Shinobi Thieves' ninja tower squad |
| `shinobi gear` (`42079-rebirth.mod`) | the Shinobi Trader and the Thieves Guild shops |

A shop stocks a weapon only when one of its list's `weapon manufacturers` has it in `weapon types` (engine `VendorList.From`, as the game's
"No valid manufacturer found for weapon"). So the fist weapons also join the `weapon types` of the three makers both lists name: Metal Purity
(`917-gamedata.base`), Old-Eye Blades (`927-gamedata.base`) and Catun Scrapmaster (`1057-gamedata.base`).

## Who carries them

`FistFighters.Arming` adds every fist weapon to the `weapons` list of the game's characters built to fight unarmed (high Martial Arts, no
weapon of their own): one each, at the hip (v1 0), at an absolute chance of 10% (v2). A character's hip weapons are one roll, so a carrier
has one of the three 30% of the time and fights with bare fists otherwise.

| Character | Who |
| --- | --- |
| `Anti-Slaver unarmed` (`62177-rebirth.mod`) | the Anti-Slavers' patrols and base squads |
| `Anti-Slaver` (`62180-rebirth.mod`) | the Anti-Slaver recruits |
| `Anti-Slaver unarmed HQ` (`1535070-__November6.mod`) | Tinfist's HQ guards |
| `Karate Drifter` (`96180-rebirth.mod`) | the Drifters' Karate Seeker |

Tinfist himself is left as he is. The engine fights a worn fist weapon as fists and draws it on the hands (engine `docs/characters.md` "Worn
unarmed weapons").

## Beak Gauntlets

| | |
| --- | --- |
| Record | WEAPON `1-WayOfTheFist.mod`, added in the data phase (`BeakGauntlets`) |
| Copied from | the game's `FISTS`: `skill category` 5, `length` 18, `indoors mod` 8 |
| Damage | cut x1.4, blunt x0.6, bleed x0.6, armour penetration 0.1, robots x0.8 |
| Item | value 3000, 4 kg, 4 x 1 inventory squares (fits the hip and back slots, which take weapons only upright); icon `WayOfTheFist/icons/` |
| Sold by | the Ronin weapon smiths and the Shinobi Thieves' traders ([Shops](#shops)) |
| Model | `WayOfTheFist/ItemModels/beak-gauntlet.glb`, 0.6 m, one on each hand, the handle in the closed fingers and the skull on the back of the hand ([structures](structures.md#worn-on-the-hands)) |

- Equipped at the hip or back it makes the wearer fight unarmed with the gauntlets' multipliers, and shows on both forearms and hands whether
  or not they fight (engine `docs/characters.md` "Worn unarmed weapons").
- The look needs an engine with worn unarmed weapons (MeitouClientSandbox `fork`; not yet in an upstream release). On an engine without it
  the gauntlets still fight as fists but hang at the hip.
- The meshes and material come from the item model import on deploy, which reads the game's skeletons. A record without the imported material
  (`950000-WayOfTheFist.mod` missing) keeps the fists' blank look.

## Dog Knuckles

| | |
| --- | --- |
| Record | WEAPON `2-WayOfTheFist.mod`, added in the data phase (`DogKnuckles`) |
| Copied from | the game's `FISTS`, as the Beak Gauntlets |
| Damage | cut x0.8, blunt x1.4, bleed x0.3, armour penetration 0.15, robots x1.1 |
| Item | value 3500, 5 kg, 4 x 1 inventory squares; icon `WayOfTheFist/icons/` |
| Sold by | as the Beak Gauntlets |
| Model | `WayOfTheFist/ItemModels/dog-knuckles.glb`, 0.6 m, one on each forearm: the forearm bone runs along the sleeve's middle and the wrist sits 36% of the length from the cuff, so the fist is inside the dog's head; skinned to the forearm |
| Hands | `hide hands` set: the wearer's hands are hidden while it is worn (engine `docs/characters.md` "Worn unarmed weapons"; MeitouClientSandbox `fork`). On an engine without it the hands show inside the head |

## Crab Foot

| | |
| --- | --- |
| Record | WEAPON `3-WayOfTheFist.mod`, added in the data phase (`CrabFoot`) |
| Copied from | the game's `FISTS`, as the Beak Gauntlets |
| Damage | cut x1.2, blunt x1.1, bleed x0.5, armour penetration 0.2, robots x1 |
| Item | value 4000, 6 kg, 4 x 1 inventory squares; icon `WayOfTheFist/icons/` |
| Sold by | as the Beak Gauntlets |
| Model | `WayOfTheFist/ItemModels/crab-foot.glb`, 0.7 m, one on each forearm: the forearm through the sleeve, the palm on the strap under it and the fist below the shell's rim; follows the hand, so the shell bends with the wrist |

## What's new

Once a world runs, when the mod is newer than the version the player last saw, the shared What's new window (GutenStructure
docs/whats-new.md) lists each release since from `WayOfTheFist/changes.json` (newest first). Its X, Esc or a click outside it closes it and keeps
the version in the hidden setting `SeenVersion`. Each player-facing version bump adds an entry at the top.

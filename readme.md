# Radio Room

A RimWorld 1.7 mod. Pawns record radio broadcasts, archive them, and send them out to the rest of the rim.

The design is in [plan.mkd](plan.mkd). Requires [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077), loaded before this mod. No DLC is required. With Odyssey active, there are [gravship versions](#gravships-odyssey) of the radio buildings.

## How it works

1. Research **broadcasting basics**, then build a **recording booth**. Add bills for the broadcasts you want. Each one takes about five in-game hours. Quality comes from the Social skill.
2. Play a broadcast once from a **comms console**: select a pawn, right-click the console, choose *Play broadcast...* This works for broadcasts on the floor, on a shelf or in a database.
3. Research **radio communications**, then build a **radio show database** within 20 cells of a **radio tower**. Haulers load broadcasts into it. Set the tower to transmit and choose a broadcast. It rolls once a day, and transmitting never uses up recordings.
4. Have someone host at a **radio station** to add up to 10 percentage points to the tower's daily chance. The boost is halved if the room is outdoors or shared with beds or workbenches.

| Broadcast | Effect |
|---|---|
| Goodwill Broadcast | Raises goodwill a little |
| Animosity Broadcast | Lowers goodwill a little, may provoke a raid |
| Charity Broadcast | A friendly faction sends silver, components, medicine or meals |
| Recruitment Broadcast | Someone asks to join |
| Distress Broadcast | A friendly faction sends 3-8 fighters while hostiles are on the map |
| Trade Broadcast | A trade ship or caravan comes by. Better recordings work more often (10-50%) and reach rarer traders |

Any broadcast can backfire: 15% of the time at poor quality, down to 5% at legendary.

### Traders

The list of traders, their odds and the quality each one needs is `TradeTraders` in [RadioConstants.cs](Source/RadioRoom/RadioConstants.cs). Traders from other mods can be added by def name. Caravans only come from factions that aren't hostile. The Empire is left out, because trading with it needs a royal title.

### The database

A 1×1 server rack that holds 200 broadcasts in any mix. Each one takes a second to load. Select it to:

- **Remove all**: puts everything on the floor and turns loading off, so haulers don't put it straight back.
- **Allow loading**: turns loading on or off.
- Take out single entries in the *Contents* tab, or choose what it accepts in the *Storage* tab.

### Gravships (Odyssey)

Smaller versions that work the same, at the same cost, power draw and research. They can only be built on gravship substructure, and are in the Odyssey build menu.

| Building | Normal | Gravship |
|---|---|---|
| Recording booth | 1×3 | 1×2 |
| Radio tower | 3×3 | 2×2 |
| Radio station | 2×3 | 1×3 |

The database is already 1×1 and can be built on a ship as it is.

- Everything keeps its state through a launch and landing: tower settings and timers, the station's boost and the archive.
- A map still has only one working tower. If a ship lands beside a base with a tower, the ship's tower goes silent until it leaves.
- In orbit, Recruitment waits, because nobody can walk there. Distress helpers, traders and raids only come from factions that can reach orbit.

### Daily chance

`(base + databases) × (1 + archive bonus) + station boost`

| Part | Value |
|---|---|
| Base | 1%, or 0.5% for Recruitment and Distress |
| Databases | +0.5% for each linked database holding the chosen broadcast, up to three |
| Archive bonus | Each stored copy adds 0.01% (poor) to 0.3% (legendary) of the chance itself, up to 30%. Played copies count too |
| Station boost | +10 percentage points after a session, so 3% becomes 13%. Falls by 1 point a day. Pawns host again once it is below 9 |

Three databases and a decent archive come to about 3% a day, or 2% for Recruitment and Distress. A regular host brings that to about 12-13%, or one success every eight days or so. The tower shows its current chance when selected.

Adding the mod to an existing save works, but RimWorld starts every new work type switched off for colonists you already have. Turn on *Radio* for someone in the Work tab, or nobody will record or host.

Without manual priorities, pawns do their ticked work from left to right in the Work tab. *Radio* sits just before *Construct*, so a radio operator records before building, mining or crafting, but after cooking and hunting. Playing a broadcast at the comms console is always a manual order.

Databases that were built before an update keep their old storage settings, so new kinds of broadcast start switched off in them. Tick them in the *Storage* tab.

## Balance

Every cost, work amount, power draw, chance and effect is a named constant in [RadioConstants.cs](Source/RadioRoom/RadioConstants.cs), grouped by building and broadcast. Change a value there and [rebuild](#building). The XML leaves these values out, and the mod fills them in at startup.

## Harmony

| Patch | Purpose |
|---|---|
| `Building_CommsConsole.GetFloatMenuOptions` | Adds *Play broadcast...* to every comms console |
| `DefGenerator.GenerateImpliedDefs_PreResolve` | Copies the constants onto the buildings, items, recipes and research |

Everything else uses the game's own extension points (comps, work givers, storage interfaces), which need no patches.

## Where the plan was unclear

| Plan | What the mod does |
|---|---|
| Do stored broadcasts boost all broadcasts, or only the matching one? | Only the matching one |
| 10% of the current chance for Goodwill and Animosity, and 5% overall | Without a station, the general cut already puts both below 10% of their old rate, so they are not cut twice. The station boost is added on top in full. `GoodwillDailyChanceFactor` and `AnimosityDailyChanceFactor` lower the part before the station boost |
| 80% smaller effect for Goodwill and Animosity | Applies both at the console and from the tower, including the raid chances. Each has its own constant |
| +8% mechanoid raids | An 8% chance of one extra mechanoid raid per 15 days of transmitting |
| Fighters stay 20-60 minutes | They stay as long as vanilla military aid does |

## Building

Needs the .NET 10 SDK and the Harmony mod. The project finds the game's assemblies when this folder sits in `RimWorld/Mods`; otherwise pass `-p:RimWorldDir=/path/to/RimWorld`. It uses the Steam Workshop copy of Harmony; for another copy pass `-p:HarmonyDir=/path/to/HarmonyMod`.

```
dotnet build -c Release Source/RadioRoom/RadioRoom.csproj
```

The output goes to `Assemblies/RadioRoom.dll`, which is committed so that a clone works as a mod.


## License

[MIT](LICENSE)

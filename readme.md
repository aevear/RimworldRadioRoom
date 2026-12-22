# Radio Room

A RimWorld 1.7 mod. Pawns record radio shows, archive them, and broadcast them to the rest of the rim.

The design is in [plan.mkd](plan.mkd). No DLC and no other mods are required.

## How it works

1. Research **broadcasting basics**, then build a **recording booth** (and up to two **sound mixers** near it). Add bills for the shows you want. Quality comes from the Social skill.
2. Play a show once from a **comms console**: select a pawn, right-click the console, choose *Play radio show...*
3. Research **radio communications**, then store shows in a **radio show database** within 20 cells of a **radio tower**. Set the tower to transmit and choose a show. It rolls once a day, and broadcasting never uses up shows.
4. Have someone host at a **radio station** for +5% daily chance. The bonus lasts two days and is halved if the room is outdoors or shared with beds or workbenches.

| Show | Effect |
|---|---|
| Call of goodwill | Raises goodwill |
| Call of hate | Lowers goodwill, may provoke a raid |
| Call for aid | A friendly faction sends silver, components, medicine or meals |
| Call to the lost | Someone asks to join |
| Call to arms | A friendly faction sends 3-8 fighters while hostiles are on the map |

Any show can backfire: 15% of the time at poor quality, down to 5% at legendary.

## Balance

All numbers are in XML, with comments:

- `Defs/RadioDefs/RadioTuning.xml`: ranges, bonuses, quest and mechanoid rates, backfire chance
- `Defs/RadioDefs/Broadcasts.xml`: the effect of each show by quality

## Where the plan was unclear

| Plan | What the mod does |
|---|---|
| Station bonus is +2% in one place and +5% in another | +5% |
| "Call for Aid" is linked to both the Charity and the Distress broadcast | Aid shows feed Charity, arms shows feed Distress |
| "+1% per show" and a per-quality list | The per-quality list, capped at +30% |
| Shows boost "all" broadcasts, or only the matching one | Only the matching one |
| "Each unplayed show" counts | Played shows count too. Set `playedShowsCount` to `false` to change this |
| Database "stack limit: 50 shows" | 50 per cell (two stacks of 25), 200 per database |
| +8% mechanoid raids | An 8% chance of one extra mechanoid raid per 15 days of transmitting |
| Fighters stay 20-60 minutes | They stay as long as vanilla military aid does |

## Building

Needs the .NET 10 SDK. The project finds the game's assemblies when this folder sits in `RimWorld/Mods`; otherwise pass `-p:RimWorldDir=/path/to/RimWorld`.

```
dotnet build -c Release Source/RadioRoom/RadioRoom.csproj
```

The output goes to `Assemblies/RadioRoom.dll`, which is committed so that a clone works as a mod.

All textures are placeholders.

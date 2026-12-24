# RimRadio

A RimWorld 1.7 mod. Build a radio tower, listen in on the rest of the rim, send out broadcasts of your own, and keep your colony going over the intercom. It gives colonists something useful to do when things are quiet.

## Requirements

- RimWorld 1.7
- [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077), loaded before this mod
- No DLC. Odyssey adds [gravship versions](#gravships-odyssey), Ideology adds two intercom options, and all of the DLCs except Biotech add more to listen for.

## Install

1. Put this folder in `RimWorld/Mods`.
2. Turn on Harmony and RimRadio in the mod list, with Harmony first.

You can add it to an existing save. RimWorld starts new work types switched off for colonists you already have, so turn on *Radio*, *Listen* and *Intercom* for someone in the Work tab, or nobody will use the stations.

**Updating from an older version:** keep a backup of your save.

- The stations have a new size. Ones you already built change where they stand, so you may want to move them.
- Look over your work priorities, because the new work types can shift them. Then turn on *Listen* and *Intercom*.
- The tower no longer brings in quests or attracts mechanoids. A Distress Broadcast it was holding is lost.
- From 0.5 or older: the recording booth, the radio show database and all recordings are gone. The save shows errors for them the first time it is loaded, and they disappear.

## How to play

1. Research **broadcasting basics** and build an **intercom station** to talk to your own colony. Hang up **intercom speakers** where the station can't be heard.
2. Build a **radio tower** under open sky and a **listening station**, and choose what to listen for.
3. Research **radio communications** and build a **radio station**. Switch the tower to **Transmit** and choose a broadcast.

Each station has its own work type: *Radio*, *Listen* and *Intercom*. They come last in the Work tab, so colonists get to them when nothing else needs doing.

The stations work like the ground-penetrating scanner: someone works there, and every now and then something comes of it. That takes a few days at the listening and radio stations, and about an hour at the intercom. Skilled colonists are faster. You can change what a station does at any time without losing progress.

## Buildings

| Building | Cost | Power |
|---|---|---|
| Radio tower | 150 steel, 8 components | 50W, or 200W while transmitting |
| Listening station | 95 steel, 5 components | 75W in use, otherwise none |
| Radio station | 95 steel, 5 components | 75W in use, otherwise none |
| Intercom station | 95 steel, 5 components | 75W in use, otherwise none |
| Intercom speaker | 20 steel | 10W |

### Radio tower

The listening and radio stations work through it, from anywhere on the map. It does nothing by itself. It needs open sky, and each map can have only one that works.

Switch on **Transmit** to use the radio station. The listening station works either way. The *Log* tab lists what came of your broadcasts and what your listeners found. While the tower is transmitting, colonists sometimes listen to the radio for recreation.

### Listening station

A colonist with good **Intellectual** listens in on the rim. It works whether or not the tower is transmitting.

| Listen for | What you find |
|---|---|
| Loose Lips | A warning. The next raid is announced hours before it arrives. This never causes raids |
| Mayday | People in trouble: refugees and crashed transport pods. More with Royalty and Anomaly |
| Ghost Signals | Old places worth exploring: armories, warehouses, refineries and launch sites with Odyssey, ancient complexes with Ideology |
| Rumor Mill | Any quest the storyteller could offer |
| Party Line | Bandit camps, item stashes and prisoners. With Ideology also work camps, with Odyssey ancient mercenaries |

Except for raid warnings, every find is a normal quest with the game's usual rules. Some need a colony of a certain strength.

### Radio station

A colonist with good **Social** sends a broadcast to other factions. The tower has to be transmitting.

| Broadcast | What it does |
|---|---|
| Goodwill | Improves relations with a faction |
| Animosity | Insults a faction, and may provoke a raid |
| Charity | A faction that isn't hostile sends a small gift of silver, components, medicine or food |
| Recruitment | Someone asks to join |
| Distress | Allies are much more likely to send free help, and colonists near a speaker fight better, for as long as someone is calling |

A second button aims Goodwill, Animosity and Recruitment at a faction of your choice, or at any faction. Each of them remembers its own.

Better Social skill makes better broadcasts. They can backfire, but better ones do so less often.

**Distress** works differently. It can only be picked while there are hostiles on the map. Allies sometimes send help in a dangerous attack anyway. Someone calling for it makes that up to ten times as likely, depending only on their Social skill. Even if nobody comes, colonists who hear the call near an intercom station or speaker shoot, aim and hit a little better. It has no quality and can't backfire.

### Intercom station

A colonist with good **Social** talks to your own colony. It only needs power, no tower.

| Option | What it does |
|---|---|
| Morning Show | Colonists are in a better mood |
| Pep Talk | Colonists work faster |
| Quiet Hour | Colonists are less likely to have a mental break |
| Shout-Outs | Colonists like each other more |
| Daily Sermon (Ideology) | Followers of your ideoligion become a little more certain of it every day, and are harder to convert |
| House Rules (Ideology) | Slaves are suppressed a little all the time, more than a skullspike or terror sculpture would, but never completely. Needs slaves on the map |

It doesn't work every time, but better Social skill helps. Every success makes the effect one step stronger, up to five. It loses a step every 8 hours, so it is gone within two days.

At full strength, the station can't be used for that effect. Colonists only go back to it by themselves once it has dropped below four, so they aren't running back and forth all day. You can send someone earlier.

### Intercom speaker

The intercom station can be heard up to about 9 cells away, even through walls. A speaker on a wall passes on the same announcements around itself, with the same range. It can be switched on and off.

Whoever comes within range gets the effect, and takes it with them until it wears off.

## Gravships (Odyssey)

The tower and all three stations have smaller gravship versions in the Odyssey build menu. They cost the same and work the same, but can only be built on gravship substructure. The intercom speaker works on ships as it is.

A ship's tower goes silent while it is parked beside a base that has a working one.

## Languages

English, Chinese (Simplified), French, German, Japanese, Korean, Polish, Portuguese (Brazil), Russian, Spanish (Spain) and Spanish (Latin America).

The translations haven't been checked by native speakers yet, so corrections are welcome. [schema.mkd](schema.mkd#translations) explains where the text is.

## AI disclosure

This mod and its translations were made with some help from AI.

## More

Exact numbers, how everything works, and how to change or build the mod are in [schema.mkd](schema.mkd).

Licensed under [MIT](LICENSE), except for the base-game art in the animation `Source/Workshop/01_how_it_works.gif`, which belongs to Ludeon Studios.

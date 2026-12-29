# RimRadio

A RimWorld 1.7 mod. Build a radio tower, listen in on the rest of the rim, send out broadcasts of your own, and keep your colony going over the intercom. It gives colonists something useful to do when things are quiet.

## Requirements

- RimWorld 1.7
- [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077), loaded before this mod
- No DLC. Odyssey adds [gravship versions](#gravships-odyssey), Biotech an [automated listening post](#automated-listening-post-biotech), Ideology a daily sermon on the intercom, and all of them except Biotech add more to listen for.

## Install

1. Put this folder in `RimWorld/Mods`.
2. Turn on Harmony and RimRadio in the mod list, with Harmony first.

You can add it to an existing save. RimWorld starts new work types switched off for colonists you already have, so turn on *Radio*, *Listen* and *Intercom* for someone in the Work tab, or nobody will use the stations.

**Updating from an older version:** keep a backup of your save.

- From 0.7: the Animosity Broadcast is now the Call-In Broadcast. Shout-Outs are gone, which can cause a few errors on the first load. If two stations listened for the same thing, one of them is set to nothing. Raid warnings the tower had stored are gone.
- From 0.6 or older, the stations have a new size. Ones you already built change where they stand, so you may want to move them.
- Look over your work priorities, because the new work types can shift them. Then turn on *Listen* and *Intercom*.
- The tower no longer brings in quests or attracts mechanoids. A Distress Broadcast it was holding is lost.
- From 0.5 or older: the recording booth, the radio show database and all recordings are gone. The save shows errors for them the first time it is loaded, and they disappear.

## How to play

1. Research **broadcasting basics** and build an **intercom station** to talk to your own colony. Hang up **intercom speakers** where the station can't be heard.
2. Build a **radio tower** under open sky and a **listening station**, and choose what to listen for.
3. Research **radio communications** and build a **radio station**. Switch the tower to **Transmit** and choose a broadcast.

Each station has its own work type: *Radio*, *Listen* and *Intercom*. They come last in the Work tab, so colonists get to them when nothing else needs doing.

The stations work like the ground-penetrating scanner: someone works there, and every now and then something comes of it. That takes a few days at the listening and radio stations, and about an hour at the intercom. Skilled colonists are faster. You can change what a station does at any time without losing progress.

**One at a time:** only one radio station and one intercom station can be used on a map at once. Several listening stations can work together, but no two may listen for the same thing. What is taken is greyed out in the menu, and once everything is taken, a further station listens to nothing.

**Who can work there:** colonists at all three. Slaves only at the listening station, where they do worse than a colonist.

## Buildings

| Building | Cost | Power |
|---|---|---|
| Radio tower | 150 steel, 8 components | 50W, or 200W while transmitting |
| Listening station | 75 steel, 3 components | 50W in use, otherwise none |
| Automated listening post (Biotech) | 200 steel, 1 component, 1 advanced component, 1 high subcore | 300W |
| Radio station | 100 steel, 3 components | 100W in use, otherwise none |
| Intercom station | 75 steel, 1 component | 50W in use, otherwise none |
| Intercom speaker | 20 steel | 10W while someone uses an intercom station, otherwise none |
| Gravship listening station (Odyssey) | 150 steel, 3 components, 1 advanced component | 50W in use, otherwise none |
| Gravship radio station (Odyssey) | 150 steel, 3 components, 1 advanced component | 100W in use, otherwise none |
| Gravship intercom station (Odyssey) | 100 steel, 3 components | 50W in use, otherwise none |

The towers, the stations and the automated listening post break down now and then, like other production buildings, and take a component to repair.

### Radio tower

The listening and radio stations work through it, from anywhere on the map. It does nothing by itself. It needs open sky, and each map can have only one that works.

Switch on **Transmit** to use the radio station. The listening station works either way. The *Log* tab lists what came of your broadcasts and what your listeners found. While the tower is transmitting, colonists sometimes listen to the radio for recreation.

### Listening station

A colonist with good **Intellectual** listens in on the rim. It works whether or not the tower is transmitting.

| Listen for | What you find |
|---|---|
| Hostile Comms | Raids. While someone is listening, most are noticed and arrive 6 to 12 hours later. This never causes raids |
| Distress Signals | People in trouble: refugees, crash survivors, travellers in need and requests for aid. More with Royalty, Ideology and Anomaly |
| Ghost Signals | Old places worth exploring: armories, warehouses, refineries and launch sites with Odyssey, ancient complexes with Ideology. Only there with one of the two |
| Weak Signals | Any quest the storyteller could offer |
| Unencrypted Chatter | Bandit camps, item stashes and prisoners. With Ideology also work camps, with Odyssey ancient mercenaries |

Apart from Hostile Comms, every find is a normal quest with the game's usual rules. Some need a colony of a certain strength.

**Hostile Comms** only helps if someone is at the station when the raid is sent, and now and then one slips through anyway. It covers raids by factions and mechanoids that come on foot. Drop pods, infestations, manhunters and the threats from Anomaly still come as a surprise.

### Automated listening post (Biotech)

A high subcore that does the work of a listening station all the time, without anybody. It is half as good as a colonist, both at finding quests and at noticing raids, and it needs power around the clock. It also has to listen for something no other station is listening for.

### Radio station

A colonist with good **Social** sends a broadcast to other factions. The tower has to be transmitting.

Just having a radio station with power and a working tower also helps: about one in ten random quests brings another one along.

| Broadcast | What it does |
|---|---|
| Goodwill | Improves relations with a faction |
| Call-In | Asks the listeners for rumors. Whoever calls in brings a new quest of any kind, and sometimes a second one does too |
| Charity | A faction that isn't hostile sends a small gift of silver, components, medicine or food |
| Recruitment | Someone asks to join |
| Distress | Allies are much more likely to send free help, and colonists near a speaker fight better, for as long as someone is calling |

A second button aims Goodwill and Recruitment at a faction of your choice, or at any faction. Each of them remembers its own.

Better Social skill makes better broadcasts. They can backfire, but better ones do so less often.

**Distress** works differently. It can only be picked while there are hostiles on the map. Allies sometimes send help in a dangerous attack anyway. Someone calling for it makes that three times as likely, whatever their skill. Even if nobody comes, colonists who hear the call near an intercom station or speaker shoot, aim and hit a little better. It has no quality and can't backfire.

### Intercom station

A colonist with good **Social** talks to your own colony. It only needs power, no tower.

| Option | What it does |
|---|---|
| Morning Show | Colonists are in a better mood |
| Motivational Speech | Colonists work faster |
| Soothing Sounds | Colonists are less likely to have a mental break |
| Daily Sermon (Ideology) | Followers of your ideoligion become a little more certain of it every day, and are harder to convert |
| Suppress Slaves (Ideology) | Slaves are suppressed a little all the time, more than a skullspike or terror sculpture would, but never completely. Needs slaves on the map |

It doesn't work every time, but better Social skill helps. Every success makes the effect one step stronger, up to five. It loses a step every 8 hours, so it is gone within two days.

Only one option works at a time. A new announcement replaces the old one, whatever its strength.

At full strength, the station can't be used for that effect. Colonists only go back to it by themselves once it has dropped below four, so they aren't running back and forth all day. You can send someone earlier.

### Intercom speaker

The intercom station can be heard up to about 9 cells away, even through walls. A speaker on a wall passes on the same announcements around itself, with the same range. It can be switched on and off.

Whoever comes within range gets the effect, and takes it with them until it wears off.

## Settings

Every cost, chance and effect can be changed in the game, under *Options > Mod settings > RimRadio*. Each value has a slider, and shows its default and its limits when you point at it. [docs/settings.md](docs/settings.md) explains all of them, and [docs/balance.md](docs/balance.md) the thinking behind the defaults.

## Gravships (Odyssey)

The tower and all three stations have smaller gravship versions in the Odyssey build menu. They work the same, but the stations [cost more](#buildings), and all of them can only be built on gravship substructure. The intercom speaker works on ships as it is.

A ship's tower goes silent while it is parked beside a base that has a working one.

## Languages

English, Chinese (Simplified), French, German, Japanese, Korean, Polish, Portuguese (Brazil), Russian, Spanish (Spain) and Spanish (Latin America).

The translations haven't been checked by native speakers yet, so corrections are welcome. [docs/schema.mkd](docs/schema.mkd#translations) explains where the text is.

## AI disclosure

AI was used for part of this mod.

## More

| In `docs` | Contents |
|---|---|
| [schema.mkd](docs/schema.mkd) | Exact numbers, how everything works, and how to change or build the mod |
| [settings.md](docs/settings.md) | Every value in the mod settings |
| [balance.md](docs/balance.md) | Why the numbers and rules are what they are |

Licensed under [MIT](LICENSE).

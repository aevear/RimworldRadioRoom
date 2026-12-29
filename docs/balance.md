# RimRadio: Balance

Why the rules and numbers of the mod are what they are, what speaks against them, and what to change if they turn out wrong. The numbers themselves are in [schema.mkd](schema.mkd), and the settings that change them in [settings.md](settings.md).

Most of this is reasoning and arithmetic, not experience. The numbers new in 0.8 haven't been tested in long games yet.

**Contents:** [Goals](#goals) · [Watch these first](#watch-these-first) · [Buildings](#buildings-and-research) · [Pace](#pace) · [Who works where](#who-works-where) · [One at a time](#one-at-a-time) · [Radio station](#radio-station) · [Broadcasts](#broadcasts) · [Listening](#listening) · [Automated listening post](#automated-listening-post) · [Intercom](#intercom) · [Settings](#settings) · [Not in the mod](#not-in-the-mod)

## Goals

1. **Something to do in quiet moments.** A colony should be glad to have a radio, but never need one.
2. **The price is time.** Steel and power stop mattering after the first year. A colonist's day doesn't.
3. **Skill matters.** A good talker or listener should be clearly better, and a bad one still useful.
4. **No punishment for good work.** A backfire stings, but nothing the radio does should end a colony.
5. **The game's own content.** Quests, gifts, recruits and allies follow the vanilla rules, so they fit any storyteller and difficulty.

## Watch these first

The places where the balance is most likely to be off:

| What | Why | First thing to change |
|---|---|---|
| Too many quests | Listening, Call-In and the bonus of the radio station all bring quests. A colony with one listener and one caller could get about seven extra in 30 days, besides those of the storyteller | `RadioStation_AverageHours`, `ListeningStation_AverageHours` |
| Recruitment | A new colonist for the same work as 5 goodwill | `RecruitmentSkillOffset`, or a slower radio station |
| Hostile Comms, with listeners in shifts | Someone there around the clock turns nine raids out of ten into ones with a warning | `HostileCommsChance` |
| Motivational Speech in a large colony | One colonist at the microphone makes everybody up to 10% faster | `WorkSpeedPerLevel` |
| Distress | Three times a small chance is still small. It may feel like nothing happens | `DistressHelpFactor` |

## Buildings and research

| Decision | Why | What speaks against it |
|---|---|---|
| The tower costs 150 steel and 8 components | Twice the components of a comms console (120 steel, 4 components), because three buildings depend on it | It gives nothing by itself, so the first result is expensive: tower, station and research |
| Stations cost 75 to 100 steel and 1 to 3 components | Less than the console. The colonist's time is meant to be the real cost. The intercom is the cheapest, the radio station needs the most steel and power | None so far |
| The tower draws 200W while transmitting, 50W otherwise | A reason for the switch to exist | With power to spare, nobody ever switches it off |
| Idle stations draw nothing | Most of the time nobody is there | None so far |
| One tower per map, in the open | A landmark, and something raiders can hit | It can be walled in, which makes it fairly safe |
| Two research projects, 1,000 and 2,000 | Listening and the intercom come first, talking to others later | A rich start can do both in a few days |
| The speaker costs only steel, and 10W while the intercom is in use | Speakers should go everywhere. The announcer's time is the cost | Covering the whole base is cheap |
| Gravship stations are smaller and cost more. Listening and radio also take an advanced component | Room is scarce on a ship, so saving it has a price | The gravship tower still costs the same as the normal one |

## Pace

**Decision:** 84 hours of work for a result on average, and 168 at most. The ground-penetrating scanner takes 72 and 144.

- With the guarantee counted in, that is about 3 days without a break. Someone who spends a third of the day there gets a result every nine days or so.
- A little slower than the scanner, because the radio needs no digging afterwards.
- It is the same for listening and for all broadcasts. That is easy to understand, but it means that the strength of a broadcast is only in its effect. Goodwill and Charity are weak for the time, Call-In and Recruitment strong.

**The intercom** takes about an hour, because its effects fade within two days. It should feel like a daily show, not like a project.

**Experience** is the same as at the scanner. More would turn the stations into training rooms.

## Who works where

**Decision:** only colonists work at the radio station and the intercom station. The listening station is open to slaves, who do worse.

- A slave with a microphone would be odd. Nobody lets a captive speak for the colony, or cheer it up.
- Listening is dull work, just what a colony would leave to slaves.
- At 70%, on top of the game's own 85% for work done by slaves, a slave needs about 1.7 times as long for a find as a colonist with the same skill, and notices 63% of raids instead of 90%.
- **Against it:** a slave's time is cheap. One who listens all day still finds more than a colonist who does it for a third of the day. If that makes slaves the obvious choice, lower `SlaveListeningFactor`.

## One at a time

**Decision:** one radio station and one intercom station can be used at once on each map. Listening stations can all be used at once, but each has to listen for something else, including the automated ones.

- Without a limit, a large colony could put five people on the radio and drown in recruits and quests. Now broadcasts stop at what one good talker can do.
- The limit on listening does the same with variety instead of a flat number: a second listener is welcome, but brings something different. There are 4 targets without DLCs, and 5 with Ideology or Odyssey.
- A second radio station still has a use: it can be set to Distress and kept ready, or stand somewhere else in the base.
- Targets are reserved by choosing them, not by working. Otherwise a listener could lose their target to someone who sat down a second earlier.
- **Against it:** the limit is per map. A colony with two maps can do twice as much. That seemed fair, because it also needs two towers and two people.

## Radio station

**Decision:** a radio station that has power and a working tower gives every random quest from the storyteller a 10% chance to bring another one along.

- It rewards building the station, even while nobody has time to talk.
- It is a chance on top of what the storyteller does. Changing the storyteller's own schedule would affect every other mod that brings quests.
- It is small on purpose. If a random quest comes every five days, that is one more in about 50 days.
- It doesn't need the tower to transmit. Otherwise it would cost another 150W all day for something that rarely happens.
- Quests found by the radio don't count, so that it can't feed itself.
- **Against it:** at 10%, few players will notice it without reading about it.

## Broadcasts

### Quality and backfires

Skill decides twice, in speed and in quality. A legendary broadcast does several times as much as a poor one, and backfires a third as often.

- **Backfires, 5% to 15%:** rare enough not to spoil the fun, common enough that nobody should let a mumbler near the microphone.
- **15 goodwill** is about what three average Goodwill Broadcasts bring. It hurts, but turns no ally into an enemy at once.
- They cost goodwill only. Older versions could provoke raids too, but being punished for good work isn't fun.

### Goodwill: +2 to +10

A gift of silver by drop pod is faster and stronger. This one is for colonies that have more time than silver, and it works on hostile factions that are far away. It is weak on purpose, because allies are worth a lot.

### Call-In

**Decision:** a new quest for each success, and up to a 50% chance of a second one. It replaces the Animosity Broadcast.

- Animosity made enemies on purpose, which few colonies want. The rest of its effect was a small chance of a raid.
- It uses the same quests as Weak Signals. The difference is who does the work: Social instead of Intellectual, with a transmitting tower and the risk of a backfire. The second caller makes up for that.
- A skilled talker gets about 1.3 quests for the work a listener does for one.
- **Against it:** any quest of any kind for every success makes it a direct rival of the listening station. If nobody listens any more, lower the chance of a second quest first.

### Charity: 13 to 188 silver

A little help, not an income. Silver is the most likely gift, and components the most welcome one early on. A colony that needs help most often has nobody who can talk well, so the poor results are still worth having.

### Recruitment: one colonist for each success

The strongest broadcast by far. What holds it back:

- The recruit is random, and only as good as the speaker: from -3 to +5 on every skill.
- Every colonist raises the wealth and size of the colony, and with them the raids.
- The player can refuse, so a bad recruit does no harm.

Good broadcasts keep out the worst traits, because a very good speaker who draws a pyromaniac feels like a bug.

### Distress: three times the chance of help

**Decision:** three times the normal chance that allies send free help, whatever the speaker's skill. It was up to ten times before, depending on skill.

- Help from allies can decide a fight. At ten times the chance, a colony with allies could lean on it.
- It is flat because an emergency is a bad time to find out that the right person is in bed.
- The normal chance is about 1% for each hour of high danger, with every faction allied. Three times that is about 3%, or one in six over a fight of six hours. That is noticeable, but nothing to plan with.
- The caller doesn't fight in the meantime, which is a real price in a small colony.
- The rallying call (+2 accuracy, +2 melee, 10% faster aim) is what makes the broadcast useful when nobody comes. It is less than half a Careful Shooter trait.
- **Against it:** in a colony without allies and without an intercom it does nothing at all. The station says so.

## Listening

### Quests by target

All targets take the same time, so the choice is about what a colony wants, not what is worth most.

| Target | Meant for |
|---|---|
| Weak Signals | Anything. The widest choice, and the least control |
| Distress Signals | New people and goodwill. Often comes with trouble, because helpers have to fight or feed someone |
| Unencrypted Chatter | Fights and loot |
| Ghost Signals | Exploration. Only with Ideology or Odyssey, because the base game has no such places |
| Hostile Comms | Safety instead of quests |

**Distress Signals** covers rescues, travellers in need and requests for aid. It finds these quests itself rather than making the storyteller send more of them. That way the player sees what the work was for, and other mods aren't affected.

### Hostile Comms

**Decision:** if someone is listening when a raid is sent, it is noticed in 90% of cases and arrives 6 to 12 hours later.

- Until 0.7, warnings were found like quests and stored in the tower. Two in store meant that nobody had to listen any more. Now safety costs somebody's time for as long as it lasts.
- **6 to 12 hours** are enough to wake everybody, call back a caravan that is close, and set some traps. They aren't enough to build a new wall.
- **90%** leaves a rare surprise. At 100%, a listener on duty would mean that raids by land never surprise anyone again.
- **What counts is the hours covered.** One colonist who listens for eight hours a day covers a third of it, and so notices about 30% of raids. Full cover takes three people.
- **The skill doesn't matter**, only that somebody is there. So it is a good job for whoever can't do much else. If it should reward skill, the chance would have to depend on listening speed.
- **Drop pods, infestations, manhunters, mech clusters and Anomaly's threats aren't covered.** Nobody announces those over the radio, and they are what keeps a well defended colony honest.
- Nothing says when a raid was missed. The raid itself is message enough.
- It never causes a raid, and a delayed one is no stronger or weaker.

## Automated listening post

**Decision:** 200 steel, a component, an advanced component and a high subcore, 300W, and half of a colonist's performance, all day.

- **Half all day is about one colonist for half of the day.** So a post beats a listener of average speed with an ordinary schedule, who spends about a third of the day there. It finds a quest every six days or so, and notices about 45% of raids.
- **The high subcore is the price.** Making one takes a person in the ripscanner, who doesn't survive it, and it could have been a powerful mechanoid. The rest is cheap in comparison.
- **300W** is six times a listening station in use, and never stops. Two or three posts are a power budget of their own.
- It takes up a target, so posts and people compete for the same 4 or 5.
- With posts for everything, a rich colony gets about four quests every six days without any work. That takes four high subcores and 1,200W.
- It gives no experience, because nobody is there to learn.
- **Against it:** a skilled listener is worth much more, so the post may look weak at first sight. Its strength is that it never sleeps.

## Intercom

### Levels and fading

| Decision | Why |
|---|---|
| Five levels, one lost every 8 hours | A daily routine, not a permanent bonus. After two days without a show, it is gone |
| 60% to 95% chance of success | Skill shows, but nobody is useless |
| Colonists stop at level 5 and come back below 4 | So they don't run back and forth all day |
| A range of about 9 cells | A reason to put up speakers. People remember what they heard, so not every room needs one |
| No tower needed | It only talks to the colony, and gives a small colony something to build first |

Keeping one effect between levels 3 and 5 takes about 2.5 hours of work every 16 hours.

### One effect at a time

**Decision:** a new announcement replaces the old one, and pawns can only have one.

- Before, a good talker could keep three or four effects going at once. Then the only question was how much time to spend. Now there is a choice to make: better mood, faster work or calmer people.
- Switching costs the levels built up so far. Changing from one full effect to another takes about 6 hours of work, so it pays to plan ahead.
- An announcement that fails replaces nothing, so trying is never punished.
- The rallying call isn't counted. It comes from the radio station in an emergency, and would otherwise wipe out a day of work.
- **Against it:** the total strength of the intercom is less than half of what it was. If it feels too weak, raise the values per level by half.

### The effects, at full strength

| Option | Effect | Compared to |
|---|---|---|
| Morning Show | +5 mood | A fine meal gives 5 |
| Motivational Speech | +10% work speed | Pays off from about five people on, because one of them talks for almost 4 hours a day |
| Soothing Sounds | Mental breaks 10 points later | The Steadfast trait has 9. Worth more than +5 mood for someone close to the edge, and nothing for everyone else |
| Daily Sermon | +5% certainty a day, 40% less lost to conversion | A content colonist gains 2% a day. Helps a moral guide, doesn't replace one |
| Suppress Slaves | +25% suppression a day, up to 70% | The fall is 20% a day. A legendary terror sculpture makes up for 24% |

- **Shout-Outs are gone.** Opinions of each other changed too little that a player would notice, and nobody would have picked them over mood now that only one effect is possible.
- **Suppress Slaves stops at 70%**, where wardens usually step in. Without that, one colonist at the microphone would make them unnecessary.

## Settings

**Decision:** every number can be changed, in the game's own settings window.

- No two colonies are alike, and no default can suit both a tribe of four and a colony of thirty with every DLC.
- The limits of the sliders are wide. Some of the ends are absurd on purpose, but none should break a game.
- Only differences from the defaults are saved. When the defaults change in an update, everyone who didn't touch them gets the new ones.
- The rules, such as one station at a time, are fixed. They are what the mod is, and every switch for them would double what has to be tested.

## Not in the mod

| Question | Answer |
|---|---|
| Recordings | Until 0.5, broadcasts were recorded at a booth, stored and played at the comms console. That was a lot of hauling for a small chance |
| Quests or raids from the tower itself | Until 0.6. The tower is there for the stations now |
| Raids as a result of listening or broadcasting | Being punished for good work isn't fun |
| A Trade Broadcast | The comms console can already call traders |
| Fighters sent directly by the Distress Broadcast | That would be military aid for free |
| Factions that respond differently to each broadcast | More rules to learn, for little gain |
| Limited tower range, or relays | The same |
| A "Radio Personality" trait, or fame | RimWorld has no fame, and Social already says who can talk |
| Music | Left to the mods that already do it |

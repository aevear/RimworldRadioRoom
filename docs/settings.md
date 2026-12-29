# RimRadio: Settings

Every value in the mod settings, what it does, and what to look out for. For the reasons behind the defaults, see [balance.md](balance.md). For how everything works, see [schema.mkd](schema.mkd).

**Contents:** [Using the settings](#using-the-settings) · [Buildings](#buildings) · [Stations](#stations) · [Broadcasts](#broadcasts) · [Listening](#listening) · [Intercom](#intercom) · [What can't be changed](#what-cant-be-changed)

## Using the settings

Open *Options > Mod settings > RimRadio*. This is the game's own settings window, so no other mod is needed. The five pages are the sections below.

- **Slider:** changes the value. Changed values are yellow.
- **Pointing at a row** shows the default and the lowest and highest value.
- **Reset** puts one value back. **Reset everything** does so for all pages.
- The **Buildings** page needs a restart of the game. All other pages apply when the window is closed, also in a running game.
- Changes are safe for saves. They apply to every save, because the game keeps them outside of them.

**The file:** the game saves the settings in its `Config` folder, in a file that starts with `Mod_` and ends with `RimRadioMod.xml`. It only has values that differ from the default, under the names in the last column. If an update changes a default, you get the new one unless you had changed that value. In the file, percentages are fractions: 10% is `0.1`. Values outside of the range are moved to its nearest end.

**Quality:** some values have one number for each quality of a broadcast or announcement. The game rolls the quality from the speaker's Social skill, the way it does for crafted items. An awful one counts as poor.

## Buildings

These need a restart. The gravship tower uses the values of the normal one. The gravship stations have their own cost and construction, and share the rest.

### Cost and construction

| | Steel | Components | Advanced components | High subcores | Work to build | Construction skill needed | Hit points |
|---|---|---|---|---|---|---|---|
| **Radio tower** | 150 | 8 | – | – | 6,000 | 6 | 400 |
| **Listening station** | 75 | 3 | – | – | 4,000 | 4 | 200 |
| **Automated listening post** | 200 | 1 | 1 | 1 | 5,000 | 6 | 200 |
| **Radio station** | 100 | 3 | – | – | 4,000 | 4 | 200 |
| **Intercom station** | 75 | 1 | – | – | 4,000 | 4 | 200 |
| **Gravship listening station** | 150 | 3 | 1 | – | 4,000 | 4 | 200 |
| **Gravship radio station** | 150 | 3 | 1 | – | 4,000 | 4 | 200 |
| **Gravship intercom station** | 100 | 3 | 0 | – | 4,000 | 4 | 200 |
| **Intercom speaker** | 20 | 0 | – | – | 400 | 0 | 50 |
| *Range* | 0 to 1,000 | 0 to 50 | 0 to 20 | 0 to 5 | 100 to 30,000 | 0 to 20 | 10 to 2,000 |

- **Work to build** is in ticks at 100% construction speed. 60 are a second at normal game speed.
- A cost of 0 leaves the material out.
- The names in the file are the building and the value, such as `RadioTower_Steel`, `ListeningStation_WorkToBuild` or `AutomatedListeningPost_HighSubcores`. The buildings are `RadioTower`, `ListeningStation`, `AutomatedListeningPost`, `RadioStation`, `IntercomStation`, `GravListeningStation`, `GravRadioStation`, `GravIntercomStation`, `IntercomSpeaker`, and the values `Steel`, `Components`, `AdvancedComponents`, `HighSubcores`, `WorkToBuild`, `ConstructionSkill`, `HitPoints`.
- The automated listening post is only shown with Biotech, the gravship stations only with Odyssey.

### Power

| Setting | Default | Range | What it does | Name in the file |
|---|---|---|---|---|
| Listening station: power in use | 50W | 0W to 1,000W | What it draws while someone works there. Also for the gravship variant. | `ListeningStation_PowerInUse` |
| Radio station: power in use | 100W | 0W to 1,000W | What it draws while someone works there. Also for the gravship variant. | `RadioStation_PowerInUse` |
| Intercom station: power in use | 50W | 0W to 1,000W | What it draws while someone works there. Also for the gravship variant. | `IntercomStation_PowerInUse` |
| Stations: power while idle | 0W | 0W to 1,000W | What each of them draws while nobody is there. Above 0, they switch off when the net runs dry, like most buildings. | `StationPowerIdle` |
| Intercom speaker: power | 10W | 0W to 1,000W | What each speaker draws while someone uses an intercom station on the map. Otherwise it draws nothing. | `IntercomSpeakerPower` |
| Automated listening post: power | 300W | 0W to 1,000W | It draws this all the time. | `AutomatedListeningPostPower` |
| Radio tower: power while receiving | 50W | 0W to 1,000W | What the tower draws with *Transmit* switched off. | `TowerPowerReceiving` |
| Radio tower: power while transmitting | 200W | 0W to 1,000W | What it draws with *Transmit* switched on. The radio station needs that. | `TowerPowerTransmitting` |

### Research

| Setting | Default | Range | What it does | Name in the file |
|---|---|---|---|---|
| Research cost: broadcasting basics | 1,000 | 100 to 10,000 | Unlocks everything except the radio station. | `BroadcastingBasicsResearchCost` |
| Research cost: radio communications | 2,000 | 100 to 10,000 | Unlocks the radio station. | `RadioCommunicationsResearchCost` |

## Stations

### Pace

| Setting | Default | Range | What it does | Name in the file |
|---|---|---|---|---|
| Listening station: average work for a result | 84 h | 0.25 h to 480 h | Hours of non-stop work at 100% speed until something comes of it, on average. The guaranteed result below makes the real average a little shorter. | `ListeningStation_AverageHours` |
| Listening station: most work for a result | 168 h | 0.25 h to 960 h | A result comes after this much work at the latest. Below the average, it decides the pace almost alone. | `ListeningStation_GuaranteedHours` |
| Radio station: average work for a result | 84 h | 0.25 h to 480 h | Hours of non-stop work at 100% speed until something comes of it, on average. The guaranteed result below makes the real average a little shorter. | `RadioStation_AverageHours` |
| Radio station: most work for a result | 168 h | 0.25 h to 960 h | A result comes after this much work at the latest. Below the average, it decides the pace almost alone. | `RadioStation_GuaranteedHours` |
| Intercom station: average work for a result | 1 h | 0.25 h to 480 h | Hours of non-stop work at 100% speed until something comes of it, on average. The guaranteed result below makes the real average a little shorter. | `IntercomStation_AverageHours` |
| Intercom station: most work for a result | 2 h | 0.25 h to 960 h | A result comes after this much work at the latest. Below the average, it decides the pace almost alone. | `IntercomStation_GuaranteedHours` |

- For comparison, the ground-penetrating scanner of the game takes 72 hours on average and 144 at most.
- A colonist rarely spends more than a third of the day at a station, so 84 hours of work are more like ten days for one person.
- The gravship stations use the same values. The automated listening post uses those of the listening station, slowed down by [its own setting](#listening).
- An intercom that is slower than its buffs fade can never reach the highest level.

### Everything else

| Setting | Default | Range | What it does | Name in the file |
|---|---|---|---|---|
| Skill XP per tick of work | 0.035 | 0 to 0.5 | How fast working at a station trains Social or Intellectual, before the passion of the colonist. The default is the same as at the ground-penetrating scanner. An hour has 2,500 ticks. | `StationXpPerTick` |
| Listening to the radio for recreation: how often | 0.3 | 0 to 5 | How often colonists choose it in their free time, compared to other activities. A walk, a swim and skygazing have 1 each. 0 turns it off. | `ListenToRadioWeight` |

## Broadcasts

### Radio station

| Setting | Default | Range | What it does | Name in the file |
|---|---|---|---|---|
| Radio station: chance of an extra quest | 10% | 0% to 100% | Chance that a random quest from the storyteller brings another one along, while the colony has a radio station with power and a working tower. More stations don't raise it. 0 turns it off. | `RadioStationQuestBonus` |

### Backfires

| By quality | Poor | Normal | Good | Excellent | Masterwork | Legendary | Range | Name in the file |
|---|---|---|---|---|---|---|---|---|
| Chance that a broadcast backfires | 15% | 13% | 11% | 9% | 7% | 5% | 0% to 100% | `BackfireChance_Poor` to `BackfireChance_Legendary` |

| Setting | Default | Range | What it does | Name in the file |
|---|---|---|---|---|
| Goodwill lost when a broadcast backfires | 15 | 0 to 100 | For Call-In, Charity and Recruitment. It is lost with the faction the broadcast was aimed at, or else with a friendly one. | `BackfireGoodwillLoss` |

The Distress Broadcast never backfires. With 0% everywhere, no broadcast does.

### Goodwill Broadcast

| By quality | Poor | Normal | Good | Excellent | Masterwork | Legendary | Range | Name in the file |
|---|---|---|---|---|---|---|---|---|
| Goodwill gained | 2 | 4 | 5 | 7 | 8 | 10 | 1 to 100 | `Goodwill_Poor` to `Goodwill_Legendary` |

| Setting | Default | Range | What it does | Name in the file |
|---|---|---|---|---|
| Share lost when it backfires | 50% | 0% to 300% | How much of the gain in the table is lost instead. With 100%, a backfire costs as much as a success brings. | `GoodwillBackfireFactor` |

### Call-In Broadcast

| By quality | Poor | Normal | Good | Excellent | Masterwork | Legendary | Range | Name in the file |
|---|---|---|---|---|---|---|---|---|
| Chance of a second quest | 0% | 10% | 20% | 30% | 40% | 50% | 0% to 100% | `CallInSecondQuestChance_Poor` to `CallInSecondQuestChance_Legendary` |

The first quest is certain, unless the broadcast backfires.

### Charity Broadcast

| By quality | Poor | Normal | Good | Excellent | Masterwork | Legendary | Range | Name in the file |
|---|---|---|---|---|---|---|---|---|
| Lowest value of the gift | 12.5 | 37.5 | 50 | 62.5 | 81.25 | 100 | 0 to 5,000 | `CharityValueMin_Poor` to `CharityValueMin_Legendary` |
| Highest value of the gift | 37.5 | 75 | 93.75 | 112.5 | 150 | 187.5 | 0 to 5,000 | `CharityValueMax_Poor` to `CharityValueMax_Legendary` |

The value is in silver. If the lowest is above the highest, the lowest counts.

| Setting | Default | Range | What it does | Name in the file |
|---|---|---|---|---|
| Odds of silver | 60 | 0 to 100 | How likely the gift is silver, compared to the other three. | `CharitySilverWeight` |
| Odds of components | 20 | 0 to 100 | The same for components. | `CharityComponentWeight` |
| Odds of medicine | 10 | 0 to 100 | The same for medicine. | `CharityMedicineWeight` |
| Odds of meals | 10 | 0 to 100 | The same for survival meals. | `CharityMealWeight` |

Only the proportions count: 60, 20, 10 and 10 are the same as 6, 2, 1 and 1. Keep at least one above 0.

### Recruitment Broadcast

| By quality | Poor | Normal | Good | Excellent | Masterwork | Legendary | Range | Name in the file |
|---|---|---|---|---|---|---|---|---|
| Skill levels added | -3 | 0 | 1 | 2 | 4 | 5 | -20 to 20 | `RecruitmentSkillOffset_Poor` to `RecruitmentSkillOffset_Legendary` |

Added to every skill of the recruit. Negative values make them worse.

| Setting | Default | Range | What it does | Name in the file |
|---|---|---|---|---|
| Chance of the colony's ideoligion | 50% | 0% to 100% | Chance that the recruit already shares it. Only shown with Ideology. | `RecruitmentIdeologyMatchChance` |

### Distress Broadcast

| Setting | Default | Range | What it does | Name in the file |
|---|---|---|---|---|
| Chance that allies help | ×3 | ×1 to ×20 | How much likelier allies are to send free help while someone is calling. ×1 changes nothing. The normal chance is up to the storyteller, and is about 1% for each hour of high danger if every faction is an ally. | `DistressHelpFactor` |
| Rallying call: shooting accuracy | 2 | 0 to 20 | For colonists who hear the call over the intercom, in levels of the Shooting skill. The Careful Shooter trait has 5. | `RallyShootingAccuracy` |
| Rallying call: melee hit chance | 2 | 0 to 20 | The same in levels of the Melee skill. | `RallyMeleeHitChance` |
| Rallying call: aiming time saved | 10% | 0% to 90% | How much less time they need to aim. | `RallyAimingTime` |
| Rallying call: duration | 1 h | 0.5 h to 24 h | How long the bonus lasts after they last heard the call. | `RallyHours` |

## Listening

| Setting | Default | Range | What it does | Name in the file |
|---|---|---|---|---|
| How well slaves listen | 70% | 5% to 100% | Compared to a colonist with the same skill, both in speed and in the chance to notice a raid. The game slows down the work of slaves to 85% on top of this. 100% leaves only that. Only shown with Ideology. | `SlaveListeningFactor` |
| Automated listening post: how well it listens | 50% | 1% to 200% | Compared to a colonist who works at 100% speed, both in speed and in the chance to notice a raid. Only shown with Biotech. | `AutomatedListeningFactor` |
| Hostile Comms: chance to notice a raid | 90% | 0% to 100% | For a colonist who is listening when the raid is sent. Slaves and the automated listening post have this times their setting above. With 100%, a colonist never misses one. | `HostileCommsChance` |
| Hostile Comms: shortest delay | 6 h | 0.5 h to 72 h | How long a noticed raid is held back, at least. | `RaidDelayHoursMin` |
| Hostile Comms: longest delay | 12 h | 0.5 h to 72 h | And at most. If it is below the shortest, the shortest counts. | `RaidDelayHoursMax` |

## Intercom

### Announcements

| By quality | Poor | Normal | Good | Excellent | Masterwork | Legendary | Range | Name in the file |
|---|---|---|---|---|---|---|---|---|
| Chance that an announcement works | 60% | 70% | 80% | 85% | 90% | 95% | 0% to 100% | `IntercomSuccessChance_Poor` to `IntercomSuccessChance_Legendary` |

| Setting | Default | Range | What it does | Name in the file |
|---|---|---|---|---|
| Highest level | 5 | 1 to 10 | How many times an effect can build up. The values below are for each level, so a higher maximum also makes the strongest effect stronger. | `IntercomMaxLevel` |
| Time until a level is lost | 8 h | 1 h to 72 h | At the highest level, the effect lasts this long times the number of levels: 40 hours by default. | `IntercomHoursPerLevel` |
| Colonists come back below level | 4 | 1 to 10 | They only go to the station by themselves while the level is below this. They then stay until the highest level. Higher keeps the effect stronger, but costs more time. | `IntercomWorkBelowLevel` |
| Range in cells | 8.9 | 1.9 to 49.9 | How far the intercom station and every speaker can be heard. Walls don't matter. | `IntercomRadius` |

### Effects

All of these are for each level. Multiply by 5 for the strongest effect with the default highest level.

| Setting | Default | Range | What it does | Name in the file |
|---|---|---|---|---|
| Morning Show: mood | 1 | 0 to 10 | Points of mood for colonists. | `MoodPerLevel` |
| Motivational Speech: work speed | 2% | 0% to 50% | Global work speed of colonists. | `WorkSpeedPerLevel` |
| Soothing Sounds: mental break threshold | 2% | 0% to 10% | Taken off the mood below which a colonist can have a mental break. The Steadfast trait takes off 9%. | `MentalBreakPerLevel` |
| Daily Sermon: certainty per day | 1% | 0% to 20% | Added to what followers gain each day. A content colonist gains 2% by themselves. Only shown with Ideology. | `CertaintyPerDayPerLevel` |
| Daily Sermon: less certainty lost | 8% | 0% to 20% | How much less certainty they lose when someone tries to convert them. If the levels add up to 100%, they can't be converted that way. Only shown with Ideology. | `CertaintyLossPerLevel` |
| Suppress Slaves: suppression per day | 5% | 0% to 50% | Added to the suppression of slaves each day. It falls by 20% a day by itself. Only shown with Ideology. | `SuppressionPerDayPerLevel` |
| Suppress Slaves: highest suppression | 70% | 0% to 100% | The announcements don't raise it beyond this. Above it, they only slow or stop the fall. Wardens step in below 70%. Only shown with Ideology. | `SuppressSlavesMaxSuppression` |

## What can't be changed

A few things are in the mod's XML files instead. They are lists or rules, not numbers to turn up or down:

- Which quests each listening target can find: `Defs/RadioDefs/ListeningTargets.xml`.
- Which traits a good Recruitment Broadcast avoids: `Defs/RadioDefs/Broadcasts.xml`.
- The place of the work types in the Work tab: `Defs/WorkDefs/Work_Radio.xml`.

The rules about who can work where, and how many stations can be used at once, are fixed.

using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RimRadio
{
    /// <summary>Runs before the game derives blueprints and frames from the defs.</summary>
    [HarmonyPatch(typeof(DefGenerator), nameof(DefGenerator.GenerateImpliedDefs_PreResolve))]
    public static class DefGenerator_GenerateImpliedDefs_PreResolve_Patch
    {
        public static void Prefix()
        {
            DefPatches.ApplyBuildings();
            DefPatches.ApplyEffects();
        }
    }

    /// <summary>Copies RadioConstants onto the defs.</summary>
    public static class DefPatches
    {
        private static readonly AccessTools.FieldRef<CompProperties_Power, float> BasePowerConsumption =
            AccessTools.FieldRefAccess<CompProperties_Power, float>("basePowerConsumption");

        /// <summary>Costs, power and research. Only at startup: the game keeps copies of most of it.</summary>
        public static void ApplyBuildings()
        {
            foreach (ThingDef tower in RadioUtility.TowerDefs)
            {
                SetBuilding(tower, RadioConstants.RadioTower);
                SetPower(tower, RadioConstants.TowerPowerReceiving);
            }
            SetStations(RadioUtility.RadioStationDefs, RadioConstants.RadioStation);
            SetStations(RadioUtility.ListeningStationDefs, RadioConstants.ListeningStation);
            SetStations(RadioUtility.IntercomStationDefs, RadioConstants.IntercomStation);
            SetAdvanced(RadioDefOf.RR_GravRadioStation, RadioConstants.GravRadioStation);
            SetAdvanced(RadioDefOf.RR_GravListeningStation, RadioConstants.GravListeningStation);
            SetAdvanced(RadioDefOf.RR_GravIntercomStation, RadioConstants.GravIntercomStation);
            SetBuilding(RadioDefOf.RR_IntercomSpeaker, RadioConstants.IntercomSpeaker);
            SetPower(RadioDefOf.RR_IntercomSpeaker, RadioConstants.IntercomSpeakerPower, 0f);

            ThingDef post = RadioDefOf.RR_AutomatedListeningPost;
            if (post != null)
            {
                SetAdvanced(post, RadioConstants.AutomatedListeningPost);
                SetPower(post, RadioConstants.AutomatedListeningPostPower);
                AddCost(post, RadioDefOf.SubcoreHigh, RadioConstants.AutomatedListeningPost.HighSubcores);
            }

            RadioDefOf.RR_BroadcastingBasics.baseCost = RadioConstants.BroadcastingBasicsResearchCost;
            RadioDefOf.RR_RadioCommunications.baseCost = RadioConstants.RadioCommunicationsResearchCost;
        }

        /// <summary>Everything else that is kept on a def. Again whenever the player changes the settings.</summary>
        public static void ApplyEffects()
        {
            SetPace(RadioUtility.RadioStationDefs, RadioConstants.RadioStation);
            SetPace(RadioUtility.ListeningPostDefs, RadioConstants.ListeningStation);
            SetPace(RadioUtility.IntercomStationDefs, RadioConstants.IntercomStation);
            foreach (ThingDef speaker in RadioUtility.IntercomSpeakerDefs)
            {
                speaker.specialDisplayRadius = RadioConstants.IntercomRadius;
            }

            SetBuff(RadioDefOf.RR_RaisedMood);
            SetBuff(RadioDefOf.RR_WorkDrive, StatDefOf.WorkSpeedGlobal, RadioConstants.WorkSpeedPerLevel);
            SetBuff(RadioDefOf.RR_CalmVoices, StatDefOf.MentalBreakThreshold, -RadioConstants.MentalBreakPerLevel);
            // The stat is null without Ideology.
            SetBuff(RadioDefOf.RR_StrengthenedFaith, StatDefOf.CertaintyLossFactor, -RadioConstants.CertaintyLossPerLevel);
            SetBuff(RadioDefOf.RR_SuppressedSlave);
            SetThought(RadioDefOf.RR_RaisedMoodThought, RadioConstants.MoodPerLevel);
            SetRally(RadioDefOf.RR_RallyingCall);
            RadioDefOf.RR_ListenToRadio.baseChance = RadioConstants.ListenToRadioWeight;
        }

        private static void SetStations(IEnumerable<ThingDef> defs, StationValues values)
        {
            foreach (ThingDef def in defs)
            {
                SetBuilding(def, values);
                SetPower(def, values.PowerInUse, RadioConstants.StationPowerIdle);
            }
        }

        private static void SetPace(IEnumerable<ThingDef> defs, StationValues values)
        {
            foreach (ThingDef def in defs)
            {
                CompProperties_Scanner scanner = def.GetCompProperties<CompProperties_Scanner>();
                scanner.scanFindMtbDays = values.AverageHours / GenDate.HoursPerDay;
                scanner.scanFindGuaranteedDays = values.GuaranteedHours / GenDate.HoursPerDay;
            }
        }

        /// <summary>One stage per level. The severity is the level.</summary>
        private static void SetBuff(HediffDef def, StatDef stat = null, float perLevel = 0f)
        {
            def.CompProps<HediffCompProperties_Disappears>().disappearsAfterTicks = new IntRange(Intercom.TicksPerLevel, Intercom.TicksPerLevel);
            def.initialSeverity = 1f;
            def.maxSeverity = RadioConstants.IntercomMaxLevel;
            // The mood one shows up as a thought instead.
            bool visible = def.stages.NullOrEmpty() || def.stages[0].becomeVisible;
            def.stages = Enumerable.Range(1, RadioConstants.IntercomMaxLevel).Select(level => new HediffStage
            {
                minSeverity = level,
                label = level + "/" + RadioConstants.IntercomMaxLevel,
                becomeVisible = visible,
                statOffsets = stat == null ? null : new List<StatModifier> { new StatModifier { stat = stat, value = perLevel * level } }
            }).ToList();
        }

        private static void SetRally(HediffDef def)
        {
            int duration = (int)(RadioConstants.RallyHours * GenDate.TicksPerHour);
            def.CompProps<HediffCompProperties_Disappears>().disappearsAfterTicks = new IntRange(duration, duration);
            def.stages = new List<HediffStage>
            {
                new HediffStage
                {
                    statOffsets = new List<StatModifier>
                    {
                        new StatModifier { stat = StatDefOf.ShootingAccuracyPawn, value = RadioConstants.RallyShootingAccuracy },
                        new StatModifier { stat = StatDefOf.MeleeHitChance, value = RadioConstants.RallyMeleeHitChance },
                        new StatModifier { stat = StatDefOf.AimingDelayFactor, value = -RadioConstants.RallyAimingTime }
                    }
                }
            };
        }

        /// <summary>Repeats the one stage in the XML, which has the translated text, for every level.</summary>
        private static void SetThought(ThoughtDef def, float moodPerLevel)
        {
            ThoughtStage text = def.stages[0];
            def.stages = Enumerable.Range(1, RadioConstants.IntercomMaxLevel).Select(level => new ThoughtStage
            {
                label = text.label,
                description = text.description,
                baseMoodEffect = moodPerLevel * level
            }).ToList();
        }

        private static void SetBuilding(ThingDef def, BuildingValues values)
        {
            def.costList = new List<ThingDefCountClass>();
            AddCost(def, ThingDefOf.Steel, values.Steel);
            AddCost(def, ThingDefOf.ComponentIndustrial, values.Components);
            def.constructionSkillPrerequisite = values.ConstructionSkill;
            def.SetStatBaseValue(StatDefOf.WorkToBuild, values.WorkToBuild);
            def.SetStatBaseValue(StatDefOf.MaxHitPoints, values.HitPoints);
        }

        /// <summary>The def is null without its DLC.</summary>
        private static void SetAdvanced(ThingDef def, AdvancedValues values)
        {
            if (def != null)
            {
                SetBuilding(def, values);
                AddCost(def, ThingDefOf.ComponentSpacer, values.AdvancedComponents);
            }
        }

        private static void AddCost(ThingDef def, ThingDef material, int count)
        {
            if (count > 0)
            {
                def.costList.Add(new ThingDefCountClass(material, count));
            }
        }

        private static void SetPower(ThingDef def, float inUse, float idle = -1f)
        {
            CompProperties_Power power = def.GetCompProperties<CompProperties_Power>();
            BasePowerConsumption(power) = inUse;
            power.idlePowerDraw = idle;
        }
    }
}

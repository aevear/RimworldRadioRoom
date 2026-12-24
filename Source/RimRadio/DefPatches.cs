using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RimRadio
{
    /// <summary>Copies RadioConstants onto the defs, before the game derives blueprints and frames from them.</summary>
    [HarmonyPatch(typeof(DefGenerator), nameof(DefGenerator.GenerateImpliedDefs_PreResolve))]
    public static class DefGenerator_GenerateImpliedDefs_PreResolve_Patch
    {
        private static readonly AccessTools.FieldRef<CompProperties_Power, float> BasePowerConsumption =
            AccessTools.FieldRefAccess<CompProperties_Power, float>("basePowerConsumption");

        public static void Prefix()
        {
            SetTower(RadioDefOf.RR_RadioTower);
            SetStation(RadioDefOf.RR_RadioStation, RadioConstants.RadioStation);
            SetStation(RadioDefOf.RR_ListeningStation, RadioConstants.ListeningStation);
            SetStation(RadioDefOf.RR_IntercomStation, RadioConstants.IntercomStation);
            if (ModsConfig.OdysseyActive)
            {
                SetTower(RadioDefOf.RR_GravRadioTower);
                SetStation(RadioDefOf.RR_GravRadioStation, RadioConstants.RadioStation);
                SetStation(RadioDefOf.RR_GravListeningStation, RadioConstants.ListeningStation);
                SetStation(RadioDefOf.RR_GravIntercomStation, RadioConstants.IntercomStation);
            }

            SetBuilding(RadioDefOf.RR_IntercomSpeaker, RadioConstants.IntercomSpeaker);
            SetPower(RadioDefOf.RR_IntercomSpeaker, RadioConstants.IntercomSpeakerPower);
            foreach (ThingDef speaker in RadioUtility.IntercomSpeakerDefs)
            {
                speaker.specialDisplayRadius = RadioConstants.IntercomRadius;
            }

            SetBuff(RadioDefOf.RR_RaisedMood);
            SetBuff(RadioDefOf.RR_WorkDrive, StatDefOf.WorkSpeedGlobal, RadioConstants.WorkSpeedPerLevel);
            SetBuff(RadioDefOf.RR_CalmVoices, StatDefOf.MentalBreakThreshold, -RadioConstants.MentalBreakPerLevel);
            SetBuff(RadioDefOf.RR_SettledDisputes);
            // The stat is null without Ideology.
            SetBuff(RadioDefOf.RR_StrengthenedFaith, StatDefOf.CertaintyLossFactor, -RadioConstants.CertaintyLossPerLevel);
            SetBuff(RadioDefOf.RR_SuppressedSlave);
            SetThought(RadioDefOf.RR_RaisedMoodThought, moodPerLevel: RadioConstants.MoodPerLevel);
            SetThought(RadioDefOf.RR_SettledDisputesThought, opinionPerLevel: RadioConstants.OpinionPerLevel);
            SetRally(RadioDefOf.RR_RallyingCall);

            RadioDefOf.RR_BroadcastingBasics.baseCost = RadioConstants.BroadcastingBasicsResearchCost;
            RadioDefOf.RR_RadioCommunications.baseCost = RadioConstants.RadioCommunicationsResearchCost;
            RadioDefOf.RR_ListenToRadio.baseChance = RadioConstants.ListenToRadioWeight;
        }

        private static void SetTower(ThingDef def)
        {
            SetBuilding(def, RadioConstants.RadioTower);
            SetPower(def, RadioConstants.TowerPowerReceiving);
        }

        private static void SetStation(ThingDef def, StationValues values)
        {
            SetBuilding(def, values);
            SetPower(def, RadioConstants.StationPowerInUse, RadioConstants.StationPowerIdle);
            CompProperties_Scanner scanner = def.GetCompProperties<CompProperties_Scanner>();
            scanner.scanFindMtbDays = values.AverageDays;
            scanner.scanFindGuaranteedDays = values.GuaranteedDays;
        }

        /// <summary>One stage per level. The severity is the level.</summary>
        private static void SetBuff(HediffDef def, StatDef stat = null, float perLevel = 0f)
        {
            def.CompProps<HediffCompProperties_Disappears>().disappearsAfterTicks = new IntRange(Intercom.TicksPerLevel, Intercom.TicksPerLevel);
            def.initialSeverity = 1f;
            def.maxSeverity = RadioConstants.IntercomMaxLevel;
            // The mood and opinion ones show up as thoughts instead.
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
        private static void SetThought(ThoughtDef def, float moodPerLevel = 0f, float opinionPerLevel = 0f)
        {
            ThoughtStage text = def.stages[0];
            def.stages = Enumerable.Range(1, RadioConstants.IntercomMaxLevel).Select(level => new ThoughtStage
            {
                label = text.label,
                labelSocial = text.labelSocial,
                description = text.description,
                baseMoodEffect = moodPerLevel * level,
                baseOpinionOffset = opinionPerLevel * level
            }).ToList();
        }

        private static void SetBuilding(ThingDef def, BuildingValues values)
        {
            def.costList = new List<ThingDefCountClass>
            {
                new ThingDefCountClass(ThingDefOf.Steel, values.Steel)
            };
            if (values.Components > 0)
            {
                def.costList.Add(new ThingDefCountClass(ThingDefOf.ComponentIndustrial, values.Components));
            }
            def.constructionSkillPrerequisite = values.ConstructionSkill;
            def.SetStatBaseValue(StatDefOf.WorkToBuild, values.WorkToBuild);
            def.SetStatBaseValue(StatDefOf.MaxHitPoints, values.HitPoints);
        }

        private static void SetPower(ThingDef def, float inUse, float idle = -1f)
        {
            CompProperties_Power power = def.GetCompProperties<CompProperties_Power>();
            BasePowerConsumption(power) = inUse;
            power.idlePowerDraw = idle;
        }
    }
}

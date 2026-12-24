using System.Collections.Generic;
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
            if (ModsConfig.OdysseyActive)
            {
                SetTower(RadioDefOf.RR_GravRadioTower);
                SetStation(RadioDefOf.RR_GravRadioStation, RadioConstants.RadioStation);
                SetStation(RadioDefOf.RR_GravListeningStation, RadioConstants.ListeningStation);
            }

            RadioDefOf.RR_BroadcastingBasics.baseCost = RadioConstants.BroadcastingBasicsResearchCost;
            RadioDefOf.RR_RadioCommunications.baseCost = RadioConstants.RadioCommunicationsResearchCost;
            RadioDefOf.RR_ListenToRadio.baseChance = RadioConstants.ListenToRadioWeight;
        }

        private static void SetTower(ThingDef def)
        {
            SetBuilding(def, RadioConstants.RadioTower);
            SetPower(def, RadioConstants.TowerPowerReceiving);
        }

        private static void SetStation(ThingDef def, BuildingValues values)
        {
            SetBuilding(def, values);
            SetPower(def, RadioConstants.StationPowerInUse, RadioConstants.StationPowerIdle);
            CompProperties_Scanner scanner = def.GetCompProperties<CompProperties_Scanner>();
            scanner.scanFindMtbDays = RadioConstants.StationAverageDays;
            scanner.scanFindGuaranteedDays = RadioConstants.StationGuaranteedDays;
        }

        private static void SetBuilding(ThingDef def, BuildingValues values)
        {
            def.costList = new List<ThingDefCountClass>
            {
                new ThingDefCountClass(ThingDefOf.Steel, values.Steel),
                new ThingDefCountClass(ThingDefOf.ComponentIndustrial, values.Components)
            };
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

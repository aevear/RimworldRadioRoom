using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RadioRoom
{
    /// <summary>Copies RadioConstants onto the defs, before the game derives blueprints and frames from them.</summary>
    [HarmonyPatch(typeof(DefGenerator), nameof(DefGenerator.GenerateImpliedDefs_PreResolve))]
    public static class DefGenerator_GenerateImpliedDefs_PreResolve_Patch
    {
        private static readonly AccessTools.FieldRef<CompProperties_Power, float> BasePowerConsumption =
            AccessTools.FieldRefAccess<CompProperties_Power, float>("basePowerConsumption");

        public static void Prefix()
        {
            SetBuilding(RadioDefOf.RR_RecordingBooth, RadioConstants.RecordingBooth);
            SetBuilding(RadioDefOf.RR_RadioTower, RadioConstants.RadioTower);
            SetBuilding(RadioDefOf.RR_RadioShowDatabase, RadioConstants.ShowDatabase);
            SetBuilding(RadioDefOf.RR_RadioStation, RadioConstants.RadioStation);

            SetPower(RadioDefOf.RR_RecordingBooth, RadioConstants.BoothPowerInUse, RadioConstants.BoothPowerIdle);
            SetPower(RadioDefOf.RR_RadioStation, RadioConstants.StationPowerInUse, RadioConstants.StationPowerIdle);
            SetPower(RadioDefOf.RR_RadioTower, RadioConstants.TowerPowerReceiving);

            if (ModsConfig.OdysseyActive)
            {
                SetBuilding(RadioDefOf.RR_GravRecordingBooth, RadioConstants.RecordingBooth);
                SetBuilding(RadioDefOf.RR_GravRadioTower, RadioConstants.RadioTower);
                SetBuilding(RadioDefOf.RR_GravRadioStation, RadioConstants.RadioStation);

                SetPower(RadioDefOf.RR_GravRecordingBooth, RadioConstants.BoothPowerInUse, RadioConstants.BoothPowerIdle);
                SetPower(RadioDefOf.RR_GravRadioStation, RadioConstants.StationPowerInUse, RadioConstants.StationPowerIdle);
                SetPower(RadioDefOf.RR_GravRadioTower, RadioConstants.TowerPowerReceiving);
            }

            RadioDefOf.RR_BroadcastingBasics.baseCost = RadioConstants.BroadcastingBasicsResearchCost;
            RadioDefOf.RR_RadioCommunications.baseCost = RadioConstants.RadioCommunicationsResearchCost;

            foreach (BroadcastDef broadcast in DefDatabase<BroadcastDef>.AllDefs)
            {
                broadcast.showDef.stackLimit = RadioConstants.ItemStackLimit;
                broadcast.showDef.SetStatBaseValue(StatDefOf.MarketValue, RadioConstants.ItemMarketValue);
                broadcast.showDef.SetStatBaseValue(StatDefOf.MaxHitPoints, RadioConstants.ItemHitPoints);
                SetRecipe(broadcast.recipeDef);
            }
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

        private static void SetRecipe(RecipeDef recipe)
        {
            recipe.workAmount = RadioConstants.RecordingWork;
            // Vanilla teaches 0.1 XP per tick of work, times this factor.
            recipe.workSkillLearnFactor = RadioConstants.RecordingXp / (RadioConstants.RecordingWork * 0.1f);
            recipe.ingredients = new List<IngredientCount>
            {
                Ingredient(ThingDefOf.Steel, RadioConstants.RecordingSteel),
                Ingredient(ThingDefOf.ComponentIndustrial, RadioConstants.RecordingComponents)
            };
        }

        private static IngredientCount Ingredient(ThingDef def, int count)
        {
            IngredientCount ingredient = new IngredientCount();
            ingredient.filter.SetAllow(def, true);
            ingredient.SetBaseCount(count);
            return ingredient;
        }
    }
}

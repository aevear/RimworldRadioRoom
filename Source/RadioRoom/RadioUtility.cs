using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RadioRoom
{
    public static class RadioUtility
    {
        public static RadioTuningDef Tuning => RadioDefOf.RR_Tuning;

        public static bool IdeologyMatters => ModsConfig.IdeologyActive && !Find.IdeoManager.classicMode;

        public static float ForQuality(this SimpleCurve curve, QualityCategory quality)
        {
            return curve?.Evaluate((int)quality) ?? 0f;
        }

        public static bool InRadioRange(Vector3 a, Vector3 b)
        {
            return (a - b).MagnitudeHorizontalSquared() <= Tuning.linkRadius * Tuning.linkRadius;
        }

        /// <summary>The map's working radio tower. If there are somehow several, only the first counts.</summary>
        public static CompRadioTower TowerOn(Map map)
        {
            return map?.listerBuildings.AllBuildingsColonistOfDef(RadioDefOf.RR_RadioTower).FirstOrDefault()?.TryGetComp<CompRadioTower>();
        }

        public static IEnumerable<Faction> VisibleFactions()
        {
            return Find.FactionManager.AllFactionsVisible.Where(f => !f.IsPlayer && !f.defeated && !f.temporary);
        }

        public static IEnumerable<Faction> FriendlyFactions(int minGoodwill = -100)
        {
            return VisibleFactions().Where(f => f.HasGoodwill && !f.HostileTo(Faction.OfPlayer) && f.PlayerGoodwill >= minGoodwill);
        }

        /// <summary>Changes goodwill quietly and returns the change that was applied, for use in a letter.</summary>
        public static int ChangeGoodwill(Faction faction, int amount)
        {
            int before = faction.PlayerGoodwill;
            faction.TryAffectGoodwillWith(Faction.OfPlayer, amount, canSendMessage: false, canSendHostilityLetter: true, RadioDefOf.RR_RadioShow);
            return faction.PlayerGoodwill - before;
        }

        /// <summary>Queues a raid a few hours from now. A null faction lets the game pick one.</summary>
        public static bool QueueRaid(Map map, Faction faction, float pointsFactor = 1f)
        {
            if (!Find.Storyteller.difficulty.allowBigThreats)
            {
                return false;
            }
            IncidentParms parms = StorytellerUtility.DefaultParmsNow(IncidentCategoryDefOf.ThreatBig, map);
            parms.faction = faction;
            parms.points *= pointsFactor;
            if (faction != null)
            {
                parms.points = Mathf.Max(parms.points, faction.def.MinPointsToGeneratePawnGroup(PawnGroupKindDefOf.Combat));
            }
            parms.forced = true;
            int delay = Mathf.RoundToInt(Tuning.raidDelayHours.RandomInRange * GenDate.TicksPerHour);
            return Find.Storyteller.incidentQueue.Add(IncidentDefOf.RaidEnemy, Find.TickManager.TicksGame + delay, parms, GenDate.TicksPerDay);
        }

        public static bool QueueMechRaid(Map map)
        {
            Faction mechs = Faction.OfMechanoids;
            return mechs != null && !mechs.deactivated && QueueRaid(map, mechs);
        }

        public static bool TryGiveExtraQuest()
        {
            // Random quests target the world, not a map.
            IncidentDef def = IncidentDefOf.GiveQuest_Random;
            IncidentParms parms = StorytellerUtility.DefaultParmsNow(def.category, Find.World);
            return def.Worker.CanFireNow(parms) && def.Worker.TryExecute(parms);
        }
    }
}

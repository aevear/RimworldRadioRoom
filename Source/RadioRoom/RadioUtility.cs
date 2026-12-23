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
        public static bool IdeologyMatters => ModsConfig.IdeologyActive && !Find.IdeoManager.classicMode;

        public static bool InRadioRange(Vector3 a, Vector3 b)
        {
            return (a - b).MagnitudeHorizontalSquared() <= RadioConstants.LinkRadius * RadioConstants.LinkRadius;
        }

        /// <summary>The radio tower and its gravship variant, if Odyssey is active.</summary>
        public static IEnumerable<ThingDef> TowerDefs => new[] { RadioDefOf.RR_RadioTower, RadioDefOf.RR_GravRadioTower }.Where(d => d != null);

        /// <summary>The radio station and its gravship variant, if Odyssey is active.</summary>
        public static IEnumerable<ThingDef> StationDefs => new[] { RadioDefOf.RR_RadioStation, RadioDefOf.RR_GravRadioStation }.Where(d => d != null);

        public static IEnumerable<Building> ColonistBuildings(Map map, IEnumerable<ThingDef> defs)
        {
            // The game reuses one list for every call, so copy it.
            return defs.SelectMany(d => map.listerBuildings.AllBuildingsColonistOfDef(d).ToList());
        }

        /// <summary>The map's working radio tower. A gravship can land its own next to another, but only the first counts, and the base's comes first.</summary>
        public static CompRadioTower TowerOn(Map map)
        {
            return map == null ? null : ColonistBuildings(map, TowerDefs).FirstOrDefault()?.TryGetComp<CompRadioTower>();
        }

        public static bool InSpace(Map map)
        {
            return map.Tile.Valid && map.Tile.LayerDef.isSpace;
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
            parms.points *= pointsFactor;
            float points = parms.points;
            if (faction != null)
            {
                parms.points = Mathf.Max(points, faction.def.MinPointsToGeneratePawnGroup(PawnGroupKindDefOf.Combat));
                // Most factions can't reach orbit. Desperate skips the storyteller's own limits, such as the first day mechanoids may raid.
                if (InSpace(map) && !((IncidentWorker_RaidEnemy)IncidentDefOf.RaidEnemy.Worker).FactionCanBeGroupSource(faction, parms, desperate: true))
                {
                    faction = null;
                    parms.points = points;
                }
            }
            parms.faction = faction;
            parms.forced = true;
            int delay = Mathf.RoundToInt(Rand.Range(RadioConstants.RaidDelayHoursMin, RadioConstants.RaidDelayHoursMax) * GenDate.TicksPerHour);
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

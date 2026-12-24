using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RimRadio
{
    public static class RadioUtility
    {
        public static bool IdeologyMatters => ModsConfig.IdeologyActive && !Find.IdeoManager.classicMode;

        // Each building and its gravship variant, if Odyssey is active.
        public static IEnumerable<ThingDef> TowerDefs => new[] { RadioDefOf.RR_RadioTower, RadioDefOf.RR_GravRadioTower }.Where(d => d != null);

        public static IEnumerable<ThingDef> RadioStationDefs => new[] { RadioDefOf.RR_RadioStation, RadioDefOf.RR_GravRadioStation }.Where(d => d != null);

        public static IEnumerable<ThingDef> ListeningStationDefs => new[] { RadioDefOf.RR_ListeningStation, RadioDefOf.RR_GravListeningStation }.Where(d => d != null);

        public static IEnumerable<ThingDef> IntercomStationDefs => new[] { RadioDefOf.RR_IntercomStation, RadioDefOf.RR_GravIntercomStation }.Where(d => d != null);

        /// <summary>Everything the intercom can be heard from.</summary>
        public static IEnumerable<ThingDef> IntercomSpeakerDefs => IntercomStationDefs.Append(RadioDefOf.RR_IntercomSpeaker);

        /// <summary>The station itself and its gravship variant.</summary>
        public static IEnumerable<ThingDef> VariantsOf(ThingDef station)
        {
            return new[] { RadioStationDefs, ListeningStationDefs, IntercomStationDefs }.First(defs => defs.Contains(station));
        }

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

        /// <summary>Whether the map's tower is on the air right now.</summary>
        public static bool TransmittingOn(Map map)
        {
            CompRadioTower tower = TowerOn(map);
            return tower != null && tower.Working && tower.Transmitting;
        }

        public static bool InSpace(Map map)
        {
            return map.Tile.Valid && map.Tile.LayerDef.isSpace;
        }

        public static IEnumerable<Faction> VisibleFactions()
        {
            return Find.FactionManager.AllFactionsVisible.Where(f => !f.IsPlayer && !f.defeated && !f.temporary);
        }

        public static IEnumerable<Faction> FriendlyFactions()
        {
            return VisibleFactions().Where(f => f.HasGoodwill && !f.HostileTo(Faction.OfPlayer));
        }

        public static bool HasAlly => VisibleFactions().Any(f => f.PlayerRelationKind == FactionRelationKind.Ally);

        /// <summary>Changes goodwill quietly and returns the change that was applied, for use in a letter.</summary>
        public static int ChangeGoodwill(Faction faction, int amount)
        {
            int before = faction.PlayerGoodwill;
            faction.TryAffectGoodwillWith(Faction.OfPlayer, amount, canSendMessage: false, canSendHostilityLetter: true, RadioDefOf.RR_RadioShow);
            return faction.PlayerGoodwill - before;
        }

        /// <summary>Queues a raid a few hours from now. A null faction lets the game pick one.</summary>
        public static bool QueueRaid(Map map, Faction faction)
        {
            if (!Find.Storyteller.difficulty.allowBigThreats)
            {
                return false;
            }
            IncidentParms parms = StorytellerUtility.DefaultParmsNow(IncidentCategoryDefOf.ThreatBig, map);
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
    }
}

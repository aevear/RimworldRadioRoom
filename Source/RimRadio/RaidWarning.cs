using System;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimRadio
{
    /// <summary>
    /// Hostile Comms: if someone on the map is listening for raids, the next one is usually announced and arrives some hours later.
    /// It causes no raids of its own.
    /// </summary>
    [HarmonyPatch(typeof(IncidentWorker_RaidEnemy), "TryExecuteWorker")]
    public static class IncidentWorker_RaidEnemy_TryExecuteWorker_Patch
    {
        private static readonly Func<IncidentWorker_RaidEnemy, IncidentParms, bool> TryResolveRaidFaction =
            AccessTools.MethodDelegate<Func<IncidentWorker_RaidEnemy, IncidentParms, bool>>(AccessTools.Method(typeof(IncidentWorker_RaidEnemy), "TryResolveRaidFaction"));

        public static bool Prefix(IncidentWorker_RaidEnemy __instance, IncidentParms parms, ref bool __result)
        {
            // Raids from quests and raids already held back here are forced.
            if (__instance.def != IncidentDefOf.RaidEnemy || parms.forced || parms.quest != null || parms.silent || !(parms.target is Map map))
            {
                return true;
            }
            if (!Rand.Chance(CompListeningStation.RaidNoticeChanceOn(map)) || !WalksIn(__instance, parms))
            {
                return true;
            }
            parms.forced = true;
            int delay = Mathf.RoundToInt(Rand.Range(RadioConstants.RaidDelayHoursMin, RadioConstants.RaidDelayHoursMax) * GenDate.TicksPerHour);
            Find.Storyteller.incidentQueue.Add(__instance.def, Find.TickManager.TicksGame + delay, parms, GenDate.TicksPerDay);
            RadioUtility.TowerOn(map)?.WarnOfRaid(parms.faction, delay);
            __result = true;
            return false;
        }

        /// <summary>
        /// Whether the raid comes from a faction or mechanoids, and not by drop pod. Decides both the way the game would have a moment later,
        /// and leaves the result in the parms, so the raid is the same whether or not it is held back.
        /// </summary>
        private static bool WalksIn(IncidentWorker_RaidEnemy worker, IncidentParms parms)
        {
            if (!TryResolveRaidFaction(worker, parms) || !(parms.faction.def.humanlikeFaction || parms.faction == Faction.OfMechanoids))
            {
                return false;
            }
            worker.ResolveRaidStrategy(parms, parms.pawnGroupKind ?? PawnGroupKindDefOf.Combat);
            if (parms.raidArrivalMode == null && !worker.TryResolveRaidArriveMode(parms))
            {
                return false;
            }
            return parms.raidArrivalMode.walkIn || parms.raidArrivalMode == PawnsArrivalModeDefOf.EmergeFromWater;
        }
    }
}

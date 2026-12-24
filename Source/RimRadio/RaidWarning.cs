using System;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimRadio
{
    /// <summary>
    /// Loose Lips: if the map's radio tower has a warning stored, the next raid is announced now and arrives some hours later.
    /// It causes no raids of its own.
    /// </summary>
    [HarmonyPatch(typeof(IncidentWorker_RaidEnemy), "TryExecuteWorker")]
    public static class IncidentWorker_RaidEnemy_TryExecuteWorker_Patch
    {
        private static readonly Func<IncidentWorker_RaidEnemy, IncidentParms, bool> TryResolveRaidFaction =
            AccessTools.MethodDelegate<Func<IncidentWorker_RaidEnemy, IncidentParms, bool>>(AccessTools.Method(typeof(IncidentWorker_RaidEnemy), "TryResolveRaidFaction"));

        public static bool Prefix(IncidentWorker_RaidEnemy __instance, IncidentParms parms, ref bool __result)
        {
            // Raids from quests, raids the radio provoked and raids already held back here are forced.
            if (__instance.def != IncidentDefOf.RaidEnemy || parms.forced || parms.quest != null || parms.silent || !(parms.target is Map map))
            {
                return true;
            }
            CompRadioTower tower = RadioUtility.TowerOn(map);
            if (tower == null || !TryResolveRaidFaction(__instance, parms) || !tower.TryUseRaidWarning())
            {
                return true;
            }
            parms.forced = true;
            int delay = Mathf.RoundToInt(Rand.Range(RadioConstants.RaidWarningHoursMin, RadioConstants.RaidWarningHoursMax) * GenDate.TicksPerHour);
            Find.Storyteller.incidentQueue.Add(__instance.def, Find.TickManager.TicksGame + delay, parms, GenDate.TicksPerDay);
            tower.WarnOfRaid(parms.faction, delay);
            __result = true;
            return false;
        }
    }
}

using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RimRadio
{
    /// <summary>
    /// Distress Broadcast: while someone is calling, allies are likelier to send the free help they sometimes send anyway.
    /// The vanilla storyteller spreads that help over the year. This adds a second, separate chance on top, sized so that both
    /// together come to DistressHelpFactor. All of the vanilla conditions still apply.
    /// </summary>
    [HarmonyPatch(typeof(StorytellerComp_FactionInteraction), nameof(StorytellerComp_FactionInteraction.MakeIntervalIncidents))]
    public static class StorytellerComp_FactionInteraction_MakeIntervalIncidents_Patch
    {
        // The storyteller asks its comps this often.
        private const float IntervalDays = 1000f / GenDate.TicksPerDay;

        public static IEnumerable<FiringIncident> Postfix(IEnumerable<FiringIncident> __result, StorytellerComp_FactionInteraction __instance, IIncidentTarget target)
        {
            bool sent = false;
            foreach (FiringIncident incident in __result)
            {
                sent = true;
                yield return incident;
            }
            StorytellerCompProperties_FactionInteraction props = (StorytellerCompProperties_FactionInteraction)__instance.props;
            if (sent || props.incident != IncidentDefOf.RaidFriendly || !(target is Map map))
            {
                yield break;
            }
            float extra = CompRadioStation.CallingForHelpOn(map) ? RadioConstants.DistressHelpFactor - 1f : 0f;
            if (extra <= 0f || map.dangerWatcher.DangerRating < props.minDanger || map.wealthWatcher.WealthTotal < props.minWealth)
            {
                yield break;
            }
            // Otherwise, several groups could turn up for one fight.
            if (map.StoryState.lastFireTicks.TryGetValue(props.incident, out int lastTick) && Find.TickManager.TicksGame - lastTick < props.minSpacingDays * GenDate.TicksPerDay)
            {
                yield break;
            }
            float perInterval = props.baseIncidentsPerYear * StorytellerUtility.AllyIncidentFraction(props.fullAlliesOnly) / GenDate.DaysPerYear * IntervalDays;
            if (!Rand.Chance(perInterval * extra))
            {
                yield break;
            }
            IncidentParms parms = __instance.GenerateParms(props.incident.category, target);
            if (props.incident.Worker.CanFireNow(parms))
            {
                yield return new FiringIncident(props.incident, __instance, parms);
            }
        }
    }
}

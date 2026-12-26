using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RimRadio
{
    /// <summary>
    /// The radio station's passive bonus: while the colony has one that works, every random quest from the storyteller has a chance
    /// to bring another one along. The quests from listening and broadcasts don't come from the storyteller, so they don't count.
    /// </summary>
    [HarmonyPatch(typeof(IncidentWorker_GiveQuest), "TryExecuteWorker")]
    public static class IncidentWorker_GiveQuest_TryExecuteWorker_Patch
    {
        public static void Postfix(IncidentWorker_GiveQuest __instance, bool __result)
        {
            if (__result && __instance.def == IncidentDefOf.GiveQuest_Random && Rand.Chance(RadioConstants.RadioStationQuestBonus)
                && ReceivingAnywhere())
            {
                RadioUtility.GiveRandomQuest("RR_DiscoveredByStation".Translate());
            }
        }

        private static bool ReceivingAnywhere()
        {
            return Find.Maps.SelectMany(m => RadioUtility.StationsOn<CompRadioStation>(m)).Any(s => s.Receiving);
        }
    }
}

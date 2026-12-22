using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RadioRoom
{
    /// <summary>Calls an orbital trader or a caravan from the list in RadioConstants.</summary>
    public class BroadcastWorker_Trade : BroadcastWorker
    {
        // The game's own check for slavers and royal permits.
        private static readonly Func<IncidentWorker_TraderCaravanArrival, TraderKindDef, Map, Faction, float> CaravanCommonality =
            AccessTools.MethodDelegate<Func<IncidentWorker_TraderCaravanArrival, TraderKindDef, Map, Faction, float>>(
                AccessTools.Method(typeof(IncidentWorker_TraderCaravanArrival), "TraderKindCommonality"));

        public override float BaseDailyChance => RadioConstants.TradeBaseDailyChance;

        protected override float PlayChance(QualityCategory quality)
        {
            return RadioConstants.TradePlayedChance[quality];
        }

        public override AcceptanceReport CanHappenNow(Map map, bool fromTower)
        {
            // What a poor broadcast can call, any broadcast can.
            return Traders(map, QualityCategory.Poor).Any() ? AcceptanceReport.WasAccepted : new AcceptanceReport("RR_NoTrader".Translate());
        }

        protected override void Succeed(Map map, QualityCategory quality, Faction faction, bool fromTower)
        {
            List<(IncidentDef incident, IncidentParms parms, float weight)> traders = Traders(map, quality).ToList();
            while (traders.TryRandomElementByWeight(t => t.weight, out var trader))
            {
                // The trader letter is the vanilla one, so say why they turned up.
                if (trader.incident.Worker.TryExecute(trader.parms))
                {
                    Messages.Message("RR_TraderAnswered".Translate(def.label, trader.parms.traderKind.label), MessageTypeDefOf.PositiveEvent);
                    return;
                }
                traders.Remove(trader);
            }
            Messages.Message("RR_NobodyAnswered".Translate(def.LabelCap), MessageTypeDefOf.NeutralEvent);
        }

        protected override void Backfire(Map map, QualityCategory quality, Faction faction, bool fromTower)
        {
            OffendFriend();
        }

        private static IEnumerable<(IncidentDef incident, IncidentParms parms, float weight)> Traders(Map map, QualityCategory quality)
        {
            foreach (TraderOption option in RadioConstants.TradeTraders)
            {
                TraderKindDef kind = DefDatabase<TraderKindDef>.GetNamedSilentFail(option.TraderKind);
                if (kind == null || option.Weight <= 0f || (quality < option.MinQuality && option.MinQuality > QualityCategory.Poor))
                {
                    continue;
                }
                IncidentDef incident = kind.orbital ? IncidentDefOf.OrbitalTraderArrival : IncidentDefOf.TraderCaravanArrival;
                IncidentParms parms = StorytellerUtility.DefaultParmsNow(incident.category, map);
                parms.forced = true;
                parms.traderKind = kind;
                if (!kind.orbital)
                {
                    IncidentWorker_TraderCaravanArrival worker = (IncidentWorker_TraderCaravanArrival)incident.Worker;
                    if (!RadioUtility.VisibleFactions().Where(f => f.def.caravanTraderKinds.Contains(kind) && worker.FactionCanBeGroupSource(f, parms)
                        && CaravanCommonality(worker, kind, map, f) > 0f).TryRandomElement(out parms.faction))
                    {
                        continue;
                    }
                }
                if (incident.Worker.CanFireNow(parms))
                {
                    yield return (incident, parms, option.Weight);
                }
            }
        }
    }
}

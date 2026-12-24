using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimRadio
{
    /// <summary>Decides who one IntercomDef is for. The base class is for the colonists.</summary>
    public class IntercomWorker
    {
        public IntercomDef def;

        protected virtual string NoAudienceReason => "RR_NobodyInEarshot".Translate();

        /// <summary>Everyone on the map an announcement would do something for, whether or not they are near a speaker.</summary>
        public virtual IEnumerable<Pawn> Audience(Map map)
        {
            return map.mapPawns.FreeColonistsSpawned.Where(p => p.needs?.mood != null && Intercom.CanHear(p));
        }

        /// <summary>Whether the player can pick the option. The rejection reason is shown to them.</summary>
        public virtual AcceptanceReport CanChoose(Map map)
        {
            return true;
        }

        /// <summary>Whether an announcement would do anything now. The rejection reason is shown to the player.</summary>
        public virtual AcceptanceReport CanHappenNow(Map map)
        {
            return Audience(map).Any() ? AcceptanceReport.WasAccepted : new AcceptanceReport(NoAudienceReason);
        }
    }

    /// <summary>House Rules: for slaves.</summary>
    public class IntercomWorker_SuppressSlaves : IntercomWorker
    {
        protected override string NoAudienceReason => "RR_NoSlaves".Translate();

        public override IEnumerable<Pawn> Audience(Map map)
        {
            return map.mapPawns.SlavesOfColonySpawned.Where(p => p.needs.TryGetNeed<Need_Suppression>() != null && Intercom.CanHear(p));
        }

        public override AcceptanceReport CanChoose(Map map)
        {
            return CanHappenNow(map);
        }
    }

    /// <summary>Daily Sermon: for colonists who follow the colony's main ideoligion.</summary>
    public class IntercomWorker_StrengthenIdeology : IntercomWorker
    {
        protected override string NoAudienceReason => "RR_NoFollowers".Translate();

        public override IEnumerable<Pawn> Audience(Map map)
        {
            Ideo ideo = Faction.OfPlayer.ideos.PrimaryIdeo;
            return base.Audience(map).Where(p => p.Ideo != null && p.Ideo == ideo);
        }
    }

    /// <summary>Shout-Outs: colonists who have the buff think better of the other colonists.</summary>
    public class ThoughtWorker_SettledDisputes : ThoughtWorker
    {
        protected override ThoughtState CurrentSocialStateInternal(Pawn p, Pawn otherPawn)
        {
            Hediff buff = p.health.hediffSet.GetFirstHediffOfDef(def.hediff);
            if (buff == null || !otherPawn.IsFreeColonist || !RelationsUtility.PawnsKnowEachOther(p, otherPawn))
            {
                return false;
            }
            return ThoughtState.ActiveAtStage(buff.CurStageIndex);
        }
    }

    /// <summary>House Rules: suppresses a slave a little all the time, however suppressed they already are.</summary>
    public class HediffComp_HouseRules : HediffComp
    {
        public override void CompPostTick(ref float severityAdjustment)
        {
            Need_Suppression need;
            if (!Pawn.IsHashIntervalTick(GenTicks.TickRareInterval) || !Pawn.IsSlave || (need = Pawn.needs.TryGetNeed<Need_Suppression>()) == null)
            {
                return;
            }
            float perDay = RadioConstants.SuppressionPerDayPerLevel * (parent.CurStageIndex + 1);
            if (need.CurLevelPercentage >= RadioConstants.HouseRulesMaxSuppression)
            {
                perDay = Mathf.Min(perDay, Pawn.GetStatValue(StatDefOf.SlaveSuppressionFallRate));
            }
            need.CurLevelPercentage += perDay * GenTicks.TickRareInterval / GenDate.TicksPerDay;
        }
    }

    /// <summary>Daily Sermon: adds to the certainty that the game gives everyone each day, so it also shows up in the same places.</summary>
    [HarmonyPatch(typeof(Pawn_IdeoTracker), nameof(Pawn_IdeoTracker.CertaintyChangePerDay), MethodType.Getter)]
    public static class Pawn_IdeoTracker_CertaintyChangePerDay_Patch
    {
        public static void Postfix(Pawn ___pawn, ref float __result)
        {
            Hediff buff = ___pawn.health.hediffSet.GetFirstHediffOfDef(RadioDefOf.RR_StrengthenedFaith);
            // Someone who has been converted since then doesn't get more certain of their new faith.
            if (buff != null && ___pawn.Ideo == Faction.OfPlayer.ideos?.PrimaryIdeo)
            {
                __result += RadioConstants.CertaintyPerDayPerLevel * (buff.CurStageIndex + 1);
            }
        }
    }
}

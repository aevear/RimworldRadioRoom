using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimRadio
{
    /// <summary>
    /// How strong the announcement on a map is, and who has heard it. The station keeps the time it has left, which is
    /// also its level: every started IntercomHoursPerLevel is one. Whoever comes near a speaker gets the same time left, and keeps it until they hear something else.
    /// </summary>
    public static class Intercom
    {
        public static int TicksPerLevel => (int)(RadioConstants.IntercomHoursPerLevel * GenDate.TicksPerHour);

        public static int LevelFor(int ticksLeft)
        {
            return Mathf.Clamp(Mathf.CeilToInt(ticksLeft / (float)TicksPerLevel), 0, RadioConstants.IntercomMaxLevel);
        }

        /// <summary>
        /// The one option on the air, or null. Only one is, except in old saves and after a gravship with its own intercom has landed.
        /// Then it is the strongest.
        /// </summary>
        public static IntercomDef OnAir(Map map, out int ticksLeft)
        {
            (IntercomDef option, int ticks) = RadioUtility.StationsOn<CompIntercomStation>(map).SelectMany(s => s.Announced()).OrderByDescending(a => a.ticksLeft).FirstOrDefault();
            ticksLeft = ticks;
            return option;
        }

        public static int Level(Map map, IntercomDef option)
        {
            return OnAir(map, out int ticksLeft) == option ? LevelFor(ticksLeft) : 0;
        }

        public static IEnumerable<CompIntercomSpeaker> SpeakersOn(Map map)
        {
            return RadioUtility.CompsOn<CompIntercomSpeaker>(map, RadioUtility.IntercomSpeakerDefs);
        }

        public static bool CanHear(Pawn pawn)
        {
            return pawn.health.capacities.CapableOf(PawnCapacityDefOf.Hearing);
        }

        /// <summary>Takes the place of any other buff from the intercom. The Rallying Call isn't one of them, because it comes from the radio station.</summary>
        public static void GiveBuff(Pawn pawn, IntercomDef option, int ticksLeft)
        {
            foreach (Hediff other in pawn.health.hediffSet.hediffs.Where(h => h.def != option.buff && h.TryGetComp<HediffComp_IntercomBuff>() != null).ToList())
            {
                pawn.health.RemoveHediff(other);
            }
            HediffComp_IntercomBuff heard = pawn.health.hediffSet.GetFirstHediffOfDef(option.buff)?.TryGetComp<HediffComp_IntercomBuff>();
            if (heard == null)
            {
                pawn.health.AddHediff(option.buff).TryGetComp<HediffComp_IntercomBuff>().SetTicksLeft(ticksLeft);
            }
            else if (heard.ticksToDisappear < ticksLeft)
            {
                heard.SetTicksLeft(ticksLeft);
            }
        }

        /// <summary>The combat bonus of a Distress Broadcast. Starts over whenever they hear it.</summary>
        public static void Rally(Pawn pawn)
        {
            Hediff rallied = pawn.health.hediffSet.GetFirstHediffOfDef(RadioDefOf.RR_RallyingCall) ?? pawn.health.AddHediff(RadioDefOf.RR_RallyingCall);
            rallied.TryGetComp<HediffComp_Disappears>().ResetElapsedTicks();
        }
    }

    /// <summary>Passes the announcement and calls for help on to everyone within its radius, through walls. On the wall speaker and the stations themselves.</summary>
    public class CompIntercomSpeaker : ThingComp
    {
        private CompPowerTrader power;

        private bool Active => parent.Spawned && power.PowerOn;

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            power = parent.GetComp<CompPowerTrader>();
        }

        private bool Reaches(Pawn pawn)
        {
            return pawn.Position.InHorDistOf(parent.Position, RadioConstants.IntercomRadius);
        }

        public override void CompTickRare()
        {
            Announce();
        }

        public void Announce()
        {
            if (!Active)
            {
                return;
            }
            IntercomDef option = Intercom.OnAir(parent.Map, out int ticksLeft);
            if (option != null)
            {
                foreach (Pawn pawn in option.Worker.Audience(parent.Map).Where(Reaches).ToList())
                {
                    Intercom.GiveBuff(pawn, option, ticksLeft);
                }
            }
            if (CompRadioStation.CallingForHelpOn(parent.Map))
            {
                foreach (Pawn pawn in parent.Map.mapPawns.FreeColonistsSpawned.Where(p => Intercom.CanHear(p) && Reaches(p)).ToList())
                {
                    Intercom.Rally(pawn);
                }
            }
        }

        /// <summary>What is being announced on this map.</summary>
        public override string CompInspectStringExtra()
        {
            if (!parent.Spawned)
            {
                return null;
            }
            IntercomDef option = Intercom.OnAir(parent.Map, out int ticksLeft);
            return option == null ? null : "RR_IntercomStatus".Translate(option.LabelCap, Intercom.LevelFor(ticksLeft), RadioConstants.IntercomMaxLevel, ticksLeft.ToStringTicksToPeriod()).ToString();
        }
    }

    /// <summary>What a pawn remembers of the announcements. It loses a level at a time, wherever they are.</summary>
    public class HediffComp_IntercomBuff : HediffComp_Disappears
    {
        public void SetTicksLeft(int ticksLeft)
        {
            SetDuration(ticksLeft);
            parent.Severity = Intercom.LevelFor(ticksLeft);
        }

        public override void CompPostTick(ref float severityAdjustment)
        {
            base.CompPostTick(ref severityAdjustment);
            int level = Intercom.LevelFor(ticksToDisappear);
            // At zero, the hediff is removed anyway.
            if (level > 0)
            {
                severityAdjustment += level - parent.Severity;
            }
        }

        public override void CompExposeData()
        {
            base.CompExposeData();
            // Test versions of 0.7 had buffs that stayed at one level for 15 days.
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                ticksToDisappear = Mathf.Min(ticksToDisappear, Mathf.CeilToInt(parent.Severity) * Intercom.TicksPerLevel);
            }
        }
    }
}

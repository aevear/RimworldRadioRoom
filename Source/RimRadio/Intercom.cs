using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimRadio
{
    /// <summary>
    /// How strong the announcements on a map are, and who has heard them. The stations keep the time each option has left, which is
    /// also its level: every started IntercomHoursPerLevel is one. Whoever comes near a speaker gets the same time left, and keeps it.
    /// </summary>
    public static class Intercom
    {
        public const int TicksPerLevel = (int)(RadioConstants.IntercomHoursPerLevel * GenDate.TicksPerHour);

        public static int LevelFor(int ticksLeft)
        {
            return Mathf.Clamp(Mathf.CeilToInt(ticksLeft / (float)TicksPerLevel), 0, RadioConstants.IntercomMaxLevel);
        }

        /// <summary>Until the option has worn off completely. Several stations don't add up, the strongest counts.</summary>
        public static int TicksLeft(Map map, IntercomDef option)
        {
            return CompsOn<CompIntercomStation>(map, RadioUtility.IntercomStationDefs).Select(s => s.TicksLeft(option)).DefaultIfEmpty(0).Max();
        }

        public static int Level(Map map, IntercomDef option)
        {
            return LevelFor(TicksLeft(map, option));
        }

        public static IEnumerable<CompIntercomSpeaker> SpeakersOn(Map map)
        {
            return CompsOn<CompIntercomSpeaker>(map, RadioUtility.IntercomSpeakerDefs);
        }

        private static IEnumerable<T> CompsOn<T>(Map map, IEnumerable<ThingDef> defs) where T : ThingComp
        {
            return RadioUtility.ColonistBuildings(map, defs).Select(b => b.GetComp<T>()).Where(c => c != null);
        }

        public static bool CanHear(Pawn pawn)
        {
            return pawn.health.capacities.CapableOf(PawnCapacityDefOf.Hearing);
        }

        public static void GiveBuff(Pawn pawn, IntercomDef option, int ticksLeft)
        {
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

    /// <summary>Passes the announcements and calls for help on to everyone within its radius, through walls. On the wall speaker and the stations themselves.</summary>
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
            foreach (IntercomDef option in DefDatabase<IntercomDef>.AllDefsListForReading)
            {
                int ticksLeft = option.Available ? Intercom.TicksLeft(parent.Map, option) : 0;
                if (ticksLeft <= 0)
                {
                    continue;
                }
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
            List<string> lines = new List<string>();
            foreach (IntercomDef option in DefDatabase<IntercomDef>.AllDefsListForReading)
            {
                int ticksLeft = Intercom.TicksLeft(parent.Map, option);
                if (ticksLeft > 0)
                {
                    lines.Add("RR_IntercomStatus".Translate(option.LabelCap, Intercom.LevelFor(ticksLeft), RadioConstants.IntercomMaxLevel, ticksLeft.ToStringTicksToPeriod()));
                }
            }
            return lines.Count == 0 ? null : lines.ToLineList();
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

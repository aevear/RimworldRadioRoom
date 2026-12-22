using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace RadioRoom
{
    public class CompProperties_RadioStation : CompProperties
    {
        public CompProperties_RadioStation()
        {
            compClass = typeof(CompRadioStation);
        }
    }

    public class CompRadioStation : ThingComp
    {
        private int workedTicks;
        private int lastSessionTick = -1;

        private CompPowerTrader power;
        private CompPowerWhenUsed powerWhenUsed;

        public bool PowerOn => power.PowerOn;

        public float Progress => (float)workedTicks / RadioUtility.Tuning.stationCycleTicks;

        private int TicksSinceSession => lastSessionTick < 0 ? int.MaxValue : Find.TickManager.TicksGame - lastSessionTick;

        public bool NeedsHost => TicksSinceSession >= RadioUtility.Tuning.stationRefreshTicks;

        public float CurrentBonus => TicksSinceSession < RadioUtility.Tuning.stationBonusTicks
            ? RadioUtility.Tuning.stationChance * (HasQuietRoom ? 1f : RadioUtility.Tuning.stationSharedRoomFactor)
            : 0f;

        /// <summary>False outdoors, or if the room is shared with beds or other work stations.</summary>
        private bool HasQuietRoom
        {
            get
            {
                Room room = parent.GetRoom();
                return room != null && !room.PsychologicallyOutdoors
                    && !room.ContainedAndAdjacentThings.Any(t => t != parent && IsNoisy(t) && t.GetRoom() == room);
            }
        }

        private bool IsNoisy(Thing thing)
        {
            return thing is Building_Bed || thing is Building_WorkTable || thing is Building_ResearchBench || thing.def == parent.def;
        }

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            power = parent.TryGetComp<CompPowerTrader>();
            powerWhenUsed = parent.TryGetComp<CompPowerWhenUsed>();
        }

        public override void PostExposeData()
        {
            Scribe_Values.Look(ref workedTicks, "workedTicks", 0);
            Scribe_Values.Look(ref lastSessionTick, "lastSessionTick", -1);
        }

        /// <summary>Returns true once the session is finished.</summary>
        public bool Host(int delta)
        {
            powerWhenUsed.Notify_Used();
            workedTicks += delta;
            if (workedTicks < RadioUtility.Tuning.stationCycleTicks)
            {
                return false;
            }
            workedTicks = 0;
            lastSessionTick = Find.TickManager.TicksGame;
            return true;
        }

        /// <summary>Whether a tower in range is transmitting, so hosting would do something.</summary>
        public bool HasTransmittingTower()
        {
            CompRadioTower tower = RadioUtility.TowerOn(parent.Map);
            return tower != null && tower.Transmitting && tower.Working && RadioUtility.InRadioRange(tower.parent.TrueCenter(), parent.TrueCenter());
        }

        public override string CompInspectStringExtra()
        {
            if (!parent.Spawned)
            {
                return null;
            }
            string text = CurrentBonus > 0f
                ? "RR_StationBonus".Translate(CurrentBonus.ToStringPercent("0.#"), (RadioUtility.Tuning.stationBonusTicks - TicksSinceSession).ToStringTicksToPeriod())
                : "RR_StationNoBonus".Translate();
            if (workedTicks > 0)
            {
                text += "\n" + "RR_StationProgress".Translate(Progress.ToStringPercent());
            }
            if (!HasQuietRoom)
            {
                text += "\n" + "RR_StationNoisy".Translate(RadioUtility.Tuning.stationSharedRoomFactor.ToStringPercent());
            }
            if (!HasTransmittingTower())
            {
                text += "\n" + "RR_StationNoTower".Translate();
            }
            return text;
        }
    }

    public class WorkGiver_HostRadioStation : WorkGiver_Scanner
    {
        public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForDef(RadioDefOf.RR_RadioStation);

        public override PathEndMode PathEndMode => PathEndMode.InteractionCell;

        public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            CompRadioStation station = t.TryGetComp<CompRadioStation>();
            if (station == null || !station.PowerOn || t.Faction != pawn.Faction || t.IsForbidden(pawn) || t.IsBurning())
            {
                return false;
            }
            if (!forced && !station.NeedsHost)
            {
                return false;
            }
            if (!station.HasTransmittingTower())
            {
                JobFailReason.Is("RR_StationNoTower".Translate());
                return false;
            }
            return pawn.CanReserve(t, 1, -1, null, forced) && pawn.CanReserveSittableOrSpot(t.InteractionCell, forced);
        }

        public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            return JobMaker.MakeJob(RadioDefOf.RR_HostRadioStation, t);
        }
    }

    public class JobDriver_HostRadioStation : JobDriver
    {
        private CompRadioStation Station => TargetThingA.TryGetComp<CompRadioStation>();

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(TargetThingA, job, 1, -1, null, errorOnFailed)
                && pawn.ReserveSittableOrSpot(TargetThingA.InteractionCell, job, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedNullOrForbidden(TargetIndex.A);
            this.FailOnBurningImmobile(TargetIndex.A);
            this.FailOn(() => !Station.PowerOn);
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.InteractionCell);

            Toil host = ToilMaker.MakeToil("HostRadioStation");
            host.tickIntervalAction = delta =>
            {
                RadioTuningDef tuning = RadioUtility.Tuning;
                pawn.skills?.Learn(SkillDefOf.Social, tuning.stationXpPerCycle / tuning.stationCycleTicks * delta);
                pawn.GainComfortFromCellIfPossible(delta, chairsOnly: true);
                if (Station.Host(delta))
                {
                    ReadyForNextToil();
                }
            };
            host.FailOnCannotTouch(TargetIndex.A, PathEndMode.InteractionCell);
            host.WithEffect(EffecterDefOf.Research, TargetIndex.A);
            host.WithProgressBar(TargetIndex.A, () => Station.Progress);
            host.defaultCompleteMode = ToilCompleteMode.Never;
            host.handlingFacing = true;
            host.tickAction = () => pawn.rotationTracker.FaceTarget(TargetA);
            host.activeSkill = () => SkillDefOf.Social;
            yield return host;
        }
    }
}

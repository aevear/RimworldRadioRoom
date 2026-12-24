using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace RimRadio
{
    /// <summary>A minor recreation activity, like a walk. Only possible while the colony's own tower is transmitting.</summary>
    public class JoyGiver_ListenToRadio : JoyGiver
    {
        public override float GetChance(Pawn pawn)
        {
            return RadioUtility.TransmittingOn(pawn.Map) ? base.GetChance(pawn) : 0f;
        }

        public override Job TryGiveJob(Pawn pawn)
        {
            // Their own room if they have one, otherwise wherever they are.
            Room room = pawn.ownership?.OwnedRoom;
            if (room == null || !room.Cells.Where(c => CanListenAt(pawn, c)).TryRandomElement(out IntVec3 cell))
            {
                cell = RCellFinder.SpotToStandDuringJob(pawn, c => CanListenAt(pawn, c));
            }
            return cell.IsValid ? JobMaker.MakeJob(def.jobDef, cell) : null;
        }

        public override Job TryGiveJobWhileInBed(Pawn pawn)
        {
            return JobMaker.MakeJob(def.jobDef, pawn.CurrentBed());
        }

        private static bool CanListenAt(Pawn pawn, IntVec3 cell)
        {
            return cell.Standable(pawn.Map) && !cell.Fogged(pawn.Map) && !cell.IsForbidden(pawn) && pawn.CanReserveAndReach(cell, PathEndMode.OnCell, Danger.None);
        }
    }

    public class JobDriver_ListenToRadio : JobDriver_RelaxAlone
    {
        protected override IEnumerable<Toil> MakeNewToils()
        {
            foreach (Toil toil in base.MakeNewToils())
            {
                toil.AddPreTickIntervalAction(delta =>
                {
                    if (pawn.IsHashIntervalTick(GenTicks.TicksPerRealSecond, delta) && !RadioUtility.TransmittingOn(pawn.Map))
                    {
                        EndJobWith(JobCondition.Incompletable);
                    }
                });
                yield return toil;
            }
        }
    }
}

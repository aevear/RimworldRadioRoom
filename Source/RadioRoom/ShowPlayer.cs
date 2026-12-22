using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace RadioRoom
{
    public class CompProperties_ShowPlayer : CompProperties
    {
        public CompProperties_ShowPlayer()
        {
            compClass = typeof(CompShowPlayer);
        }
    }

    /// <summary>Added to the comms console by Patches/CommsConsole.xml.</summary>
    public class CompShowPlayer : ThingComp
    {
        public override IEnumerable<FloatMenuOption> CompFloatMenuOptions(Pawn selPawn)
        {
            // The console adds its own "cannot use" option for these cases.
            if (!(parent is Building_CommsConsole console) || !console.CanUseCommsNow || !selPawn.CanReach(parent, PathEndMode.InteractionCell, Danger.Some))
            {
                yield break;
            }
            List<CompRadioShow> shows = UnplayedShows(selPawn).ToList();
            if (shows.Count == 0)
            {
                yield break;
            }
            if (selPawn.WorkTagIsDisabled(WorkTags.Social))
            {
                yield return new FloatMenuOption("RR_CannotPlayShow".Translate("IncapableOfCapacity".Translate(WorkTags.Social.LabelTranslated(), selPawn)), null);
                yield break;
            }
            yield return new FloatMenuOption("RR_PlayShow".Translate(), () => OpenShowMenu(selPawn, shows), MenuOptionPriority.InitiateSocial);
        }

        private IEnumerable<CompRadioShow> UnplayedShows(Pawn pawn)
        {
            return DefDatabase<BroadcastDef>.AllDefs
                .SelectMany(b => parent.Map.listerThings.ThingsOfDef(b.showDef))
                .Where(t => !t.IsForbidden(pawn) && pawn.CanReserveAndReach(t, PathEndMode.ClosestTouch, Danger.Some, 1, 1))
                .Select(t => t.TryGetComp<CompRadioShow>())
                .Where(s => s != null && !s.played);
        }

        private void OpenShowMenu(Pawn pawn, List<CompRadioShow> shows)
        {
            List<FloatMenuOption> options = new List<FloatMenuOption>();
            foreach (var group in shows.GroupBy(s => (s.Broadcast, s.Quality)).OrderBy(g => g.Key.Broadcast.index).ThenByDescending(g => (int)g.Key.Quality))
            {
                BroadcastDef broadcast = group.Key.Broadcast;
                string label = "RR_ShowOption".Translate(broadcast.showDef.LabelCap, group.Key.Quality.GetLabel(), group.Sum(s => s.parent.stackCount));
                AcceptanceReport report = broadcast.Worker.CanHappenNow(parent.Map, fromTower: false);
                if (!report)
                {
                    options.Add(new FloatMenuOption(label + " (" + report.Reason + ")", null, broadcast.showDef));
                    continue;
                }
                Thing closest = group.Select(s => (Thing)s.parent).MinBy(t => t.Position.DistanceToSquared(parent.Position));
                options.Add(new FloatMenuOption(label, () =>
                {
                    if (broadcast.playerPicksFaction)
                    {
                        OpenFactionMenu(pawn, closest, broadcast);
                    }
                    else
                    {
                        StartJob(pawn, closest, null);
                    }
                }, broadcast.showDef));
            }
            Find.WindowStack.Add(new FloatMenu(options));
        }

        private void OpenFactionMenu(Pawn pawn, Thing show, BroadcastDef broadcast)
        {
            List<FloatMenuOption> options = broadcast.Worker.TargetFactions()
                .Select(f => new FloatMenuOption("RR_FactionOption".Translate(f.Name, f.PlayerRelationKind.GetLabelCap(), f.PlayerGoodwill.ToStringWithSign()),
                    () => StartJob(pawn, show, f), f.def.FactionIcon, f.Color)).ToList();
            Find.WindowStack.Add(new FloatMenu(options));
        }

        private void StartJob(Pawn pawn, Thing show, Faction faction)
        {
            Job job = JobMaker.MakeJob(RadioDefOf.RR_PlayShow, parent, show);
            job.count = 1;
            job.commTarget = faction;
            pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
        }
    }

    public class JobDriver_PlayShow : JobDriver
    {
        private Building_CommsConsole Console => (Building_CommsConsole)TargetThingA;

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(TargetThingA, job, 1, -1, null, errorOnFailed)
                && pawn.Reserve(TargetB, job, 1, 1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            this.FailOn(() => !Console.CanUseCommsNow);

            yield return Toils_Goto.GotoThing(TargetIndex.B, PathEndMode.ClosestTouch).FailOnDespawnedNullOrForbidden(TargetIndex.B);
            yield return Toils_Haul.StartCarryThing(TargetIndex.B);
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.InteractionCell);

            Toil play = Toils_General.Wait(RadioUtility.Tuning.playShowTicks, TargetIndex.A);
            play.WithProgressBarToilDelay(TargetIndex.A);
            play.FailOnCannotTouch(TargetIndex.A, PathEndMode.InteractionCell);
            play.activeSkill = () => SkillDefOf.Social;
            yield return play;

            yield return Toils_General.Do(PlayCarriedShow);
        }

        private void PlayCarriedShow()
        {
            CompRadioShow show = pawn.carryTracker.CarriedThing?.TryGetComp<CompRadioShow>();
            if (show == null || show.played)
            {
                return;
            }
            Map map = pawn.Map;
            Faction faction = job.commTarget as Faction;
            BroadcastWorker worker = show.Broadcast.Worker;
            AcceptanceReport report = worker.CanHappenNow(map, fromTower: false);
            if (report && show.Broadcast.playerPicksFaction && !worker.TargetFactions().Contains(faction))
            {
                report = new AcceptanceReport("RR_NoFactionInReach".Translate());
            }
            if (report)
            {
                show.played = true;
            }
            QualityCategory quality = show.Quality;
            // Put the show down first so it can stack with other played shows and be hauled back.
            pawn.carryTracker.TryDropCarriedThing(pawn.Position, ThingPlaceMode.Near, out _);
            if (report)
            {
                worker.Play(map, quality, faction);
            }
            else
            {
                Messages.Message("RR_CannotPlayShow".Translate(report.Reason), pawn, MessageTypeDefOf.RejectInput, historical: false);
            }
        }
    }
}

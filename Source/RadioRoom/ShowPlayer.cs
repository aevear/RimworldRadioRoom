using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace RadioRoom
{
    [HarmonyPatch(typeof(Building_CommsConsole), nameof(Building_CommsConsole.GetFloatMenuOptions))]
    public static class Building_CommsConsole_GetFloatMenuOptions_Patch
    {
        public static IEnumerable<FloatMenuOption> Postfix(IEnumerable<FloatMenuOption> options, Building_CommsConsole __instance, Pawn myPawn)
        {
            return options.Concat(ShowPlayer.FloatMenuOptions(__instance, myPawn));
        }
    }

    /// <summary>The comms console menu for playing a broadcast once.</summary>
    public static class ShowPlayer
    {
        public static IEnumerable<FloatMenuOption> FloatMenuOptions(Building_CommsConsole console, Pawn pawn)
        {
            // The console adds its own "cannot use" option for these cases.
            if (!console.CanUseCommsNow || !pawn.CanReach(console, PathEndMode.InteractionCell, Danger.Some))
            {
                yield break;
            }
            List<CompRadioShow> shows = UnplayedShows(pawn).ToList();
            if (shows.Count == 0)
            {
                yield break;
            }
            if (pawn.WorkTagIsDisabled(WorkTags.Social))
            {
                yield return new FloatMenuOption("RR_CannotPlayShow".Translate("IncapableOfCapacity".Translate(WorkTags.Social.LabelTranslated(), pawn)), null);
                yield break;
            }
            yield return new FloatMenuOption("RR_PlayShow".Translate(), () => OpenShowMenu(console, pawn, shows), MenuOptionPriority.InitiateSocial);
        }

        /// <summary>Lying around or loaded into a database.</summary>
        private static IEnumerable<CompRadioShow> UnplayedShows(Pawn pawn)
        {
            Map map = pawn.Map;
            return DefDatabase<BroadcastDef>.AllDefs.SelectMany(b => map.listerThings.ThingsOfDef(b.showDef))
                .Concat(map.listerBuildings.AllBuildingsColonistOfClass<Building_ShowDatabase>().SelectMany(d => d.GetDirectlyHeldThings()))
                .Where(t => !t.IsForbidden(pawn) && !t.IsForbiddenHeld(pawn) && pawn.CanReserve(t, 1, 1) && pawn.CanReach(t.SpawnedParentOrMe, PathEndMode.ClosestTouch, Danger.Some))
                .Select(t => t.TryGetComp<CompRadioShow>())
                .Where(s => s != null && !s.played);
        }

        private static void OpenShowMenu(Building_CommsConsole console, Pawn pawn, List<CompRadioShow> shows)
        {
            List<FloatMenuOption> options = new List<FloatMenuOption>();
            foreach (var group in shows.GroupBy(s => (s.Broadcast, s.Quality)).OrderBy(g => g.Key.Broadcast.index).ThenByDescending(g => (int)g.Key.Quality))
            {
                BroadcastDef broadcast = group.Key.Broadcast;
                string label = "RR_ShowOption".Translate(broadcast.LabelCap, group.Key.Quality.GetLabel(), group.Sum(s => s.parent.stackCount));
                AcceptanceReport report = broadcast.Worker.CanHappenNow(console.Map, fromTower: false);
                if (!report)
                {
                    options.Add(new FloatMenuOption(label + " (" + report.Reason + ")", null, broadcast.showDef));
                    continue;
                }
                Thing closest = group.Select(s => (Thing)s.parent).MinBy(t => t.PositionHeld.DistanceToSquared(console.Position));
                options.Add(new FloatMenuOption(label, () =>
                {
                    if (broadcast.playerPicksFaction)
                    {
                        OpenFactionMenu(console, pawn, closest, broadcast);
                    }
                    else
                    {
                        StartJob(console, pawn, closest, null);
                    }
                }, broadcast.showDef));
            }
            Find.WindowStack.Add(new FloatMenu(options));
        }

        private static void OpenFactionMenu(Building_CommsConsole console, Pawn pawn, Thing show, BroadcastDef broadcast)
        {
            List<FloatMenuOption> options = broadcast.Worker.TargetFactions()
                .Select(f => new FloatMenuOption("RR_FactionOption".Translate(f.Name, f.PlayerRelationKind.GetLabelCap(), f.PlayerGoodwill.ToStringWithSign()),
                    () => StartJob(console, pawn, show, f), f.def.FactionIcon, f.Color)).ToList();
            Find.WindowStack.Add(new FloatMenu(options));
        }

        private static void StartJob(Building_CommsConsole console, Pawn pawn, Thing show, Faction faction)
        {
            Job job = JobMaker.MakeJob(RadioDefOf.RR_PlayShow, console, show);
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

            // The broadcast may be inside a database.
            yield return Toils_Goto.GotoThing(TargetIndex.B, PathEndMode.ClosestTouch, canGotoSpawnedParent: true).FailOnForbidden(TargetIndex.B);
            yield return Toils_Haul.StartCarryThing(TargetIndex.B, canTakeFromInventory: true);
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.InteractionCell);

            Toil play = Toils_General.Wait(RadioConstants.PlayTicks, TargetIndex.A);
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

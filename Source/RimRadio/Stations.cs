using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.QuestGen;
using UnityEngine;
using Verse;
using Verse.AI;

namespace RimRadio
{
    /// <summary>A desk that is worked like the vanilla ground-penetrating scanner, but indoors and through the map's radio tower.</summary>
    public abstract class CompStation : CompScanner
    {
        private CompPowerWhenUsed powerWhenUsed;

        public abstract SkillDef Skill { get; }

        public abstract JobDef Job { get; }

        protected CompRadioTower Tower => RadioUtility.TowerOn(parent.Map);

        /// <summary>The rejection reason, if there is one, is shown to the player.</summary>
        public override AcceptanceReport CanUseNow
        {
            get
            {
                // The vanilla checks without the one for a roof. Only the tower needs open sky.
                if (!parent.Spawned || !powerComp.PowerOn || forbiddable.Forbidden || parent.Faction != Faction.OfPlayer)
                {
                    return false;
                }
                CompRadioTower tower = Tower;
                return tower != null && tower.Working ? AcceptanceReport.WasAccepted : new AcceptanceReport("RR_StationNoTower".Translate());
            }
        }

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            powerWhenUsed = parent.GetComp<CompPowerWhenUsed>();
        }

        public void WorkedBy(Pawn worker)
        {
            powerWhenUsed.Notify_Used();
            Used(worker);
        }

        public override string CompInspectStringExtra()
        {
            if (!parent.Spawned)
            {
                return null;
            }
            string text = base.CompInspectStringExtra();
            AcceptanceReport canUse = CanUseNow;
            if (!canUse && !canUse.Reason.NullOrEmpty())
            {
                text += "\n" + "RR_StationUnusable".Translate(canUse.Reason);
            }
            return text;
        }
    }

    /// <summary>A station where the player picks what the work is for.</summary>
    public abstract class CompStation<T> : CompStation where T : RadioOptionDef, new()
    {
        protected T option;

        private static IEnumerable<T> Options => DefDatabase<T>.AllDefs.Where(o => o.Available);

        protected abstract string ChooseDesc { get; }

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            // Also covers saves where the DLC behind the chosen option is gone.
            if (option == null || !option.Available)
            {
                option = Options.First();
            }
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Defs.Look(ref option, "option");
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (Gizmo gizmo in base.CompGetGizmosExtra())
            {
                yield return gizmo;
            }
            if (parent.Faction != Faction.OfPlayer || option == null)
            {
                yield break;
            }
            yield return new Command_Action
            {
                defaultLabel = option.LabelCap,
                defaultDesc = ChooseDesc + "\n\n" + option.LabelCap + ": " + option.description,
                icon = option.Icon,
                action = () => Find.WindowStack.Add(new FloatMenu(Options.Select(o => new FloatMenuOption(o.LabelCap, () => ChooseForSelected(o), o.Icon, Color.white)).ToList()))
            };
        }

        private static void ChooseForSelected(T chosen)
        {
            foreach (Thing thing in Find.Selector.SelectedObjects.OfType<Thing>())
            {
                CompStation<T> station = thing.TryGetComp<CompStation<T>>();
                if (station != null)
                {
                    station.option = chosen;
                }
            }
        }
    }

    /// <summary>Reaches out to other factions. Needs a tower that is transmitting.</summary>
    public class CompRadioStation : CompStation<BroadcastDef>
    {
        public override SkillDef Skill => SkillDefOf.Social;

        public override JobDef Job => RadioDefOf.RR_HostRadioStation;

        protected override string ChooseDesc => "RR_ChooseBroadcastDesc".Translate();

        public override AcceptanceReport CanUseNow
        {
            get
            {
                AcceptanceReport report = base.CanUseNow;
                if (!report)
                {
                    return report;
                }
                CompRadioTower tower = Tower;
                return tower.Transmitting ? tower.CanSend(option) : new AcceptanceReport("RR_StationNotTransmitting".Translate());
            }
        }

        protected override void DoFind(Pawn worker)
        {
            // The debug button skips CanUseNow.
            Tower?.Send(option, QualityUtility.GenerateQualityCreatedByPawn(worker.skills.GetSkill(Skill).Level, inspired: false));
        }
    }

    /// <summary>Finds places and events on the world map. Works whether or not the tower is transmitting.</summary>
    public class CompListeningStation : CompStation<ListeningTargetDef>
    {
        public override SkillDef Skill => SkillDefOf.Intellectual;

        public override JobDef Job => RadioDefOf.RR_WorkListeningStation;

        protected override string ChooseDesc => "RR_ChooseListeningTargetDesc".Translate();

        protected override void DoFind(Pawn worker)
        {
            Map map = parent.Map;
            float points = StorytellerUtility.DefaultThreatPointsNow(map);
            string discoveryMethod = "RR_DiscoveredByListening".Translate(worker.Named("WORKER"));
            Slate slate = new Slate();
            slate.Set("map", map);
            slate.Set("points", points);
            slate.Set("discoveryMethod", discoveryMethod);
            if (!option.quests.Where(q => points >= q.rootMinPoints && q.CanRun(slate, map)).TryRandomElement(out QuestScriptDef questDef))
            {
                string text = "RR_ListeningFoundNothing".Translate(option.LabelCap);
                Messages.Message(text, parent, MessageTypeDefOf.NeutralEvent);
                Tower?.AddToLog(new RadioLogEntry(text, text));
                return;
            }
            Quest quest = QuestUtility.GenerateQuestAndMakeAvailable(questDef, slate);
            if (!quest.hidden && questDef.sendAvailableLetter)
            {
                QuestUtility.SendLetterQuestAvailable(quest, discoveryMethod);
            }
            Tower?.AddToLog(new RadioLogEntry(quest.name, quest.description));
        }
    }

    /// <summary>Covers the station in scannerDef and its gravship variant.</summary>
    public class WorkGiver_WorkStation : WorkGiver_OperateScanner
    {
        public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForUndefined();

        public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn)
        {
            return RadioUtility.ColonistBuildings(pawn.Map, ScannerDef == RadioDefOf.RR_RadioStation ? RadioUtility.RadioStationDefs : RadioUtility.ListeningStationDefs);
        }

        public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            return !t.IsForbidden(pawn) && base.HasJobOnThing(pawn, t, forced) && pawn.CanReserveSittableOrSpot(t.InteractionCell, forced);
        }

        public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            Job job = base.JobOnThing(pawn, t, forced);
            job.def = t.TryGetComp<CompStation>().Job;
            return job;
        }
    }

    /// <summary>The vanilla scanner job, except that it teaches the station's own skill.</summary>
    public class JobDriver_WorkStation : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(TargetThingA, job, 1, -1, null, errorOnFailed)
                && pawn.ReserveSittableOrSpot(TargetThingA.InteractionCell, job, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            CompStation station = TargetThingA.TryGetComp<CompStation>();
            this.FailOnDespawnedNullOrForbidden(TargetIndex.A);
            this.FailOnBurningImmobile(TargetIndex.A);
            this.FailOn(() => !station.CanUseNow);
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.InteractionCell);

            Toil work = ToilMaker.MakeToil("WorkStation");
            work.tickAction = () =>
            {
                pawn.rotationTracker.FaceTarget(TargetA);
                station.WorkedBy(pawn);
                pawn.skills?.Learn(station.Skill, RadioConstants.StationXpPerTick);
                pawn.GainComfortFromCellIfPossible(1, chairsOnly: true);
            };
            work.handlingFacing = true;
            work.PlaySustainerOrSound(station.Props.soundWorking);
            work.FailOnCannotTouch(TargetIndex.A, PathEndMode.InteractionCell);
            work.defaultCompleteMode = ToilCompleteMode.Never;
            work.activeSkill = () => station.Skill;
            yield return work;
        }
    }
}

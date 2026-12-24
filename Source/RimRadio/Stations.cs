using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.QuestGen;
using UnityEngine;
using Verse;
using Verse.AI;

namespace RimRadio
{
    /// <summary>A desk that is worked like the vanilla ground-penetrating scanner, but indoors. Most work through the map's radio tower.</summary>
    public abstract class CompStation : CompScanner
    {
        private CompPowerWhenUsed powerWhenUsed;

        public abstract SkillDef Skill { get; }

        public abstract JobDef Job { get; }

        protected CompRadioTower Tower => RadioUtility.TowerOn(parent.Map);

        protected virtual bool NeedsTower => true;

        /// <summary>Whether pawns should come here by themselves. The player can send them anyway, as long as the station can be used.</summary>
        public virtual bool WantsWorker => true;

        /// <summary>
        /// An idle station draws nothing, so the game keeps it switched on even on a net without any power. Checks that there is enough to work.
        /// </summary>
        private bool EnoughPowerToWork
        {
            get
            {
                PowerNet net = powerComp.PowerNet;
                float needed = powerComp.Props.PowerConsumption * CompPower.WattsToWattDaysPerTick;
                // Its own draw is part of the net's balance while someone works here.
                return net != null && (net.CurrentStoredEnergy() > 0f || net.CurrentEnergyGainRate() - powerComp.EnergyOutputPerTick >= needed);
            }
        }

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
                if (!EnoughPowerToWork)
                {
                    return new AcceptanceReport("NoPower".Translate());
                }
                return !NeedsTower || (Tower?.Working ?? false) ? AcceptanceReport.WasAccepted : new AcceptanceReport("RR_StationNoTower".Translate());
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
            Work(worker);
        }

        protected virtual void Work(Pawn worker)
        {
            Used(worker);
        }

        /// <summary>How the work is going. The vanilla scanner's text, unless a station has its own.</summary>
        protected virtual string ProgressText()
        {
            return base.CompInspectStringExtra();
        }

        public override string CompInspectStringExtra()
        {
            if (!parent.Spawned)
            {
                return null;
            }
            string text = ProgressText();
            AcceptanceReport canUse = CanUseNow;
            if (!canUse && !canUse.Reason.NullOrEmpty())
            {
                text = (text.NullOrEmpty() ? "" : text + "\n") + "RR_StationUnusable".Translate(canUse.Reason);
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

        /// <summary>Whether the player can pick the option now. Otherwise it is greyed out, with the reason.</summary>
        protected virtual AcceptanceReport CanChoose(T candidate)
        {
            return true;
        }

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
                action = () => Find.WindowStack.Add(new FloatMenu(Options.Select(MenuOption).ToList()))
            };
        }

        private FloatMenuOption MenuOption(T candidate)
        {
            AcceptanceReport canChoose = CanChoose(candidate);
            if (canChoose)
            {
                return new FloatMenuOption(candidate.LabelCap, () => ChooseForSelected(candidate), candidate.Icon, Color.white);
            }
            // Without an action, the menu greys it out.
            return new FloatMenuOption(candidate.LabelCap + " (" + canChoose.Reason + ")", null, candidate.Icon, Color.gray);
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
    [StaticConstructorOnStartup]
    public class CompRadioStation : CompStation<BroadcastDef>
    {
        private static readonly Texture2D AnyFactionIcon = ContentFinder<Texture2D>.Get("UI/Icons/QuestionMark");

        // The faction each broadcast is aimed at. Those that aren't in it are for any faction.
        private Dictionary<BroadcastDef, Faction> targets = new Dictionary<BroadcastDef, Faction>();
        private List<BroadcastDef> tmpBroadcasts;
        private List<Faction> tmpFactions;

        // From the Social skill of whoever is calling for help, or was last.
        private float helpFactor = 1f;

        private Faction Target => option.Worker.HasTarget ? targets.TryGetValue(option) : null;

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
                return Tower.Transmitting ? option.Worker.CanHappenNow(parent.Map, Target) : new AcceptanceReport("RR_StationNotTransmitting".Translate());
            }
        }

        /// <summary>How much likelier allies are to send free help to this map right now. 1 if nobody is calling for it.</summary>
        public static float HelpFactorOn(Map map)
        {
            return StationsCallingOn(map).Select(s => s.helpFactor).DefaultIfEmpty(1f).Max();
        }

        public static bool CallingForHelpOn(Map map)
        {
            return StationsCallingOn(map).Any();
        }

        private static IEnumerable<CompRadioStation> StationsCallingOn(Map map)
        {
            return RadioUtility.ColonistBuildings(map, RadioUtility.RadioStationDefs).Select(b => b.GetComp<CompRadioStation>()).Where(s => s.CallingForHelp);
        }

        private bool CallingForHelp => option.Worker.Continuous && lastScanTick > Find.TickManager.TicksGame - 30;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Collections.Look(ref targets, "targets", LookMode.Def, LookMode.Reference, ref tmpBroadcasts, ref tmpFactions);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && targets == null)
            {
                targets = new Dictionary<BroadcastDef, Faction>();
            }
        }

        protected override AcceptanceReport CanChoose(BroadcastDef candidate)
        {
            return candidate.Worker.CanChoose(parent.Map);
        }

        protected override void Work(Pawn worker)
        {
            if (!option.Worker.Continuous)
            {
                base.Work(worker);
                return;
            }
            // Counts for as long as it goes on, and leaves the progress of the other broadcasts alone.
            lastScanTick = Find.TickManager.TicksGame;
            helpFactor = Mathf.Lerp(1f, RadioConstants.DistressMaxHelpFactor, worker.skills.GetSkill(Skill).Level / (float)SkillRecord.MaxLevel);
        }

        protected override void DoFind(Pawn worker)
        {
            if (option.Worker.Continuous)
            {
                return;
            }
            // The debug button skips CanUseNow.
            Tower?.Send(option, QualityUtility.GenerateQualityCreatedByPawn(worker.skills.GetSkill(Skill).Level, inspired: false), Target);
        }

        protected override string ProgressText()
        {
            if (!option.Worker.Continuous)
            {
                return base.ProgressText();
            }
            if (!CallingForHelp)
            {
                return null;
            }
            return RadioUtility.HasAlly ? "RR_CallingForHelp".Translate(helpFactor.ToStringPercent()) : "RR_CallingWithoutAlly".Translate();
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (Gizmo gizmo in base.CompGetGizmosExtra())
            {
                yield return gizmo;
            }
            if (parent.Faction != Faction.OfPlayer || !option.Worker.HasTarget)
            {
                yield break;
            }
            Faction target = Target;
            yield return new Command_Action
            {
                defaultLabel = target == null ? "RR_AnyFaction".Translate().ToString() : target.Name,
                defaultDesc = "RR_ChooseTargetDesc".Translate(option.label),
                icon = target == null ? AnyFactionIcon : target.def.FactionIcon,
                defaultIconColor = target?.Color ?? Color.white,
                action = () => Find.WindowStack.Add(new FloatMenu(TargetOptions(option).ToList()))
            };
        }

        private static IEnumerable<FloatMenuOption> TargetOptions(BroadcastDef broadcast)
        {
            yield return new FloatMenuOption("RR_AnyFaction".Translate(), () => AimSelected(broadcast, null), AnyFactionIcon, Color.white);
            foreach (Faction faction in broadcast.Worker.TargetFactions().OrderBy(f => f.Name))
            {
                string label = faction.Name + " (" + faction.PlayerRelationKind.GetLabelCap() + ")";
                yield return new FloatMenuOption(label, () => AimSelected(broadcast, faction), faction.def.FactionIcon, faction.Color);
            }
        }

        /// <summary>Applies to every selected radio station, for this broadcast only.</summary>
        private static void AimSelected(BroadcastDef broadcast, Faction faction)
        {
            foreach (Thing thing in Find.Selector.SelectedObjects.OfType<Thing>())
            {
                CompRadioStation station = thing.TryGetComp<CompRadioStation>();
                if (station == null)
                {
                    continue;
                }
                if (faction == null)
                {
                    station.targets.Remove(broadcast);
                }
                else
                {
                    station.targets[broadcast] = faction;
                }
            }
        }
    }

    /// <summary>Finds places and events on the world map, or hears of raids early. Works whether or not the tower is transmitting.</summary>
    public class CompListeningStation : CompStation<ListeningTargetDef>
    {
        public override SkillDef Skill => SkillDefOf.Intellectual;

        public override JobDef Job => RadioDefOf.RR_WorkListeningStation;

        protected override string ChooseDesc => "RR_ChooseListeningTargetDesc".Translate();

        public override AcceptanceReport CanUseNow
        {
            get
            {
                AcceptanceReport report = base.CanUseNow;
                return report && option.warnsOfRaids ? Tower.CanStoreRaidWarning : report;
            }
        }

        protected override void DoFind(Pawn worker)
        {
            if (option.warnsOfRaids)
            {
                Tower?.StoreRaidWarning();
                return;
            }
            if (option.anyQuest)
            {
                // The game picks random quests for the whole world, not for a map.
                float worldPoints = StorytellerUtility.DefaultThreatPointsNow(Find.World);
                Slate worldSlate = new Slate();
                worldSlate.Set("points", worldPoints);
                QuestScriptDef any = NaturalRandomQuestChooser.ChooseNaturalRandomQuest(worldPoints, Find.World);
                if (any != null)
                {
                    // Makes the storyteller less likely to pick the same one again soon.
                    Find.World.StoryState.RecordRandomQuestFired(any);
                }
                StartQuest(any, worldSlate, worker);
                return;
            }
            Map map = parent.Map;
            float points = StorytellerUtility.DefaultThreatPointsNow(map);
            Slate slate = new Slate();
            slate.Set("map", map);
            slate.Set("points", points);
            option.quests.Where(q => points >= q.rootMinPoints && q.CanRun(slate, map)).TryRandomElement(out QuestScriptDef found);
            StartQuest(found, slate, worker);
        }

        /// <summary>Without a quest, it tells the player that there was nothing to find.</summary>
        private void StartQuest(QuestScriptDef questDef, Slate slate, Pawn worker)
        {
            if (questDef == null)
            {
                string text = "RR_ListeningFoundNothing".Translate(option.LabelCap);
                Messages.Message(text, parent, MessageTypeDefOf.NeutralEvent);
                Tower?.AddToLog(new RadioLogEntry(text, text));
                return;
            }
            string discoveryMethod = "RR_DiscoveredByListening".Translate(worker.Named("WORKER"));
            slate.Set("discoveryMethod", discoveryMethod);
            Quest quest = QuestUtility.GenerateQuestAndMakeAvailable(questDef, slate);
            if (!quest.hidden && questDef.sendAvailableLetter)
            {
                QuestUtility.SendLetterQuestAvailable(quest, discoveryMethod);
            }
            Tower?.AddToLog(new RadioLogEntry(quest.name, quest.description));
        }

        protected override string ProgressText()
        {
            string text = base.ProgressText();
            CompRadioTower tower = Tower;
            return option.warnsOfRaids && tower != null ? text + "\n" + "RR_RaidWarningsReady".Translate(tower.RaidWarnings, RadioConstants.MaxRaidWarnings) : text;
        }
    }

    /// <summary>Talks to the colony itself, so it needs no tower. Not every cycle has an effect. Who hears it is up to the speakers, see Intercom.cs.</summary>
    public class CompIntercomStation : CompStation<IntercomDef>
    {
        // When each option this station has announced will have worn off.
        private Dictionary<IntercomDef, int> endTicks = new Dictionary<IntercomDef, int>();

        public override SkillDef Skill => SkillDefOf.Social;

        public override JobDef Job => RadioDefOf.RR_WorkIntercomStation;

        protected override bool NeedsTower => false;

        protected override string ChooseDesc => "RR_ChooseIntercomDesc".Translate();

        public override bool WantsWorker => Intercom.Level(parent.Map, option) < RadioConstants.IntercomWorkBelowLevel;

        public override AcceptanceReport CanUseNow
        {
            get
            {
                AcceptanceReport report = base.CanUseNow;
                if (!report)
                {
                    return report;
                }
                if (Intercom.Level(parent.Map, option) >= RadioConstants.IntercomMaxLevel)
                {
                    return new AcceptanceReport("RR_IntercomAtMaximum".Translate(option.label));
                }
                return option.Worker.CanHappenNow(parent.Map);
            }
        }

        public int TicksLeft(IntercomDef announced)
        {
            return endTicks.TryGetValue(announced, out int endTick) ? Mathf.Max(0, endTick - Find.TickManager.TicksGame) : 0;
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Collections.Look(ref endTicks, "endTicks", LookMode.Def, LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && endTicks == null)
            {
                endTicks = new Dictionary<IntercomDef, int>();
            }
        }

        protected override AcceptanceReport CanChoose(IntercomDef candidate)
        {
            return candidate.Worker.CanChoose(parent.Map);
        }

        protected override void DoFind(Pawn worker)
        {
            Map map = parent.Map;
            QualityCategory quality = QualityUtility.GenerateQualityCreatedByPawn(worker.skills.GetSkill(Skill).Level, inspired: false);
            // The debug button skips CanUseNow.
            if (!option.Worker.CanHappenNow(map) || !Rand.Chance(RadioConstants.IntercomSuccessChance[quality]))
            {
                MoteMaker.ThrowText(parent.DrawPos, map, "RR_IntercomIgnored".Translate());
                return;
            }
            int level = Mathf.Min(Intercom.Level(map, option) + 1, RadioConstants.IntercomMaxLevel);
            endTicks[option] = Find.TickManager.TicksGame + level * Intercom.TicksPerLevel;
            foreach (CompIntercomSpeaker speaker in Intercom.SpeakersOn(map).ToList())
            {
                speaker.Announce();
            }
            // A result comes every hour or two, too often for a message.
            MoteMaker.ThrowText(parent.DrawPos, map, option.LabelCap + " " + level + "/" + RadioConstants.IntercomMaxLevel);
        }

        /// <summary>Like the vanilla text, but its interval is in days, which are far too long here.</summary>
        protected override string ProgressText()
        {
            string text = "ScanningProgressToGuaranteedFind".Translate() + ": " + (daysWorkingSinceLastFinding / Props.scanFindGuaranteedDays).ToStringPercent();
            if (lastScanTick <= Find.TickManager.TicksGame - 30)
            {
                return text;
            }
            int interval = Mathf.RoundToInt(Props.scanFindMtbDays / lastUserSpeed * GenDate.TicksPerDay);
            return "UserScanAbility".Translate() + ": " + lastUserSpeed.ToStringPercent() + "\n" + "ScanAverageInterval".Translate() + ": " + interval.ToStringTicksToPeriod() + "\n" + text;
        }
    }

    /// <summary>Covers the station in scannerDef and its gravship variant.</summary>
    public class WorkGiver_WorkStation : WorkGiver_OperateScanner
    {
        public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForUndefined();

        public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn)
        {
            return RadioUtility.ColonistBuildings(pawn.Map, RadioUtility.VariantsOf(ScannerDef));
        }

        public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            // Whoever is already working there may finish, so that they don't leave just before the maximum.
            if (!forced && pawn.CurJob?.targetA.Thing != t && !t.TryGetComp<CompStation>().WantsWorker)
            {
                return false;
            }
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

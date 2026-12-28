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
        // Not a static field, because this class is also loaded before the textures are.
        protected static Texture2D NothingIcon => ContentFinder<Texture2D>.Get("UI/Designators/Cancel");

        private CompPowerWhenUsed powerWhenUsed;

        public abstract SkillDef Skill { get; }

        public abstract JobDef Job { get; }

        protected CompRadioTower Tower => RadioUtility.TowerOn(parent.Map);

        protected virtual bool NeedsTower => true;

        /// <summary>Whether pawns should come here by themselves. The player can send them anyway, as long as the station can be used.</summary>
        public virtual bool WantsWorker => true;

        /// <summary>Whether someone is working here right now.</summary>
        public bool InUse => lastScanTick > Find.TickManager.TicksGame - 30;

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

        /// <summary>For stations that take turns: whether another one on the map is being used.</summary>
        protected bool AnotherInUse<T>() where T : CompStation
        {
            return RadioUtility.StationsOn<T>(parent.Map).Any(s => s != this && s.InUse);
        }

        /// <summary>The start of its RR_...Speed and RR_...Progress texts.</summary>
        protected abstract string TextKey { get; }

        /// <summary>The station's name on the debug button.</summary>
        protected abstract string DevName { get; }

        /// <summary>How the work is going. Like the vanilla scanner's text, in words that fit the station.</summary>
        protected virtual string ProgressText()
        {
            string text = ("RR_" + TextKey + "Progress").Translate() + ": " + (daysWorkingSinceLastFinding / Props.scanFindGuaranteedDays).ToStringPercent();
            if (!InUse)
            {
                return text;
            }
            int interval = Mathf.RoundToInt(Props.scanFindMtbDays / lastUserSpeed * GenDate.TicksPerDay);
            return ("RR_" + TextKey + "Speed").Translate() + ": " + lastUserSpeed.ToStringPercent() + "\n" + "RR_AverageInterval".Translate() + ": " + interval.ToStringTicksToPeriod() + "\n" + text;
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            // The vanilla scanner only has the debug button "DEV: Find now".
            foreach (Gizmo gizmo in base.CompGetGizmosExtra())
            {
                if (gizmo is Command command)
                {
                    command.defaultLabel = "DEV: Trigger " + DevName;
                }
                yield return gizmo;
            }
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
        // Only a listening station can be without one.
        protected T option;

        protected static IEnumerable<T> Options => DefDatabase<T>.AllDefs.Where(o => o.Available);

        protected abstract string ChooseDesc { get; }

        /// <summary>Whether the player can pick the option now. Otherwise it is greyed out, with the reason.</summary>
        protected virtual AcceptanceReport CanChoose(T candidate)
        {
            return true;
        }

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            option = InitialOption(respawningAfterLoad);
        }

        /// <summary>What it is set to when it is built, placed or loaded. Also covers saves where the DLC behind the chosen option is gone.</summary>
        protected virtual T InitialOption(bool respawningAfterLoad)
        {
            return option != null && option.Available ? option : Options.First();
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
            if (parent.Faction != Faction.OfPlayer)
            {
                yield break;
            }
            yield return new Command_Action
            {
                defaultLabel = option == null ? "RR_ListenForNothing".Translate() : option.LabelCap,
                defaultDesc = option == null ? ChooseDesc : ChooseDesc + "\n\n" + option.LabelCap + ": " + option.description,
                icon = option == null ? NothingIcon : option.Icon,
                action = () => Find.WindowStack.Add(new FloatMenu(MenuOptions().ToList()))
            };
        }

        protected virtual IEnumerable<FloatMenuOption> MenuOptions()
        {
            return Options.Select(MenuOption);
        }

        private FloatMenuOption MenuOption(T candidate)
        {
            AcceptanceReport canChoose = CanChoose(candidate);
            if (canChoose)
            {
                return new FloatMenuOption(candidate.LabelCap, () => Choose(candidate), candidate.Icon, Color.white);
            }
            // Without an action, the menu greys it out.
            return new FloatMenuOption(candidate.LabelCap + " (" + canChoose.Reason + ")", null, candidate.Icon, Color.gray);
        }

        /// <summary>Applies to every selected station of this kind.</summary>
        protected virtual void Choose(T chosen)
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

    /// <summary>Reaches out to other factions. Needs a tower that is transmitting, and only one can be used at a time.</summary>
    [StaticConstructorOnStartup]
    public class CompRadioStation : CompStation<BroadcastDef>
    {
        private static readonly Texture2D AnyFactionIcon = ContentFinder<Texture2D>.Get("UI/Icons/QuestionMark");

        // The faction each broadcast is aimed at. Those that aren't in it are for any faction.
        private Dictionary<BroadcastDef, Faction> targets = new Dictionary<BroadcastDef, Faction>();
        private List<BroadcastDef> tmpBroadcasts;
        private List<Faction> tmpFactions;

        private Faction Target => option.Worker.HasTarget ? targets.TryGetValue(option) : null;

        public override SkillDef Skill => SkillDefOf.Social;

        public override JobDef Job => RadioDefOf.RR_HostRadioStation;

        protected override string TextKey => "Broadcast";

        protected override string DevName => "Radio";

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
                if (!Tower.Transmitting)
                {
                    return new AcceptanceReport("RR_StationNotTransmitting".Translate());
                }
                if (AnotherInUse<CompRadioStation>())
                {
                    return new AcceptanceReport("RR_OneBroadcastAtATime".Translate());
                }
                return option.Worker.CanHappenNow(parent.Map, Target);
            }
        }

        /// <summary>Whether it could pick something up: it has power and a tower, whether or not anybody is broadcasting.</summary>
        public bool Receiving => base.CanUseNow;

        public static bool CallingForHelpOn(Map map)
        {
            return RadioUtility.StationsOn<CompRadioStation>(map).Any(s => s.CallingForHelp);
        }

        private bool CallingForHelp => option.Worker.Continuous && InUse;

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
            return RadioUtility.HasAlly ? "RR_CallingForHelp".Translate(RadioConstants.DistressHelpFactor.ToStringPercent()) : "RR_CallingWithoutAlly".Translate();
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

    /// <summary>
    /// Finds places and events on the world map, or notices raids early. Works whether or not the tower is transmitting.
    /// There can be several, but each listens for something else.
    /// </summary>
    public class CompListeningStation : CompStation<ListeningTargetDef>
    {
        // Of whoever is listening, or was last. A colonist has 1.
        private float efficiency = 1f;

        public override SkillDef Skill => SkillDefOf.Intellectual;

        public override JobDef Job => RadioDefOf.RR_WorkListeningStation;

        protected override string TextKey => "Listening";

        protected override string DevName => "Station";

        protected override string ChooseDesc => "RR_ChooseListeningTargetDesc".Translate();

        public override AcceptanceReport CanUseNow
        {
            get
            {
                AcceptanceReport report = base.CanUseNow;
                return report && option == null ? new AcceptanceReport("RR_NothingToListenFor".Translate()) : report;
            }
        }

        /// <summary>Chance that a raid on this map would be noticed right now. 0 if nobody is listening for one.</summary>
        public static float RaidNoticeChanceOn(Map map)
        {
            return RadioUtility.StationsOn<CompListeningStation>(map).Where(s => s.option != null && s.option.warnsOfRaids && s.InUse)
                .Select(s => RadioConstants.HostileCommsChance * s.efficiency).DefaultIfEmpty(0f).Max();
        }

        private bool TakenByAnother(ListeningTargetDef target)
        {
            return RadioUtility.StationsOn<CompListeningStation>(parent.Map).Any(s => s != this && s.option == target);
        }

        protected override AcceptanceReport CanChoose(ListeningTargetDef candidate)
        {
            return TakenByAnother(candidate) ? new AcceptanceReport("RR_AlreadyListenedFor".Translate()) : AcceptanceReport.WasAccepted;
        }

        /// <summary>
        /// A new one takes whatever is free. When a save is loaded, one without a target stays that way,
        /// and so does the second of two with the same target, which older versions allowed.
        /// </summary>
        protected override ListeningTargetDef InitialOption(bool respawningAfterLoad)
        {
            if (option != null && option.Available && !TakenByAnother(option))
            {
                return option;
            }
            return respawningAfterLoad ? null : Options.FirstOrDefault(o => !TakenByAnother(o));
        }

        protected override IEnumerable<FloatMenuOption> MenuOptions()
        {
            // Frees the target for another station.
            return base.MenuOptions().Append(new FloatMenuOption("RR_ListenForNothing".Translate(), () => Choose(null), NothingIcon, Color.white));
        }

        /// <summary>Only this station, even if several are selected, because no two can have the same target.</summary>
        protected override void Choose(ListeningTargetDef chosen)
        {
            option = chosen;
        }

        protected override void Work(Pawn worker)
        {
            float factor = worker.IsSlave ? RadioConstants.SlaveListeningFactor : 1f;
            Listen(factor, worker.GetStatValue(Props.scanSpeedStat) * factor, worker);
        }

        /// <summary>One tick of listening. The vanilla scanner's Used, except that the speed isn't always a pawn's. Without a worker, it is automatic.</summary>
        protected void Listen(float efficiency, float speed, Pawn worker)
        {
            this.efficiency = efficiency;
            lastUserSpeed = speed;
            lastScanTick = Find.TickManager.TicksGame;
            // Counts for as long as it goes on, and leaves the progress alone.
            if (option.warnsOfRaids)
            {
                return;
            }
            daysWorkingSinceLastFinding += speed / GenDate.TicksPerDay;
            if (TickDoesFind(speed))
            {
                DoFind(worker);
                daysWorkingSinceLastFinding = 0f;
            }
        }

        protected override void DoFind(Pawn worker)
        {
            // The debug button skips CanUseNow.
            if (option == null || option.warnsOfRaids)
            {
                return;
            }
            string discoveryMethod = worker == null ? "RR_DiscoveredAutomatically".Translate() : "RR_DiscoveredByListening".Translate(worker.Named("WORKER"));
            Quest quest = option.anyQuest ? RadioUtility.GiveRandomQuest(discoveryMethod) : GiveQuestFromList(discoveryMethod);
            if (quest == null)
            {
                string text = "RR_ListeningFoundNothing".Translate(option.LabelCap);
                Messages.Message(text, parent, MessageTypeDefOf.NeutralEvent);
                Tower?.AddToLog(new RadioLogEntry(text, text));
                return;
            }
            Tower?.AddToLog(new RadioLogEntry(quest.name, quest.description));
        }

        private Quest GiveQuestFromList(string discoveryMethod)
        {
            Map map = parent.Map;
            float points = StorytellerUtility.DefaultThreatPointsNow(map);
            Slate slate = new Slate();
            slate.Set("map", map);
            slate.Set("points", points);
            return option.quests.Where(q => points >= q.rootMinPoints && q.CanRun(slate, map)).TryRandomElement(out QuestScriptDef found)
                ? RadioUtility.GiveQuest(found, slate, discoveryMethod)
                : null;
        }

        protected override string ProgressText()
        {
            if (option == null)
            {
                return null;
            }
            if (!option.warnsOfRaids)
            {
                return base.ProgressText();
            }
            return InUse ? "RR_WatchingForRaids".Translate((RadioConstants.HostileCommsChance * efficiency).ToStringPercent()).ToString() : null;
        }
    }

    /// <summary>Listens by itself, all the time. Biotech only.</summary>
    public class CompAutomatedListeningPost : CompListeningStation
    {
        public override void CompTick()
        {
            if (CanUseNow)
            {
                Listen(RadioConstants.AutomatedListeningFactor, RadioConstants.AutomatedListeningFactor, null);
            }
        }
    }

    /// <summary>Talks to the colony itself, so it needs no tower. Not every cycle has an effect. Who hears it is up to the speakers, see Intercom.cs. Only one can be used at a time.</summary>
    public class CompIntercomStation : CompStation<IntercomDef>
    {
        // When the option this station announced last will have worn off. The others are gone, except in saves from before 0.8.
        private Dictionary<IntercomDef, int> endTicks = new Dictionary<IntercomDef, int>();

        public override SkillDef Skill => SkillDefOf.Social;

        public override JobDef Job => RadioDefOf.RR_WorkIntercomStation;

        protected override string TextKey => "Intercom";

        protected override string DevName => "Intercom";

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
                if (AnotherInUse<CompIntercomStation>())
                {
                    return new AcceptanceReport("RR_OneIntercomAtATime".Translate());
                }
                if (Intercom.Level(parent.Map, option) >= RadioConstants.IntercomMaxLevel)
                {
                    return new AcceptanceReport("RR_IntercomAtMaximum".Translate(option.label));
                }
                return option.Worker.CanHappenNow(parent.Map);
            }
        }

        /// <summary>What this station has announced, with the ticks until it has worn off.</summary>
        public IEnumerable<(IntercomDef option, int ticksLeft)> Announced()
        {
            return endTicks.Select(e => (e.Key, e.Value - Find.TickManager.TicksGame)).Where(a => a.Item2 > 0 && a.Key.Available);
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
            // A new announcement takes the place of any other.
            foreach (CompIntercomStation station in RadioUtility.StationsOn<CompIntercomStation>(map))
            {
                station.endTicks.Clear();
            }
            endTicks[option] = Find.TickManager.TicksGame + level * Intercom.TicksPerLevel;
            foreach (CompIntercomSpeaker speaker in Intercom.SpeakersOn(map).ToList())
            {
                speaker.Announce();
            }
            // A result comes every hour or two, too often for a message.
            MoteMaker.ThrowText(parent.DrawPos, map, option.LabelCap);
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

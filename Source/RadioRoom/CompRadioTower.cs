using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace RadioRoom
{
    public class CompProperties_RadioTower : CompProperties
    {
        public float receivePower = 50f;
        public float transmitPower = 200f;

        public CompProperties_RadioTower()
        {
            compClass = typeof(CompRadioTower);
        }
    }

    [StaticConstructorOnStartup]
    public class CompRadioTower : ThingComp
    {
        private static readonly Texture2D ReceiveIcon = ContentFinder<Texture2D>.Get("UI/Commands/RR_Receive");
        private static readonly Texture2D TransmitIcon = ContentFinder<Texture2D>.Get("UI/Commands/RR_Transmit");

        private bool transmitting;
        private BroadcastDef broadcast;

        // Both only advance while the tower is working. The broadcast timer restarts when the mode or show changes.
        private int dayTicks;
        private int broadcastTicks;

        private CompPowerTrader power;

        private CompProperties_RadioTower Props => (CompProperties_RadioTower)props;

        public bool Transmitting => transmitting;

        public BroadcastDef Broadcast => broadcast;

        public bool IsPrimary => RadioUtility.TowerOn(parent.Map) == this;

        private bool Roofed => parent.OccupiedRect().Any(c => c.Roofed(parent.Map));

        public bool Working => parent.Spawned && power.PowerOn && !Roofed && IsPrimary;

        public IEnumerable<Building_ShowDatabase> LinkedDatabases => parent.Map.listerBuildings.AllBuildingsColonistOfClass<Building_ShowDatabase>()
            .Where(d => RadioUtility.InRadioRange(d.TrueCenter(), parent.TrueCenter()));

        private IEnumerable<CompRadioStation> LinkedStations => parent.Map.listerBuildings.AllBuildingsColonistOfDef(RadioDefOf.RR_RadioStation)
            .Where(s => RadioUtility.InRadioRange(s.TrueCenter(), parent.TrueCenter()))
            .Select(s => s.TryGetComp<CompRadioStation>());

        /// <summary>Whether the tower is sending anything out. Without a database it has nothing to send.</summary>
        private bool OnAir => transmitting && LinkedDatabases.Any();

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            power = parent.TryGetComp<CompPowerTrader>();
            if (broadcast == null)
            {
                broadcast = DefDatabase<BroadcastDef>.AllDefsListForReading[0];
            }
            UpdatePower();
        }

        public override void PostExposeData()
        {
            Scribe_Values.Look(ref transmitting, "transmitting", false);
            Scribe_Defs.Look(ref broadcast, "broadcast");
            Scribe_Values.Look(ref dayTicks, "dayTicks", 0);
            Scribe_Values.Look(ref broadcastTicks, "broadcastTicks", 0);
        }

        private void UpdatePower()
        {
            power.PowerOutput = 0f - (transmitting ? Props.transmitPower : Props.receivePower);
        }

        public override void CompTickRare()
        {
            UpdatePower();
            if (!Working)
            {
                return;
            }
            dayTicks += GenTicks.TickRareInterval;
            if (dayTicks >= GenDate.TicksPerDay)
            {
                dayTicks = 0;
                DailyQuestAndRaidCheck();
            }
            if (!OnAir)
            {
                return;
            }
            broadcastTicks += GenTicks.TickRareInterval;
            // If the show can't do anything yet (no hostiles, no friendly faction), hold the roll until it can.
            if (broadcastTicks >= GenDate.TicksPerDay && broadcast.Worker.CanHappenNow(parent.Map, fromTower: true) && MatchingShows().Any())
            {
                broadcastTicks = 0;
                if (Rand.Chance(DailyChance()))
                {
                    DoBroadcast();
                }
            }
        }

        private void DailyQuestAndRaidCheck()
        {
            RadioTuningDef tuning = RadioUtility.Tuning;
            bool onAir = OnAir;
            if (Rand.Chance(tuning.baselineQuestsPerDay * (onAir ? tuning.transmitQuestBonus : tuning.receiveQuestBonus)))
            {
                RadioUtility.TryGiveExtraQuest();
            }
            if (onAir && Rand.Chance(tuning.mechRaidChancePerQuadrum / GenDate.DaysPerQuadrum) && RadioUtility.QueueMechRaid(parent.Map))
            {
                Messages.Message("RR_MechsTracedSignal".Translate(), parent, MessageTypeDefOf.NegativeEvent);
            }
        }

        private void DoBroadcast()
        {
            if (MatchingShows().TryRandomElementByWeight(s => s.parent.stackCount, out CompRadioShow show))
            {
                broadcast.Worker.Broadcast(parent.Map, show.Quality);
            }
        }

        private IEnumerable<CompRadioShow> MatchingShows()
        {
            return LinkedDatabases.SelectMany(d => d.CountedShows(broadcast));
        }

        private float DatabaseChance()
        {
            return RadioUtility.Tuning.chancePerDatabase * LinkedDatabases.Count(d => d.CountedShows(broadcast).Any());
        }

        private float StationChance()
        {
            return LinkedStations.Select(s => s.CurrentBonus).DefaultIfEmpty(0f).Max();
        }

        private float DailyChance()
        {
            float chance = broadcast.baseDailyChance + DatabaseChance() + Building_ShowDatabase.ShowChance(MatchingShows()) + StationChance();
            return Mathf.Clamp01(chance * broadcast.Worker.DailyChanceFactor);
        }

        private void SetMode(bool transmit)
        {
            if (transmitting != transmit)
            {
                transmitting = transmit;
                broadcastTicks = 0;
                UpdatePower();
            }
        }

        private void SetBroadcast(BroadcastDef newBroadcast)
        {
            if (broadcast != newBroadcast)
            {
                broadcast = newBroadcast;
                broadcastTicks = 0;
            }
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            if (parent.Faction != Faction.OfPlayer)
            {
                yield break;
            }
            yield return new Command_Action
            {
                defaultLabel = (transmitting ? "RR_ModeTransmit" : "RR_ModeReceive").Translate(),
                defaultDesc = "RR_ModeDesc".Translate(Props.receivePower, Props.transmitPower, RadioUtility.Tuning.receiveQuestBonus.ToStringPercent(), RadioUtility.Tuning.transmitQuestBonus.ToStringPercent()),
                icon = transmitting ? TransmitIcon : ReceiveIcon,
                action = () => SetMode(!transmitting)
            };
            if (transmitting)
            {
                yield return new Command_Action
                {
                    defaultLabel = "RR_ChooseBroadcast".Translate(broadcast.label),
                    defaultDesc = "RR_ChooseBroadcastDesc".Translate() + "\n\n" + broadcast.LabelCap + ": " + broadcast.description,
                    icon = broadcast.showDef.uiIcon,
                    action = () => Find.WindowStack.Add(new FloatMenu(DefDatabase<BroadcastDef>.AllDefs
                        .Select(b => new FloatMenuOption(b.LabelCap, () => SetBroadcast(b), b.showDef)).ToList()))
                };
            }
            if (DebugSettings.ShowDevGizmos)
            {
                yield return new Command_Action
                {
                    defaultLabel = "DEV: Finish broadcast day",
                    action = () => broadcastTicks = GenDate.TicksPerDay
                };
                yield return new Command_Action
                {
                    defaultLabel = "DEV: Broadcast now",
                    action = DoBroadcast
                };
                yield return new Command_Action
                {
                    defaultLabel = "DEV: Extra quest",
                    action = () => RadioUtility.TryGiveExtraQuest()
                };
            }
        }

        public override string CompInspectStringExtra()
        {
            if (!parent.Spawned)
            {
                return null;
            }
            if (!IsPrimary)
            {
                return "RR_TowerNotPrimary".Translate();
            }
            if (Roofed)
            {
                return "RR_TowerRoofed".Translate();
            }
            RadioTuningDef tuning = RadioUtility.Tuning;
            if (!transmitting)
            {
                return "RR_TowerReceiving".Translate(tuning.receiveQuestBonus.ToStringPercent());
            }
            int databases = LinkedDatabases.Count();
            if (databases == 0)
            {
                return "RR_TowerNoDatabase".Translate(tuning.linkRadius);
            }
            StringBuilder sb = new StringBuilder();
            sb.Append("RR_TowerTransmitting".Translate(broadcast.label, tuning.transmitQuestBonus.ToStringPercent()));
            if (!MatchingShows().Any())
            {
                sb.AppendInNewLine("RR_TowerNoShows".Translate(broadcast.showDef.label));
                return sb.ToString();
            }
            sb.AppendInNewLine("RR_TowerChance".Translate(DailyChance().ToStringPercent("0.#"), broadcast.baseDailyChance.ToStringPercent(), DatabaseChance().ToStringPercent(),
                Building_ShowDatabase.ShowChance(MatchingShows()).ToStringPercent("0.##"), StationChance().ToStringPercent("0.#")));
            AcceptanceReport report = broadcast.Worker.CanHappenNow(parent.Map, fromTower: true);
            if (!report)
            {
                sb.AppendInNewLine("RR_TowerWaiting".Translate(report.Reason));
            }
            else
            {
                sb.AppendInNewLine("RR_TowerNextCheck".Translate(Mathf.Max(0, GenDate.TicksPerDay - broadcastTicks).ToStringTicksToPeriod()));
            }
            return sb.ToString();
        }
    }
}

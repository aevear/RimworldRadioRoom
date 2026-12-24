using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimRadio
{
    [StaticConstructorOnStartup]
    public class CompRadioTower : ThingComp
    {
        private static readonly Texture2D TransmitIcon = ContentFinder<Texture2D>.Get("UI/Commands/RR_Transmit");
        private static readonly Material LightGlow = MaterialPool.MatFrom("Things/Building/RR_TowerLightGlow", ShaderDatabase.MoteGlow);
        private static readonly MaterialPropertyBlock LightProperties = new MaterialPropertyBlock();

        // The red lamp on both masts, as shares of the drawn size. They are painted in the same spot.
        private const float LightOffset = 0.061f;
        private const float LightGlowSize = 0.4f;
        private const float LightBlinksPerSecond = 0.35f;
        private const float LightMaxAlpha = 0.8f;

        private const int MaxLogEntries = 100;

        private bool transmitting;

        // Only advances while the tower is working.
        private int dayTicks;

        // A broadcast that is waiting until it can do something. Null if there is none.
        private BroadcastDef heldBroadcast;
        private QualityCategory heldQuality;

        private List<RadioLogEntry> log = new List<RadioLogEntry>();

        private CompPowerTrader power;

        public bool Transmitting => transmitting;

        /// <summary>What the radio has led to, oldest first.</summary>
        public List<RadioLogEntry> Log => log;

        public bool IsPrimary => RadioUtility.TowerOn(parent.Map) == this;

        private bool Roofed => parent.OccupiedRect().Any(c => c.Roofed(parent.Map));

        public bool Working => parent.Spawned && power.PowerOn && !Roofed && IsPrimary;

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            power = parent.TryGetComp<CompPowerTrader>();
            UpdatePower();
        }

        public override void PostExposeData()
        {
            Scribe_Values.Look(ref transmitting, "transmitting", false);
            Scribe_Values.Look(ref dayTicks, "dayTicks", 0);
            Scribe_Defs.Look(ref heldBroadcast, "heldBroadcast");
            Scribe_Values.Look(ref heldQuality, "heldQuality", QualityCategory.Normal);
            Scribe_Collections.Look(ref log, "log", LookMode.Deep);
            // Missing in saves from before the log was added.
            if (Scribe.mode == LoadSaveMode.PostLoadInit && log == null)
            {
                log = new List<RadioLogEntry>();
            }
        }

        private void UpdatePower()
        {
            power.PowerOutput = 0f - (transmitting ? RadioConstants.TowerPowerTransmitting : RadioConstants.TowerPowerReceiving);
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
            if (transmitting && heldBroadcast != null && heldBroadcast.Worker.CanHappenNow(parent.Map))
            {
                BroadcastDef broadcast = heldBroadcast;
                heldBroadcast = null;
                Broadcast(broadcast, heldQuality);
            }
        }

        private void DailyQuestAndRaidCheck()
        {
            if (Rand.Chance(RadioConstants.BaselineQuestsPerDay * (transmitting ? RadioConstants.TransmitQuestBonus : RadioConstants.ReceiveQuestBonus)))
            {
                RadioUtility.TryGiveExtraQuest();
            }
            if (transmitting && Rand.Chance(RadioConstants.MechRaidChancePerQuadrum / GenDate.DaysPerQuadrum) && RadioUtility.QueueMechRaid(parent.Map))
            {
                string text = "RR_MechsTracedSignal".Translate();
                Messages.Message(text, parent, MessageTypeDefOf.NegativeEvent);
                AddToLog(new RadioLogEntry(text, text));
            }
        }

        /// <summary>Whether a radio station could do any good with this broadcast. The rejection reason is shown to the player.</summary>
        public AcceptanceReport CanSend(BroadcastDef broadcast)
        {
            if (!broadcast.heldUntilNeeded)
            {
                return broadcast.Worker.CanHappenNow(parent.Map);
            }
            return heldBroadcast == null ? AcceptanceReport.WasAccepted : new AcceptanceReport("RR_AlreadyHeld".Translate(heldBroadcast.label));
        }

        public void Send(BroadcastDef broadcast, QualityCategory quality)
        {
            if (broadcast.heldUntilNeeded && !broadcast.Worker.CanHappenNow(parent.Map))
            {
                heldBroadcast = broadcast;
                heldQuality = quality;
                Messages.Message("RR_BroadcastHeld".Translate(broadcast.LabelCap, quality.GetLabel()), parent, MessageTypeDefOf.PositiveEvent);
                return;
            }
            Broadcast(broadcast, quality);
        }

        private void Broadcast(BroadcastDef broadcast, QualityCategory quality)
        {
            RadioLogEntry entry = broadcast.Worker.Broadcast(parent.Map, quality);
            if (entry == null)
            {
                string text = "RR_NobodyAnswered".Translate(broadcast.LabelCap);
                Messages.Message(text, parent, MessageTypeDefOf.NeutralEvent);
                entry = new RadioLogEntry(text, text);
            }
            AddToLog(entry);
        }

        public void AddToLog(RadioLogEntry entry)
        {
            log.Add(entry);
            if (log.Count > MaxLogEntries)
            {
                log.RemoveAt(0);
            }
        }

        /// <summary>The lamp on the mast blinks softly while the tower has power.</summary>
        public override void PostDraw()
        {
            if (!power.PowerOn)
            {
                return;
            }
            float drawSize = parent.def.graphicData.drawSize.y;
            Vector3 pos = parent.DrawPos;
            pos.y = AltitudeLayer.VisEffects.AltitudeFor();
            pos.z += LightOffset * drawSize;
            Vector3 scale = new Vector3(LightGlowSize * drawSize, 1f, LightGlowSize * drawSize);
            LightProperties.SetColor(ShaderPropertyIDs.Color, new Color(1f, 0.15f, 0.1f, LightMaxAlpha * Pulser.PulseBrightness(LightBlinksPerSecond, 1f)));
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(pos, Quaternion.identity, scale), LightGlow, 0, null, 0, LightProperties);
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            if (parent.Faction != Faction.OfPlayer)
            {
                yield break;
            }
            yield return new Command_Toggle
            {
                defaultLabel = "RR_Transmit".Translate(),
                defaultDesc = "RR_TransmitDesc".Translate(RadioConstants.TowerPowerReceiving, RadioConstants.TowerPowerTransmitting, RadioConstants.ReceiveQuestBonus.ToStringPercent(), RadioConstants.TransmitQuestBonus.ToStringPercent()),
                icon = TransmitIcon,
                isActive = () => transmitting,
                toggleAction = () =>
                {
                    transmitting = !transmitting;
                    UpdatePower();
                }
            };
            if (DebugSettings.ShowDevGizmos)
            {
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
            string text = transmitting
                ? "RR_TowerTransmitting".Translate(RadioConstants.TransmitQuestBonus.ToStringPercent())
                : "RR_TowerReceiving".Translate(RadioConstants.ReceiveQuestBonus.ToStringPercent());
            if (heldBroadcast != null)
            {
                AcceptanceReport report = transmitting ? heldBroadcast.Worker.CanHappenNow(parent.Map) : new AcceptanceReport("RR_StationNotTransmitting".Translate());
                if (!report)
                {
                    text += "\n" + "RR_TowerHolding".Translate(heldBroadcast.LabelCap, heldQuality.GetLabel(), report.Reason);
                }
            }
            return text;
        }
    }
}

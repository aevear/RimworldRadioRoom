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

        // Raids that will be announced early, thanks to a listening station.
        private int raidWarnings;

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
            Scribe_Values.Look(ref raidWarnings, "raidWarnings", 0);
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
        }

        public int RaidWarnings => raidWarnings;

        public AcceptanceReport CanStoreRaidWarning => raidWarnings < RadioConstants.MaxRaidWarnings
            ? AcceptanceReport.WasAccepted
            : new AcceptanceReport("RR_EnoughRaidWarnings".Translate());

        public void StoreRaidWarning()
        {
            raidWarnings = Mathf.Min(raidWarnings + 1, RadioConstants.MaxRaidWarnings);
            Messages.Message("RR_RaidWarningStored".Translate(), parent, MessageTypeDefOf.PositiveEvent);
        }

        public bool TryUseRaidWarning()
        {
            if (raidWarnings == 0 || !Working)
            {
                return false;
            }
            raidWarnings--;
            return true;
        }

        public void WarnOfRaid(Faction faction, int delayTicks)
        {
            string label = "RR_LetterRaidWarning".Translate(faction.Name);
            string text = "RR_LetterRaidWarningText".Translate(faction.NameColored, Mathf.RoundToInt(delayTicks / (float)GenDate.TicksPerHour));
            Find.LetterStack.ReceiveLetter(label, text, LetterDefOf.NegativeEvent, parent, faction);
            AddToLog(new RadioLogEntry(label, text));
        }

        /// <summary>Sends a finished broadcast. A null target is any faction.</summary>
        public void Send(BroadcastDef broadcast, QualityCategory quality, Faction target)
        {
            RadioLogEntry entry = broadcast.Worker.Broadcast(parent.Map, quality, target);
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
                defaultDesc = "RR_TransmitDesc".Translate(RadioConstants.TowerPowerReceiving, RadioConstants.TowerPowerTransmitting),
                icon = TransmitIcon,
                isActive = () => transmitting,
                toggleAction = () =>
                {
                    transmitting = !transmitting;
                    UpdatePower();
                }
            };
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
            return (transmitting ? "RR_TowerTransmitting" : "RR_TowerReceiving").Translate();
        }
    }
}

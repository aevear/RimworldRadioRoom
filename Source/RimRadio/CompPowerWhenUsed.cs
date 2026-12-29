using System.Linq;
using RimWorld;
using Verse;

namespace RimRadio
{
    /// <summary>Draws full power while someone works here and idlePowerDraw otherwise. Needs tickerType Rare.</summary>
    public class CompPowerWhenUsed : ThingComp
    {
        private const int IdleAfterTicks = 30;

        private CompPowerTrader power;
        private int lastUsedTick = -9999;

        protected virtual bool InUse => Find.TickManager.TicksGame - lastUsedTick <= IdleAfterTicks;

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            power = parent.TryGetComp<CompPowerTrader>();
            UpdatePower();
        }

        public void Notify_Used()
        {
            lastUsedTick = Find.TickManager.TicksGame;
            UpdatePower();
        }

        public override void CompTickRare()
        {
            UpdatePower();
        }

        private void UpdatePower()
        {
            // Negated, not 0f - x: the game would show "-0 W" for an idle station.
            power.PowerOutput = -(InUse ? power.Props.PowerConsumption : power.Props.idlePowerDraw);
        }
    }

    /// <summary>For the wall speaker: in use while someone works at any intercom station on the map.</summary>
    public class CompSpeakerPower : CompPowerWhenUsed
    {
        protected override bool InUse => RadioUtility.StationsOn<CompIntercomStation>(parent.Map).Any(s => s.InUse);
    }
}

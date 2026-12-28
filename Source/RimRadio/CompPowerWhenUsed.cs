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

        private bool InUse => Find.TickManager.TicksGame - lastUsedTick <= IdleAfterTicks;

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
}

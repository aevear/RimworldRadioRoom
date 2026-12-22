using RimWorld;
using Verse;

namespace RadioRoom
{
    public class CompProperties_PowerWhenUsed : CompProperties
    {
        public CompProperties_PowerWhenUsed()
        {
            compClass = typeof(CompPowerWhenUsed);
        }
    }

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
            power.PowerOutput = 0f - (InUse ? power.Props.PowerConsumption : power.Props.idlePowerDraw);
        }
    }

    public class Building_RecordingBooth : Building_WorkTable
    {
        private CompPowerWhenUsed powerWhenUsed;

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            powerWhenUsed = GetComp<CompPowerWhenUsed>();
        }

        public override void UsedThisTick()
        {
            base.UsedThisTick();
            powerWhenUsed?.Notify_Used();
        }
    }
}

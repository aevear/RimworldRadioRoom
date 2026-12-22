using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace RadioRoom
{
    [DefOf]
    public static class RadioDefOf
    {
        public static RadioTuningDef RR_Tuning;

        public static ThingDef RR_RadioTower;
        public static ThingDef RR_RadioShowDatabase;
        public static ThingDef RR_RadioStation;

        public static JobDef RR_HostRadioStation;
        public static JobDef RR_PlayShow;

        public static QuestScriptDef RR_RadioRecruit;
        public static HistoryEventDef RR_RadioShow;

        static RadioDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(RadioDefOf));
        }
    }

    /// <summary>Balance numbers shared by all broadcasts. See Defs/RadioDefs/RadioTuning.xml.</summary>
    public class RadioTuningDef : Def
    {
        public float linkRadius = 20f;

        public float chancePerDatabase = 0.05f;
        public SimpleCurve chancePerShow;
        public float maxShowChance = 0.3f;
        public bool playedShowsCount = true;

        public float stationChance = 0.05f;
        public float stationSharedRoomFactor = 0.5f;
        public int stationCycleTicks = 4000;
        public float stationXpPerCycle = 40f;
        public int stationBonusTicks = 120000;
        public int stationRefreshTicks = 60000;

        public SimpleCurve backfireChance;

        public float baselineQuestsPerDay = 0.15f;
        public float receiveQuestBonus = 0.15f;
        public float transmitQuestBonus = 0.4f;
        public float mechRaidChancePerQuadrum = 0.08f;

        public FloatRange raidDelayHours = new FloatRange(4f, 16f);
        public int playShowTicks = 600;

        public override IEnumerable<string> ConfigErrors()
        {
            foreach (string error in base.ConfigErrors())
            {
                yield return error;
            }
            if (chancePerShow == null)
            {
                yield return "chancePerShow is missing";
            }
            if (backfireChance == null)
            {
                yield return "backfireChance is missing";
            }
        }
    }

    public class GiftOption
    {
        public ThingDef thingDef;
        public float weight = 1f;
    }

    /// <summary>One kind of show and what happens when it is played or transmitted.</summary>
    public class BroadcastDef : Def
    {
        public Type workerClass;
        public ThingDef showDef;
        public float baseDailyChance = 0.02f;
        public bool playerPicksFaction;

        // Goodwill and animosity
        public SimpleCurve playGoodwill;
        public SimpleCurve broadcastGoodwill;
        public SimpleCurve raidChance;
        public SimpleCurve mechRaidChance;

        // Charity
        public SimpleCurve giftValueMin;
        public SimpleCurve giftValueMax;
        public List<GiftOption> gifts;

        // Recruitment and distress. Shows without this curve always reach someone when played.
        public SimpleCurve playChance;

        // Recruitment
        public float ideologyBonus;
        public float ideologyMatchChance = 0.5f;
        public SimpleCurve recruitSkillOffset;
        public QualityCategory goodTraitsMinQuality = QualityCategory.Excellent;
        public List<TraitDef> badTraits;

        // Distress
        public int playMinGoodwill;
        public int broadcastMinGoodwill = 75;
        public SimpleCurve fighterCount;
        public int legendaryGoodwill;

        // Backfires
        public int backfireGoodwill = -15;
        public float backfireRaidFactor = 0.5f;

        [Unsaved(false)]
        private BroadcastWorker workerInt;

        public BroadcastWorker Worker
        {
            get
            {
                if (workerInt == null)
                {
                    workerInt = (BroadcastWorker)Activator.CreateInstance(workerClass);
                    workerInt.def = this;
                }
                return workerInt;
            }
        }

        public override IEnumerable<string> ConfigErrors()
        {
            foreach (string error in base.ConfigErrors())
            {
                yield return error;
            }
            if (workerClass == null || !typeof(BroadcastWorker).IsAssignableFrom(workerClass))
            {
                yield return "workerClass must be a BroadcastWorker";
            }
            if (showDef == null)
            {
                yield return "showDef is missing";
            }
        }
    }
}

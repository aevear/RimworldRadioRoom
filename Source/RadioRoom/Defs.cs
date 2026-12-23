using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace RadioRoom
{
    [DefOf]
    public static class RadioDefOf
    {
        public static ThingDef RR_RecordingBooth;
        public static ThingDef RR_RadioTower;
        public static ThingDef RR_RadioShowDatabase;
        public static ThingDef RR_RadioStation;

        // The gravship variants are null without Odyssey.
        [MayRequireOdyssey] public static ThingDef RR_GravRecordingBooth;
        [MayRequireOdyssey] public static ThingDef RR_GravRadioTower;
        [MayRequireOdyssey] public static ThingDef RR_GravRadioStation;

        public static ResearchProjectDef RR_BroadcastingBasics;
        public static ResearchProjectDef RR_RadioCommunications;

        public static JobDef RR_HostRadioStation;
        public static JobDef RR_PlayShow;

        public static QuestScriptDef RR_RadioRecruit;
        public static HistoryEventDef RR_RadioShow;

        static RadioDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(RadioDefOf));
        }
    }

    /// <summary>One kind of broadcast. Its numbers are in RadioConstants, and its worker applies them.</summary>
    public class BroadcastDef : Def
    {
        public Type workerClass;
        public ThingDef showDef;
        public RecipeDef recipeDef;
        public bool playerPicksFaction;

        // Recruitment: recruits drawn by broadcasts of at least this quality never have the traits below.
        public QualityCategory goodTraitsMinQuality = QualityCategory.Excellent;
        public List<TraitDef> badTraits;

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
            if (recipeDef == null)
            {
                yield return "recipeDef is missing";
            }
        }
    }
}

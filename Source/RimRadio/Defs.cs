using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimRadio
{
    [DefOf]
    public static class RadioDefOf
    {
        public static ThingDef RR_RadioTower;
        public static ThingDef RR_RadioStation;
        public static ThingDef RR_ListeningStation;

        // The gravship variants are null without Odyssey.
        [MayRequireOdyssey] public static ThingDef RR_GravRadioTower;
        [MayRequireOdyssey] public static ThingDef RR_GravRadioStation;
        [MayRequireOdyssey] public static ThingDef RR_GravListeningStation;

        public static ResearchProjectDef RR_BroadcastingBasics;
        public static ResearchProjectDef RR_RadioCommunications;

        public static JobDef RR_HostRadioStation;
        public static JobDef RR_WorkListeningStation;
        public static JoyGiverDef RR_ListenToRadio;

        public static QuestScriptDef RR_RadioRecruit;
        public static HistoryEventDef RR_RadioShow;

        static RadioDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(RadioDefOf));
        }
    }

    /// <summary>Something a station can be set to.</summary>
    public abstract class RadioOptionDef : Def
    {
        public string iconPath;

        [Unsaved(false)]
        private Texture2D iconInt;

        public Texture2D Icon => iconInt ??= ContentFinder<Texture2D>.Get(iconPath);

        public virtual bool Available => true;

        public override IEnumerable<string> ConfigErrors()
        {
            foreach (string error in base.ConfigErrors())
            {
                yield return error;
            }
            if (iconPath.NullOrEmpty())
            {
                yield return "iconPath is missing";
            }
        }
    }

    /// <summary>What a listening station can listen for. A find is one of the quests that can happen at that moment.</summary>
    public class ListeningTargetDef : RadioOptionDef
    {
        public List<QuestScriptDef> quests = new List<QuestScriptDef>();

        /// <summary>False if every quest belongs to a DLC that isn't active.</summary>
        public override bool Available => quests.Count > 0;
    }

    /// <summary>One kind of broadcast. Its numbers are in RadioConstants, and its worker applies them.</summary>
    public class BroadcastDef : RadioOptionDef
    {
        public Type workerClass;

        // The tower keeps the broadcast until it can do something, instead of the station being unusable until then.
        public bool heldUntilNeeded;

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
        }
    }
}

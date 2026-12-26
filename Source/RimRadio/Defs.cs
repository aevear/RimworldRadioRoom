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
        public static ThingDef RR_IntercomStation;
        public static ThingDef RR_IntercomSpeaker;

        // Both are null without Biotech.
        [MayRequireBiotech] public static ThingDef RR_AutomatedListeningPost;
        [MayRequireBiotech] public static ThingDef SubcoreHigh;

        // The gravship variants are null without Odyssey.
        [MayRequireOdyssey] public static ThingDef RR_GravRadioTower;
        [MayRequireOdyssey] public static ThingDef RR_GravRadioStation;
        [MayRequireOdyssey] public static ThingDef RR_GravListeningStation;
        [MayRequireOdyssey] public static ThingDef RR_GravIntercomStation;

        public static ResearchProjectDef RR_BroadcastingBasics;
        public static ResearchProjectDef RR_RadioCommunications;

        public static JobDef RR_HostRadioStation;
        public static JobDef RR_WorkListeningStation;
        public static JobDef RR_WorkIntercomStation;
        public static JoyGiverDef RR_ListenToRadio;

        // The intercom's buffs. DefPatches fills in their levels.
        public static HediffDef RR_RaisedMood;
        public static HediffDef RR_WorkDrive;
        public static HediffDef RR_CalmVoices;
        public static HediffDef RR_StrengthenedFaith;
        public static HediffDef RR_SuppressedSlave;
        // From the Distress Broadcast, over the intercom.
        public static HediffDef RR_RallyingCall;
        public static ThoughtDef RR_RaisedMoodThought;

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

    /// <summary>What a listening station can listen for. A find is one of the quests that can happen at that moment, or any random quest. One target watches for raids instead, for as long as someone listens.</summary>
    public class ListeningTargetDef : RadioOptionDef
    {
        public List<QuestScriptDef> quests = new List<QuestScriptDef>();

        // A find is any quest the storyteller could have offered, instead of one from the list.
        public bool anyQuest;

        // Holds back raids for as long as someone listens, instead of finding quests (RaidWarning.cs).
        public bool warnsOfRaids;

        /// <summary>False if every quest belongs to a DLC that isn't active.</summary>
        public override bool Available => warnsOfRaids || anyQuest || quests.Count > 0;
    }

    /// <summary>One thing the intercom can be used for. Its numbers are in RadioConstants, and its worker applies them.</summary>
    public class IntercomDef : RadioOptionDef
    {
        public Type workerClass = typeof(IntercomWorker);

        // The buff it gives.
        public HediffDef buff;

        [Unsaved(false)]
        private IntercomWorker workerInt;

        public IntercomWorker Worker
        {
            get
            {
                if (workerInt == null)
                {
                    workerInt = (IntercomWorker)Activator.CreateInstance(workerClass);
                    workerInt.def = this;
                }
                return workerInt;
            }
        }

        public override bool Available => Worker.Available;

        public override IEnumerable<string> ConfigErrors()
        {
            foreach (string error in base.ConfigErrors())
            {
                yield return error;
            }
            if (workerClass == null || !typeof(IntercomWorker).IsAssignableFrom(workerClass))
            {
                yield return "workerClass must be an IntercomWorker";
            }
            if (buff == null || !buff.HasComp(typeof(HediffComp_IntercomBuff)))
            {
                yield return "buff must be a hediff with a HediffComp_IntercomBuff";
            }
        }
    }

    /// <summary>One kind of broadcast. Its numbers are in RadioConstants, and its worker applies them.</summary>
    public class BroadcastDef : RadioOptionDef
    {
        public Type workerClass;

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

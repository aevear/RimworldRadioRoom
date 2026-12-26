using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using RimWorld.QuestGen;
using UnityEngine;
using Verse;

namespace RimRadio
{
    public static class RadioUtility
    {
        public static bool IdeologyMatters => ModsConfig.IdeologyActive && !Find.IdeoManager.classicMode;

        // Each building and its gravship variant, if Odyssey is active.
        public static IEnumerable<ThingDef> TowerDefs => new[] { RadioDefOf.RR_RadioTower, RadioDefOf.RR_GravRadioTower }.Where(d => d != null);

        public static IEnumerable<ThingDef> RadioStationDefs => new[] { RadioDefOf.RR_RadioStation, RadioDefOf.RR_GravRadioStation }.Where(d => d != null);

        public static IEnumerable<ThingDef> ListeningStationDefs => new[] { RadioDefOf.RR_ListeningStation, RadioDefOf.RR_GravListeningStation }.Where(d => d != null);

        /// <summary>Everything that listens, also without a colonist.</summary>
        public static IEnumerable<ThingDef> ListeningPostDefs => ListeningStationDefs.Append(RadioDefOf.RR_AutomatedListeningPost).Where(d => d != null);

        public static IEnumerable<ThingDef> IntercomStationDefs => new[] { RadioDefOf.RR_IntercomStation, RadioDefOf.RR_GravIntercomStation }.Where(d => d != null);

        /// <summary>Everything the intercom can be heard from.</summary>
        public static IEnumerable<ThingDef> IntercomSpeakerDefs => IntercomStationDefs.Append(RadioDefOf.RR_IntercomSpeaker);

        /// <summary>The station itself and its gravship variant.</summary>
        public static IEnumerable<ThingDef> VariantsOf(ThingDef station)
        {
            return new[] { RadioStationDefs, ListeningStationDefs, IntercomStationDefs }.First(defs => defs.Contains(station));
        }

        public static IEnumerable<Building> ColonistBuildings(Map map, IEnumerable<ThingDef> defs)
        {
            // The game reuses one list for every call, so copy it.
            return defs.SelectMany(d => map.listerBuildings.AllBuildingsColonistOfDef(d).ToList());
        }

        public static IEnumerable<T> CompsOn<T>(Map map, IEnumerable<ThingDef> defs) where T : ThingComp
        {
            return ColonistBuildings(map, defs).Select(b => b.GetComp<T>()).Where(c => c != null);
        }

        /// <summary>Every station of one kind on the map.</summary>
        public static IEnumerable<T> StationsOn<T>(Map map) where T : CompStation
        {
            return CompsOn<T>(map, RadioStationDefs.Concat(ListeningPostDefs).Concat(IntercomStationDefs));
        }

        /// <summary>The map's working radio tower. A gravship can land its own next to another, but only the first counts, and the base's comes first.</summary>
        public static CompRadioTower TowerOn(Map map)
        {
            return map == null ? null : ColonistBuildings(map, TowerDefs).FirstOrDefault()?.TryGetComp<CompRadioTower>();
        }

        /// <summary>Whether the map's tower is on the air right now.</summary>
        public static bool TransmittingOn(Map map)
        {
            CompRadioTower tower = TowerOn(map);
            return tower != null && tower.Working && tower.Transmitting;
        }

        public static bool InSpace(Map map)
        {
            return map.Tile.Valid && map.Tile.LayerDef.isSpace;
        }

        public static IEnumerable<Faction> VisibleFactions()
        {
            return Find.FactionManager.AllFactionsVisible.Where(f => !f.IsPlayer && !f.defeated && !f.temporary);
        }

        public static IEnumerable<Faction> FriendlyFactions()
        {
            return VisibleFactions().Where(f => f.HasGoodwill && !f.HostileTo(Faction.OfPlayer));
        }

        public static bool HasAlly => VisibleFactions().Any(f => f.PlayerRelationKind == FactionRelationKind.Ally);

        /// <summary>Changes goodwill quietly and returns the change that was applied, for use in a letter.</summary>
        public static int ChangeGoodwill(Faction faction, int amount)
        {
            int before = faction.PlayerGoodwill;
            faction.TryAffectGoodwillWith(Faction.OfPlayer, amount, canSendMessage: false, canSendHostilityLetter: true, RadioDefOf.RR_RadioShow);
            return faction.PlayerGoodwill - before;
        }

        /// <summary>Any quest the storyteller could offer, picked the same way. Null if there is none.</summary>
        public static Quest GiveRandomQuest(string discoveryMethod)
        {
            // The game picks random quests for the whole world, not for a map.
            float points = StorytellerUtility.DefaultThreatPointsNow(Find.World);
            QuestScriptDef questDef = NaturalRandomQuestChooser.ChooseNaturalRandomQuest(points, Find.World);
            if (questDef == null)
            {
                return null;
            }
            // Makes the storyteller less likely to pick the same one again soon.
            Find.World.StoryState.RecordRandomQuestFired(questDef);
            Slate slate = new Slate();
            slate.Set("points", points);
            return GiveQuest(questDef, slate, discoveryMethod);
        }

        public static Quest GiveQuest(QuestScriptDef questDef, Slate slate, string discoveryMethod)
        {
            slate.Set("discoveryMethod", discoveryMethod);
            Quest quest = QuestUtility.GenerateQuestAndMakeAvailable(questDef, slate);
            if (!quest.hidden && questDef.sendAvailableLetter)
            {
                QuestUtility.SendLetterQuestAvailable(quest, discoveryMethod);
            }
            return quest;
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using RimWorld.QuestGen;
using UnityEngine;
using Verse;
using Verse.AI.Group;

namespace RimRadio
{
    public class BroadcastWorker_Recruitment : BroadcastWorker
    {
        public override AcceptanceReport CanHappenNow(Map map)
        {
            // Recruits arrive on foot.
            return RadioUtility.InSpace(map) ? new AcceptanceReport("RR_NoRecruitsInSpace".Translate()) : AcceptanceReport.WasAccepted;
        }

        protected override RadioLogEntry Succeed(Map map, QualityCategory quality)
        {
            Slate slate = new Slate();
            slate.Set("map", map);
            slate.Set(QuestNode_Root_RadioRecruit.QualitySlateName, (int)quality);
            if (RadioUtility.IdeologyMatters && Rand.Chance(RadioConstants.RecruitmentIdeologyMatchChance))
            {
                slate.Set(QuestNode_Root_RadioRecruit.IdeoSlateName, Faction.OfPlayer.ideos.PrimaryIdeo);
            }
            QuestUtility.GenerateQuestAndMakeAvailable(RadioDefOf.RR_RadioRecruit, slate);
            // The joiner letter is the vanilla one, so say why this person turned up.
            return SendMessage("RR_ListenerArrived".Translate(def.label), MessageTypeDefOf.PositiveEvent);
        }

        protected override RadioLogEntry Backfire(Map map, QualityCategory quality)
        {
            return OffendFriend();
        }
    }

    public class BroadcastWorker_Distress : BroadcastWorker
    {
        public override AcceptanceReport CanHappenNow(Map map)
        {
            if (!GenHostility.AnyHostileActiveThreatToPlayer(map))
            {
                return new AcceptanceReport("RR_NoHostiles".Translate());
            }
            if (!Helpers(map).Any())
            {
                return new AcceptanceReport("RR_NoHelpers".Translate(RadioConstants.DistressMinGoodwill));
            }
            return true;
        }

        private IEnumerable<Faction> Helpers(Map map)
        {
            return RadioUtility.FriendlyFactions(RadioConstants.DistressMinGoodwill).Where(f => f.def.humanlikeFaction && FighterOptions(f).Any() && CanReach(f, map));
        }

        /// <summary>Only some factions can send drop pods to orbit.</summary>
        private static bool CanReach(Faction faction, Map map)
        {
            return !RadioUtility.InSpace(map) || (faction.def.techLevel >= TechLevel.Industrial && faction.def.arrivalLayerWhitelist.Contains(map.Tile.LayerDef));
        }

        private static IEnumerable<PawnGenOption> FighterOptions(Faction faction)
        {
            if (faction.def.pawnGroupMakers == null)
            {
                return Enumerable.Empty<PawnGenOption>();
            }
            return faction.def.pawnGroupMakers.Where(m => m.kindDef == PawnGroupKindDefOf.Combat)
                .SelectMany(m => m.options)
                .Where(o => o.kind.RaceProps.Humanlike && o.kind.isFighter);
        }

        protected override RadioLogEntry Succeed(Map map, QualityCategory quality)
        {
            if (!Helpers(map).TryRandomElement(out Faction helper))
            {
                return null;
            }
            IncidentParms parms = new IncidentParms
            {
                target = map,
                faction = helper,
                raidArrivalMode = helper.def.techLevel >= TechLevel.Industrial ? PawnsArrivalModeDefOf.EdgeDrop : PawnsArrivalModeDefOf.EdgeWalkIn
            };
            if (!parms.raidArrivalMode.Worker.TryResolveRaidSpawnCenter(parms))
            {
                return null;
            }
            List<Pawn> fighters = new List<Pawn>();
            int count = Mathf.RoundToInt(RadioConstants.DistressFighters[quality]);
            for (int i = 0; i < count; i++)
            {
                PawnKindDef kind = FighterOptions(helper).RandomElementByWeight(o => o.selectionWeight).kind;
                fighters.Add(PawnGenerator.GeneratePawn(new PawnGenerationRequest(kind, helper, PawnGenerationContext.NonPlayer, map.Tile, mustBeCapableOfViolence: true)));
            }
            parms.raidArrivalMode.Worker.Arrive(fighters, parms);
            RCellFinder.TryFindRandomSpotJustOutsideColony(parms.spawnCenter, map, out IntVec3 fallback);
            LordMaker.MakeNewLord(helper, new LordJob_AssistColony(helper, fallback), map, fighters);

            string text = "RR_LetterDistressText".Translate(helper.NameColored, quality.GetLabel(), count);
            if (quality == QualityCategory.Legendary && RadioConstants.DistressLegendaryGoodwill > 0 && helper.CanChangeGoodwillFor(Faction.OfPlayer, RadioConstants.DistressLegendaryGoodwill))
            {
                int change = RadioUtility.ChangeGoodwill(helper, RadioConstants.DistressLegendaryGoodwill);
                if (change != 0)
                {
                    text += "\n\n" + "RR_LegendaryGoodwill".Translate(helper.NameColored, change.ToStringWithSign());
                }
            }
            return SendLetter("RR_LetterDistress".Translate(helper.Name), text, LetterDefOf.PositiveEvent, fighters, helper);
        }

        protected override RadioLogEntry Backfire(Map map, QualityCategory quality)
        {
            bool raid = RadioUtility.QueueRaid(map, null, RadioConstants.DistressBackfireRaidFactor);
            return SendLetter("RR_LetterBackfire".Translate(def.LabelCap), (raid ? "RR_BackfireDistressText" : "RR_BackfireNothing").Translate(def.label), LetterDefOf.NegativeEvent);
        }
    }

    /// <summary>The vanilla "wanderer joins" flow, with a pawn shaped by the quality of the broadcast.</summary>
    public class QuestNode_Root_RadioRecruit : QuestNode_Root_WandererJoin_WalkIn
    {
        public const string QualitySlateName = "rrQuality";
        public const string IdeoSlateName = "rrIdeo";

        public override Pawn GeneratePawn_NewTemp(Map map)
        {
            BroadcastDef broadcast = DefDatabase<BroadcastDef>.AllDefs.First(b => b.Worker is BroadcastWorker_Recruitment);
            QualityCategory quality = (QualityCategory)QuestGen.slate.Get(QualitySlateName, (int)QualityCategory.Normal);
            Ideo ideo = QuestGen.slate.Get<Ideo>(IdeoSlateName);
            List<TraitDef> prohibited = quality >= broadcast.goodTraitsMinQuality ? broadcast.badTraits : null;

            Pawn pawn = PawnGenerator.GeneratePawn(new PawnGenerationRequest(PawnKindDefOf.Villager, null, PawnGenerationContext.NonPlayer, map?.Tile,
                forceGenerateNewPawn: true, colonistRelationChanceFactor: RelationWithColonistWeight, allowPregnant: true,
                prohibitedTraits: prohibited, fixedIdeo: ideo, forceRecruitable: true));

            int offset = Mathf.RoundToInt(RadioConstants.RecruitmentSkillOffset[quality]);
            foreach (SkillRecord skill in pawn.skills.skills)
            {
                if (!skill.TotallyDisabled)
                {
                    skill.Level = Mathf.Clamp(skill.Level + offset, 0, 20);
                }
            }
            if (!pawn.IsWorldPawn())
            {
                Find.WorldPawns.PassToWorld(pawn);
            }
            return pawn;
        }
    }
}

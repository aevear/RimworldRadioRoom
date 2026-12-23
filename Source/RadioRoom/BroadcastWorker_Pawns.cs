using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using RimWorld.QuestGen;
using UnityEngine;
using Verse;
using Verse.AI.Group;

namespace RadioRoom
{
    public class BroadcastWorker_Recruitment : BroadcastWorker
    {
        // Rolled before the play chance, because a matching listener is more likely to answer.
        private bool listenerSharesIdeo;

        public override float BaseDailyChance => RadioConstants.RecruitmentBaseDailyChance;

        public override float DailyChanceFactor => RadioUtility.IdeologyMatters ? 1f + RadioConstants.RecruitmentIdeologyBonus : 1f;

        public override AcceptanceReport CanHappenNow(Map map, bool fromTower)
        {
            // Recruits arrive on foot.
            return RadioUtility.InSpace(map) ? new AcceptanceReport("RR_NoRecruitsInSpace".Translate()) : AcceptanceReport.WasAccepted;
        }

        protected override float PlayChance(QualityCategory quality)
        {
            float chance = RadioConstants.RecruitmentPlayedChance[quality];
            if (RadioUtility.IdeologyMatters)
            {
                listenerSharesIdeo = Rand.Chance(RadioConstants.RecruitmentIdeologyMatchChance);
                chance += RadioConstants.RecruitmentIdeologyBonus * (listenerSharesIdeo ? 2f : 1f);
            }
            return chance;
        }

        protected override void Succeed(Map map, QualityCategory quality, Faction faction, bool fromTower)
        {
            if (fromTower)
            {
                listenerSharesIdeo = RadioUtility.IdeologyMatters && Rand.Chance(RadioConstants.RecruitmentIdeologyMatchChance);
            }
            Slate slate = new Slate();
            slate.Set("map", map);
            slate.Set(QuestNode_Root_RadioRecruit.QualitySlateName, (int)quality);
            if (RadioUtility.IdeologyMatters && listenerSharesIdeo)
            {
                slate.Set(QuestNode_Root_RadioRecruit.IdeoSlateName, Faction.OfPlayer.ideos.PrimaryIdeo);
            }
            QuestUtility.GenerateQuestAndMakeAvailable(RadioDefOf.RR_RadioRecruit, slate);
            // The joiner letter is the vanilla one, so say why this person turned up.
            Messages.Message("RR_ListenerArrived".Translate(def.label), MessageTypeDefOf.PositiveEvent);
        }

        protected override void Backfire(Map map, QualityCategory quality, Faction faction, bool fromTower)
        {
            OffendFriend();
        }
    }

    public class BroadcastWorker_Distress : BroadcastWorker
    {
        public override float BaseDailyChance => RadioConstants.DistressBaseDailyChance;

        protected override float PlayChance(QualityCategory quality)
        {
            return RadioConstants.DistressPlayedChance[quality];
        }

        public override AcceptanceReport CanHappenNow(Map map, bool fromTower)
        {
            if (!GenHostility.AnyHostileActiveThreatToPlayer(map))
            {
                return new AcceptanceReport("RR_NoHostiles".Translate());
            }
            if (!Helpers(map, fromTower).Any())
            {
                return new AcceptanceReport("RR_NoHelpers".Translate(MinGoodwill(fromTower)));
            }
            return true;
        }

        private int MinGoodwill(bool fromTower)
        {
            return fromTower ? RadioConstants.DistressTowerMinGoodwill : RadioConstants.DistressPlayedMinGoodwill;
        }

        private IEnumerable<Faction> Helpers(Map map, bool fromTower)
        {
            return RadioUtility.FriendlyFactions(MinGoodwill(fromTower)).Where(f => f.def.humanlikeFaction && FighterOptions(f).Any() && CanReach(f, map));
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

        protected override void Succeed(Map map, QualityCategory quality, Faction faction, bool fromTower)
        {
            if (!Helpers(map, fromTower).TryRandomElement(out Faction helper))
            {
                return;
            }
            IncidentParms parms = new IncidentParms
            {
                target = map,
                faction = helper,
                raidArrivalMode = helper.def.techLevel >= TechLevel.Industrial ? PawnsArrivalModeDefOf.EdgeDrop : PawnsArrivalModeDefOf.EdgeWalkIn
            };
            if (!parms.raidArrivalMode.Worker.TryResolveRaidSpawnCenter(parms))
            {
                return;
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
            SendLetter("RR_LetterDistress".Translate(helper.Name), text, LetterDefOf.PositiveEvent, fighters, helper);
        }

        protected override void Backfire(Map map, QualityCategory quality, Faction faction, bool fromTower)
        {
            bool raid = RadioUtility.QueueRaid(map, null, RadioConstants.DistressBackfireRaidFactor);
            SendLetter("RR_LetterBackfire".Translate(def.LabelCap), (raid ? "RR_BackfireDistressText" : "RR_BackfireNothing").Translate(def.label), LetterDefOf.NegativeEvent);
        }
    }

    /// <summary>The vanilla "wanderer joins" flow, with a pawn shaped by the quality of the show.</summary>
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

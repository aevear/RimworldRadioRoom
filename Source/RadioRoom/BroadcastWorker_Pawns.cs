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

        public override float DailyChanceFactor => RadioUtility.IdeologyMatters ? 1f + def.ideologyBonus : 1f;

        protected override float PlayChance(QualityCategory quality)
        {
            float chance = base.PlayChance(quality);
            if (RadioUtility.IdeologyMatters)
            {
                listenerSharesIdeo = Rand.Chance(def.ideologyMatchChance);
                chance += def.ideologyBonus * (listenerSharesIdeo ? 2f : 1f);
            }
            return chance;
        }

        protected override void Succeed(Map map, QualityCategory quality, Faction faction, bool fromTower)
        {
            if (fromTower)
            {
                listenerSharesIdeo = RadioUtility.IdeologyMatters && Rand.Chance(def.ideologyMatchChance);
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
            Messages.Message("RR_ListenerArrived".Translate(def.showDef.label), MessageTypeDefOf.PositiveEvent);
        }

        protected override void Backfire(Map map, QualityCategory quality, Faction faction, bool fromTower)
        {
            OffendFriend();
        }
    }

    public class BroadcastWorker_Distress : BroadcastWorker
    {
        public override AcceptanceReport CanHappenNow(Map map, bool fromTower)
        {
            if (!GenHostility.AnyHostileActiveThreatToPlayer(map))
            {
                return new AcceptanceReport("RR_NoHostiles".Translate());
            }
            if (!Helpers(fromTower).Any())
            {
                return new AcceptanceReport("RR_NoHelpers".Translate(MinGoodwill(fromTower)));
            }
            return true;
        }

        private int MinGoodwill(bool fromTower)
        {
            return fromTower ? def.broadcastMinGoodwill : def.playMinGoodwill;
        }

        private IEnumerable<Faction> Helpers(bool fromTower)
        {
            return RadioUtility.FriendlyFactions(MinGoodwill(fromTower)).Where(f => f.def.humanlikeFaction && FighterOptions(f).Any());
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
            if (!Helpers(fromTower).TryRandomElement(out Faction helper))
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
            int count = Mathf.RoundToInt(def.fighterCount.ForQuality(quality));
            for (int i = 0; i < count; i++)
            {
                PawnKindDef kind = FighterOptions(helper).RandomElementByWeight(o => o.selectionWeight).kind;
                fighters.Add(PawnGenerator.GeneratePawn(new PawnGenerationRequest(kind, helper, PawnGenerationContext.NonPlayer, map.Tile, mustBeCapableOfViolence: true)));
            }
            parms.raidArrivalMode.Worker.Arrive(fighters, parms);
            RCellFinder.TryFindRandomSpotJustOutsideColony(parms.spawnCenter, map, out IntVec3 fallback);
            LordMaker.MakeNewLord(helper, new LordJob_AssistColony(helper, fallback), map, fighters);

            string text = "RR_LetterDistressText".Translate(helper.NameColored, quality.GetLabel(), count);
            if (quality == QualityCategory.Legendary && def.legendaryGoodwill > 0 && helper.CanChangeGoodwillFor(Faction.OfPlayer, def.legendaryGoodwill))
            {
                int change = RadioUtility.ChangeGoodwill(helper, def.legendaryGoodwill);
                if (change != 0)
                {
                    text += "\n\n" + "RR_LegendaryGoodwill".Translate(helper.NameColored, change.ToStringWithSign());
                }
            }
            SendLetter("RR_LetterDistress".Translate(helper.Name), text, LetterDefOf.PositiveEvent, fighters, helper);
        }

        protected override void Backfire(Map map, QualityCategory quality, Faction faction, bool fromTower)
        {
            bool raid = RadioUtility.QueueRaid(map, null, def.backfireRaidFactor);
            SendLetter("RR_LetterBackfire".Translate(def.showDef.LabelCap), (raid ? "RR_BackfireDistressText" : "RR_BackfireNothing").Translate(def.showDef.label), LetterDefOf.NegativeEvent);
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

            int offset = Mathf.RoundToInt(broadcast.recruitSkillOffset.ForQuality(quality));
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

using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using RimWorld.QuestGen;
using UnityEngine;
using Verse;

namespace RimRadio
{
    public class BroadcastWorker_Recruitment : BroadcastWorker
    {
        public override bool HasTarget => true;

        public override IEnumerable<Faction> TargetFactions()
        {
            return RadioUtility.VisibleFactions().Where(f => f.def.humanlikeFaction && f.def.basicMemberKind != null);
        }

        public override AcceptanceReport CanHappenNow(Map map, Faction target)
        {
            // Recruits arrive on foot.
            if (RadioUtility.InSpace(map))
            {
                return new AcceptanceReport("RR_NoRecruitsInSpace".Translate());
            }
            // Without a target, it is a wanderer who needs no faction.
            return target == null ? AcceptanceReport.WasAccepted : base.CanHappenNow(map, target);
        }

        protected override RadioLogEntry Succeed(Map map, QualityCategory quality, Faction target)
        {
            Slate slate = new Slate();
            slate.Set("map", map);
            slate.Set(QuestNode_Root_RadioRecruit.QualitySlateName, (int)quality);
            if (target != null)
            {
                slate.Set(QuestNode_Root_RadioRecruit.FactionSlateName, target);
            }
            if (RadioUtility.IdeologyMatters && Rand.Chance(RadioConstants.RecruitmentIdeologyMatchChance))
            {
                slate.Set(QuestNode_Root_RadioRecruit.IdeoSlateName, Faction.OfPlayer.ideos.PrimaryIdeo);
            }
            QuestUtility.GenerateQuestAndMakeAvailable(RadioDefOf.RR_RadioRecruit, slate);
            // The joiner letter is the vanilla one, so say why this person turned up.
            string text = target == null ? "RR_ListenerArrived".Translate(def.label) : "RR_ListenerArrivedFrom".Translate(def.label, target.NameColored);
            return SendMessage(text, MessageTypeDefOf.PositiveEvent);
        }

        protected override RadioLogEntry Backfire(Map map, QualityCategory quality, Faction target)
        {
            return Offend(target);
        }
    }

    /// <summary>Has no quality and no result. While someone is calling, allies are likelier to send help (AlliedHelp.cs), and the intercom rallies the colonists (Intercom.cs).</summary>
    public class BroadcastWorker_Distress : BroadcastWorker
    {
        public override bool Continuous => true;

        public override AcceptanceReport CanChoose(Map map)
        {
            return CanHappenNow(map, null);
        }

        public override AcceptanceReport CanHappenNow(Map map, Faction target)
        {
            return GenHostility.AnyHostileActiveThreatToPlayer(map) ? AcceptanceReport.WasAccepted : new AcceptanceReport("RR_NoHostiles".Translate());
        }
    }

    /// <summary>The vanilla "wanderer joins" flow, with a pawn shaped by the quality of the broadcast.</summary>
    public class QuestNode_Root_RadioRecruit : QuestNode_Root_WandererJoin_WalkIn
    {
        public const string QualitySlateName = "rrQuality";
        public const string IdeoSlateName = "rrIdeo";
        public const string FactionSlateName = "rrFaction";

        public override Pawn GeneratePawn_NewTemp(Map map)
        {
            BroadcastDef broadcast = DefDatabase<BroadcastDef>.AllDefs.First(b => b.Worker is BroadcastWorker_Recruitment);
            QualityCategory quality = (QualityCategory)QuestGen.slate.Get(QualitySlateName, (int)QualityCategory.Normal);
            Ideo ideo = QuestGen.slate.Get<Ideo>(IdeoSlateName);
            Faction faction = QuestGen.slate.Get<Faction>(FactionSlateName);
            List<TraitDef> prohibited = quality >= broadcast.goodTraitsMinQuality ? broadcast.badTraits : null;

            Pawn pawn = PawnGenerator.GeneratePawn(new PawnGenerationRequest(faction?.def.basicMemberKind ?? PawnKindDefOf.Villager, faction, PawnGenerationContext.NonPlayer, map?.Tile,
                forceGenerateNewPawn: true, colonistRelationChanceFactor: RelationWithColonistWeight, allowPregnant: true,
                prohibitedTraits: prohibited, fixedIdeo: ideo, forceRecruitable: true));

            if (faction != null)
            {
                // They have left it. From here on, it is the vanilla flow for a wanderer.
                pawn.SetFaction(null);
            }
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

using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace RadioRoom
{
    /// <summary>Applies the effects of one BroadcastDef, whether played at a comms console or sent by a tower.</summary>
    public abstract class BroadcastWorker
    {
        public BroadcastDef def;

        /// <summary>Whether the effect could happen right now. The rejection reason is shown to the player.</summary>
        public virtual AcceptanceReport CanHappenNow(Map map, bool fromTower)
        {
            return true;
        }

        /// <summary>Factions the player may pick when playing the show. Only used with playerPicksFaction.</summary>
        public virtual IEnumerable<Faction> TargetFactions()
        {
            return Enumerable.Empty<Faction>();
        }

        /// <summary>Where the tower's daily chance starts, before databases and stations.</summary>
        public abstract float BaseDailyChance { get; }

        /// <summary>Multiplies the tower's daily chance.</summary>
        public virtual float DailyChanceFactor => 1f;

        /// <summary>Chance that anyone answers when it is played at a comms console.</summary>
        protected virtual float PlayChance(QualityCategory quality)
        {
            return 1f;
        }

        public void Play(Map map, QualityCategory quality, Faction faction)
        {
            if (Rand.Chance(RadioConstants.BackfireChance[quality]))
            {
                Backfire(map, quality, faction, fromTower: false);
            }
            else if (Rand.Chance(PlayChance(quality)))
            {
                Succeed(map, quality, faction, fromTower: false);
            }
            else
            {
                Messages.Message("RR_NobodyAnswered".Translate(def.LabelCap), MessageTypeDefOf.NeutralEvent);
            }
        }

        /// <summary>Called once the tower's daily roll has passed.</summary>
        public void Broadcast(Map map, QualityCategory quality)
        {
            Faction faction = null;
            if (def.playerPicksFaction && !TargetFactions().TryRandomElement(out faction))
            {
                return;
            }
            if (Rand.Chance(RadioConstants.BackfireChance[quality]))
            {
                Backfire(map, quality, faction, fromTower: true);
            }
            else
            {
                Succeed(map, quality, faction, fromTower: true);
            }
        }

        protected abstract void Succeed(Map map, QualityCategory quality, Faction faction, bool fromTower);

        protected abstract void Backfire(Map map, QualityCategory quality, Faction faction, bool fromTower);

        protected void OffendFriend()
        {
            string text;
            if (RadioUtility.FriendlyFactions().Where(f => f.CanChangeGoodwillFor(Faction.OfPlayer, RadioConstants.BackfireGoodwill)).TryRandomElement(out Faction faction))
            {
                int change = RadioUtility.ChangeGoodwill(faction, RadioConstants.BackfireGoodwill);
                text = "RR_BackfireOffended".Translate(def.label, faction.NameColored, change.ToStringWithSign());
            }
            else
            {
                text = "RR_BackfireNothing".Translate(def.label);
            }
            SendLetter("RR_LetterBackfire".Translate(def.LabelCap), text, LetterDefOf.NegativeEvent, null, faction);
        }

        protected static void SendLetter(string label, string text, LetterDef letterDef, LookTargets targets = null, Faction faction = null)
        {
            Find.LetterStack.ReceiveLetter(label, text, letterDef, targets, faction);
        }
    }

    public class BroadcastWorker_Goodwill : BroadcastWorker
    {
        public override float BaseDailyChance => RadioConstants.GoodwillBaseDailyChance;

        public override float DailyChanceFactor => RadioConstants.GoodwillDailyChanceFactor;

        public override AcceptanceReport CanHappenNow(Map map, bool fromTower)
        {
            return TargetFactions().Any() ? AcceptanceReport.WasAccepted : new AcceptanceReport("RR_NoFactionInReach".Translate());
        }

        public override IEnumerable<Faction> TargetFactions()
        {
            return RadioUtility.VisibleFactions().Where(f => f.CanChangeGoodwillFor(Faction.OfPlayer, 1) && f.PlayerGoodwill < 100);
        }

        protected override void Succeed(Map map, QualityCategory quality, Faction faction, bool fromTower)
        {
            int change = RadioUtility.ChangeGoodwill(faction, Amount(quality, fromTower));
            SendLetter("RR_LetterGoodwill".Translate(faction.Name), "RR_LetterGoodwillText".Translate(faction.NameColored, quality.GetLabel(), change.ToStringWithSign()), LetterDefOf.PositiveEvent, null, faction);
        }

        protected override void Backfire(Map map, QualityCategory quality, Faction faction, bool fromTower)
        {
            int change = RadioUtility.ChangeGoodwill(faction, -Mathf.Max(1, Mathf.RoundToInt(Amount(quality, fromTower) * RadioConstants.GoodwillBackfireFactor)));
            SendLetter("RR_LetterBackfire".Translate(def.LabelCap), "RR_BackfireGoodwillText".Translate(faction.NameColored, change.ToStringWithSign()), LetterDefOf.NegativeEvent, null, faction);
        }

        private int Amount(QualityCategory quality, bool fromTower)
        {
            return Mathf.RoundToInt(fromTower
                ? RadioConstants.GoodwillTower[quality] * RadioConstants.GoodwillTowerEffectFactor
                : RadioConstants.GoodwillPlayed[quality] * RadioConstants.GoodwillPlayedEffectFactor);
        }
    }

    public class BroadcastWorker_Animosity : BroadcastWorker
    {
        public override float BaseDailyChance => RadioConstants.AnimosityBaseDailyChance;

        public override float DailyChanceFactor => RadioConstants.AnimosityDailyChanceFactor;

        public override AcceptanceReport CanHappenNow(Map map, bool fromTower)
        {
            return TargetFactions().Any() ? AcceptanceReport.WasAccepted : new AcceptanceReport("RR_NoFactionInReach".Translate());
        }

        public override IEnumerable<Faction> TargetFactions()
        {
            return RadioUtility.VisibleFactions().Where(f => f.CanChangeGoodwillFor(Faction.OfPlayer, -1));
        }

        protected override void Succeed(Map map, QualityCategory quality, Faction faction, bool fromTower)
        {
            Insult(map, quality, faction, fromTower, "RR_LetterAnimosity".Translate(faction.Name), null);
        }

        protected override void Backfire(Map map, QualityCategory quality, Faction faction, bool fromTower)
        {
            // The insult lands, but someone the colony is on good terms with takes it personally too.
            string extra = null;
            if (RadioUtility.FriendlyFactions().Where(f => f != faction && f.CanChangeGoodwillFor(Faction.OfPlayer, -1)).TryRandomElement(out Faction friend))
            {
                int change = RadioUtility.ChangeGoodwill(friend, Mathf.Min(-1, Mathf.RoundToInt(Amount(quality, fromTower) * RadioConstants.AnimosityBackfireFactor)));
                extra = "RR_BackfireAnimosityText".Translate(friend.NameColored, change.ToStringWithSign());
            }
            Insult(map, quality, faction, fromTower, "RR_LetterBackfire".Translate(def.LabelCap), extra);
        }

        private void Insult(Map map, QualityCategory quality, Faction faction, bool fromTower, string label, string extra)
        {
            int change = RadioUtility.ChangeGoodwill(faction, Amount(quality, fromTower));
            string text = "RR_LetterAnimosityText".Translate(faction.NameColored, quality.GetLabel(), change.ToStringWithSign());
            if (extra != null)
            {
                text += "\n\n" + extra;
            }
            if (Rand.Chance(RadioConstants.AnimosityRaidChance[quality] * EffectFactor(fromTower)))
            {
                // A faction that still isn't hostile won't raid, but one of the colony's enemies may have been listening.
                bool raidsItself = faction.HostileTo(Faction.OfPlayer) && faction.def.pawnGroupMakers != null
                    && faction.def.pawnGroupMakers.Any(m => m.kindDef == PawnGroupKindDefOf.Combat);
                if (RadioUtility.QueueRaid(map, raidsItself ? faction : null))
                {
                    text += "\n\n" + "RR_RaidProvoked".Translate();
                }
            }
            if (Rand.Chance(RadioConstants.AnimosityMechRaidChance[quality] * EffectFactor(fromTower)) && RadioUtility.QueueMechRaid(map))
            {
                text += "\n\n" + "RR_MechsProvoked".Translate();
            }
            SendLetter(label, text, LetterDefOf.NegativeEvent, null, faction);
        }

        private int Amount(QualityCategory quality, bool fromTower)
        {
            return Mathf.RoundToInt((fromTower ? RadioConstants.AnimosityGoodwillTower : RadioConstants.AnimosityGoodwillPlayed)[quality] * EffectFactor(fromTower));
        }

        private static float EffectFactor(bool fromTower)
        {
            return fromTower ? RadioConstants.AnimosityTowerEffectFactor : RadioConstants.AnimosityPlayedEffectFactor;
        }
    }

    public class BroadcastWorker_Charity : BroadcastWorker
    {
        private static readonly (ThingDef thingDef, float weight)[] Gifts =
        {
            (ThingDefOf.Silver, RadioConstants.CharitySilverWeight),
            (ThingDefOf.ComponentIndustrial, RadioConstants.CharityComponentWeight),
            (ThingDefOf.MedicineIndustrial, RadioConstants.CharityMedicineWeight),
            (ThingDefOf.MealSurvivalPack, RadioConstants.CharityMealWeight)
        };

        public override float BaseDailyChance => RadioConstants.CharityBaseDailyChance;

        public override AcceptanceReport CanHappenNow(Map map, bool fromTower)
        {
            return RadioUtility.FriendlyFactions().Any() ? AcceptanceReport.WasAccepted : new AcceptanceReport("RR_NoFriendlyFaction".Translate());
        }

        protected override void Succeed(Map map, QualityCategory quality, Faction faction, bool fromTower)
        {
            if (!RadioUtility.FriendlyFactions().TryRandomElement(out Faction donor) || !Gifts.TryRandomElementByWeight(g => g.weight, out var gift))
            {
                return;
            }
            float value = Rand.Range(RadioConstants.CharityValueMin[quality], RadioConstants.CharityValueMax[quality]);
            int count = Mathf.Max(1, Mathf.RoundToInt(value / gift.thingDef.BaseMarketValue));
            string giftLabel = GenLabel.ThingLabel(gift.thingDef, null, count);
            List<Thing> things = new List<Thing>();
            while (count > 0)
            {
                Thing thing = ThingMaker.MakeThing(gift.thingDef);
                thing.stackCount = Mathf.Min(count, gift.thingDef.stackLimit);
                count -= thing.stackCount;
                things.Add(thing);
            }
            IntVec3 cell = DropCellFinder.TradeDropSpot(map);
            DropPodUtility.DropThingsNear(cell, map, things, canRoofPunch: false, forbid: false);
            SendLetter("RR_LetterCharity".Translate(donor.Name), "RR_LetterCharityText".Translate(donor.NameColored, quality.GetLabel(), giftLabel), LetterDefOf.PositiveEvent, new TargetInfo(cell, map), donor);
        }

        protected override void Backfire(Map map, QualityCategory quality, Faction faction, bool fromTower)
        {
            OffendFriend();
        }
    }
}

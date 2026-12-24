using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimRadio
{
    /// <summary>Applies the effects of one BroadcastDef.</summary>
    public abstract class BroadcastWorker
    {
        public BroadcastDef def;

        /// <summary>Whether the effect could happen right now. The rejection reason is shown to the player.</summary>
        public virtual AcceptanceReport CanHappenNow(Map map)
        {
            return true;
        }

        /// <summary>Returns what goes in the tower's log, or null if nothing came of it.</summary>
        public RadioLogEntry Broadcast(Map map, QualityCategory quality)
        {
            return Rand.Chance(RadioConstants.BackfireChance[quality]) ? Backfire(map, quality) : Succeed(map, quality);
        }

        /// <summary>Applies the effect. Returns null if it came to nothing after all.</summary>
        protected abstract RadioLogEntry Succeed(Map map, QualityCategory quality);

        protected abstract RadioLogEntry Backfire(Map map, QualityCategory quality);

        protected RadioLogEntry OffendFriend()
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
            return SendLetter("RR_LetterBackfire".Translate(def.LabelCap), text, LetterDefOf.NegativeEvent, null, faction);
        }

        protected static RadioLogEntry SendLetter(string label, string text, LetterDef letterDef, LookTargets targets = null, Faction faction = null)
        {
            Find.LetterStack.ReceiveLetter(label, text, letterDef, targets, faction);
            return new RadioLogEntry(label, text);
        }

        /// <summary>For broadcasts whose letter is a vanilla one that doesn't mention the radio.</summary>
        protected static RadioLogEntry SendMessage(string text, MessageTypeDef messageType)
        {
            Messages.Message(text, messageType);
            return new RadioLogEntry(text, text);
        }
    }

    /// <summary>For broadcasts aimed at one faction, picked at random.</summary>
    public abstract class BroadcastWorker_RandomFaction : BroadcastWorker
    {
        protected abstract IEnumerable<Faction> TargetFactions();

        public override AcceptanceReport CanHappenNow(Map map)
        {
            return TargetFactions().Any() ? AcceptanceReport.WasAccepted : new AcceptanceReport("RR_NoFactionInReach".Translate());
        }

        protected override RadioLogEntry Succeed(Map map, QualityCategory quality)
        {
            return TargetFactions().TryRandomElement(out Faction faction) ? Succeed(map, quality, faction) : null;
        }

        protected override RadioLogEntry Backfire(Map map, QualityCategory quality)
        {
            return TargetFactions().TryRandomElement(out Faction faction) ? Backfire(map, quality, faction) : null;
        }

        protected abstract RadioLogEntry Succeed(Map map, QualityCategory quality, Faction faction);

        protected abstract RadioLogEntry Backfire(Map map, QualityCategory quality, Faction faction);
    }

    public class BroadcastWorker_Goodwill : BroadcastWorker_RandomFaction
    {
        protected override IEnumerable<Faction> TargetFactions()
        {
            return RadioUtility.VisibleFactions().Where(f => f.CanChangeGoodwillFor(Faction.OfPlayer, 1) && f.PlayerGoodwill < 100);
        }

        protected override RadioLogEntry Succeed(Map map, QualityCategory quality, Faction faction)
        {
            int change = RadioUtility.ChangeGoodwill(faction, Amount(quality));
            return SendLetter("RR_LetterGoodwill".Translate(faction.Name), "RR_LetterGoodwillText".Translate(faction.NameColored, quality.GetLabel(), change.ToStringWithSign()), LetterDefOf.PositiveEvent, null, faction);
        }

        protected override RadioLogEntry Backfire(Map map, QualityCategory quality, Faction faction)
        {
            int change = RadioUtility.ChangeGoodwill(faction, -Mathf.Max(1, Mathf.RoundToInt(Amount(quality) * RadioConstants.GoodwillBackfireFactor)));
            return SendLetter("RR_LetterBackfire".Translate(def.LabelCap), "RR_BackfireGoodwillText".Translate(faction.NameColored, change.ToStringWithSign()), LetterDefOf.NegativeEvent, null, faction);
        }

        private static int Amount(QualityCategory quality)
        {
            return Mathf.RoundToInt(RadioConstants.Goodwill[quality] * RadioConstants.GoodwillEffectFactor);
        }
    }

    public class BroadcastWorker_Animosity : BroadcastWorker_RandomFaction
    {
        protected override IEnumerable<Faction> TargetFactions()
        {
            return RadioUtility.VisibleFactions().Where(f => f.CanChangeGoodwillFor(Faction.OfPlayer, -1));
        }

        protected override RadioLogEntry Succeed(Map map, QualityCategory quality, Faction faction)
        {
            return Insult(map, quality, faction, "RR_LetterAnimosity".Translate(faction.Name), null);
        }

        protected override RadioLogEntry Backfire(Map map, QualityCategory quality, Faction faction)
        {
            // The insult lands, but someone the colony is on good terms with takes it personally too.
            string extra = null;
            if (RadioUtility.FriendlyFactions().Where(f => f != faction && f.CanChangeGoodwillFor(Faction.OfPlayer, -1)).TryRandomElement(out Faction friend))
            {
                int change = RadioUtility.ChangeGoodwill(friend, Mathf.Min(-1, Mathf.RoundToInt(Amount(quality) * RadioConstants.AnimosityBackfireFactor)));
                extra = "RR_BackfireAnimosityText".Translate(friend.NameColored, change.ToStringWithSign());
            }
            return Insult(map, quality, faction, "RR_LetterBackfire".Translate(def.LabelCap), extra);
        }

        private RadioLogEntry Insult(Map map, QualityCategory quality, Faction faction, string label, string extra)
        {
            int change = RadioUtility.ChangeGoodwill(faction, Amount(quality));
            string text = "RR_LetterAnimosityText".Translate(faction.NameColored, quality.GetLabel(), change.ToStringWithSign());
            if (extra != null)
            {
                text += "\n\n" + extra;
            }
            if (Rand.Chance(RadioConstants.AnimosityRaidChance[quality] * RadioConstants.AnimosityEffectFactor))
            {
                // A faction that still isn't hostile won't raid, but one of the colony's enemies may have been listening.
                bool raidsItself = faction.HostileTo(Faction.OfPlayer) && faction.def.pawnGroupMakers != null
                    && faction.def.pawnGroupMakers.Any(m => m.kindDef == PawnGroupKindDefOf.Combat);
                if (RadioUtility.QueueRaid(map, raidsItself ? faction : null))
                {
                    text += "\n\n" + "RR_RaidProvoked".Translate();
                }
            }
            if (Rand.Chance(RadioConstants.AnimosityMechRaidChance[quality] * RadioConstants.AnimosityEffectFactor) && RadioUtility.QueueMechRaid(map))
            {
                text += "\n\n" + "RR_MechsProvoked".Translate();
            }
            return SendLetter(label, text, LetterDefOf.NegativeEvent, null, faction);
        }

        private static int Amount(QualityCategory quality)
        {
            return Mathf.RoundToInt(RadioConstants.AnimosityGoodwill[quality] * RadioConstants.AnimosityEffectFactor);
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

        public override AcceptanceReport CanHappenNow(Map map)
        {
            return RadioUtility.FriendlyFactions().Any() ? AcceptanceReport.WasAccepted : new AcceptanceReport("RR_NoFriendlyFaction".Translate());
        }

        protected override RadioLogEntry Succeed(Map map, QualityCategory quality)
        {
            if (!RadioUtility.FriendlyFactions().TryRandomElement(out Faction donor) || !Gifts.TryRandomElementByWeight(g => g.weight, out var gift))
            {
                return null;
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
            return SendLetter("RR_LetterCharity".Translate(donor.Name), "RR_LetterCharityText".Translate(donor.NameColored, quality.GetLabel(), giftLabel), LetterDefOf.PositiveEvent, new TargetInfo(cell, map), donor);
        }

        protected override RadioLogEntry Backfire(Map map, QualityCategory quality)
        {
            return OffendFriend();
        }
    }
}

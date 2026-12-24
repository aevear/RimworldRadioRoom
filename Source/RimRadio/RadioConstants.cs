using RimWorld;

namespace RimRadio
{
    /// <summary>
    /// Every balance value in the mod: costs, work, power, odds and effects.
    /// Change a value here, then rebuild (see schema.mkd). DefPatches copies the building and research
    /// values onto the game's defs at startup, so they are left out of the XML on purpose.
    ///
    /// Chances and bonuses are fractions: 0.05f is 5%.
    /// Time: 60 ticks = 1 second at normal speed, 2,500 ticks = 1 in-game hour, 60,000 ticks = 1 in-game day.
    /// </summary>
    public static class RadioConstants
    {
        // =====================================================================
        //  BUILDINGS: cost and construction. The gravship variants use the same values.
        //
        //  Stations: AverageDays and GuaranteedDays are the days of work a cycle takes, on average and at
        //  most, at 100% speed. The vanilla ground-penetrating scanner has 3 and 6. Lower is faster.
        //  The intercom's are much shorter, because its buffs fade within two days.
        // =====================================================================

        public static readonly BuildingValues RadioTower = new BuildingValues
        {
            Steel = 150,
            Components = 8,
            WorkToBuild = 6000,
            ConstructionSkill = 6,
            HitPoints = 400
        };

        public static readonly StationValues RadioStation = new StationValues
        {
            Steel = 95,
            Components = 5,
            WorkToBuild = 4000,
            ConstructionSkill = 4,
            HitPoints = 200,
            AverageDays = 3.5f,
            GuaranteedDays = 7f
        };

        public static readonly StationValues ListeningStation = new StationValues
        {
            Steel = 95,
            Components = 5,
            WorkToBuild = 4000,
            ConstructionSkill = 4,
            HitPoints = 200,
            AverageDays = 3.5f,
            GuaranteedDays = 7f
        };

        public static readonly StationValues IntercomStation = new StationValues
        {
            Steel = 95,
            Components = 5,
            WorkToBuild = 4000,
            ConstructionSkill = 4,
            HitPoints = 200,
            AverageDays = 1f / 24f,
            GuaranteedDays = 2f / 24f
        };

        public static readonly BuildingValues IntercomSpeaker = new BuildingValues
        {
            Steel = 20,
            Components = 0,
            WorkToBuild = 400,
            ConstructionSkill = 0,
            HitPoints = 50
        };

        // =====================================================================
        //  BUILDINGS: power, in watts
        // =====================================================================

        public const float StationPowerInUse = 75f;
        public const float StationPowerIdle = 0f;
        public const float IntercomSpeakerPower = 10f;
        public const float TowerPowerReceiving = 50f;
        public const float TowerPowerTransmitting = 200f;

        // =====================================================================
        //  RESEARCH
        // =====================================================================

        public const float BroadcastingBasicsResearchCost = 1000f;
        public const float RadioCommunicationsResearchCost = 2000f;

        // =====================================================================
        //  STATIONS: all three
        // =====================================================================

        /// <summary>Social or Intellectual XP, before the pawn's own learning rate. The same as the vanilla scanner.</summary>
        public const float StationXpPerTick = 0.035f;

        // =====================================================================
        //  LISTENING TO THE RADIO
        // =====================================================================

        /// <summary>How often pawns pick it for recreation. Going for a walk, swimming and skygazing are each 1.</summary>
        public const float ListenToRadioWeight = 0.3f;

        // =====================================================================
        //  RAIDS PROVOKED BY AN ANIMOSITY BROADCAST
        // =====================================================================

        /// <summary>Hours between a raid being provoked and arriving.</summary>
        public const float RaidDelayHoursMin = 4f;
        public const float RaidDelayHoursMax = 16f;

        // =====================================================================
        //  BACKFIRES, for every broadcast except Distress
        // =====================================================================

        public static readonly QualityTable BackfireChance = new QualityTable(
            poor: 0.15f, normal: 0.13f, good: 0.11f, excellent: 0.09f, masterwork: 0.07f, legendary: 0.05f);

        /// <summary>Goodwill lost when a Charity or Recruitment Broadcast backfires: with the targeted faction, or else a friendly one.</summary>
        public const int BackfireGoodwill = -15;

        // =====================================================================
        //  GOODWILL BROADCAST
        // =====================================================================

        /// <summary>Share of the goodwill table below that is applied. 0.2 is the 80% reduction.</summary>
        public const float GoodwillEffectFactor = 0.2f;

        public static readonly QualityTable Goodwill = new QualityTable(
            poor: 10f, normal: 18f, good: 26f, excellent: 34f, masterwork: 42f, legendary: 50f);

        /// <summary>Share of the goodwill gain that is lost instead when it backfires.</summary>
        public const float GoodwillBackfireFactor = 0.5f;

        // =====================================================================
        //  ANIMOSITY BROADCAST
        // =====================================================================

        /// <summary>Share of the tables below that is applied, raid chances included. 0.2 is the 80% reduction.</summary>
        public const float AnimosityEffectFactor = 0.2f;

        public static readonly QualityTable AnimosityGoodwill = new QualityTable(
            poor: -25f, normal: -32f, good: -39f, excellent: -46f, masterwork: -53f, legendary: -60f);

        public static readonly QualityTable AnimosityRaidChance = new QualityTable(
            poor: 0.05f, normal: 0.12f, good: 0.19f, excellent: 0.26f, masterwork: 0.33f, legendary: 0.40f);
        public static readonly QualityTable AnimosityMechRaidChance = new QualityTable(
            poor: 0f, normal: 0f, good: 0f, excellent: 0.05f, masterwork: 0.10f, legendary: 0.15f);

        /// <summary>Share of the insult that also lands on a friendly faction when it backfires.</summary>
        public const float AnimosityBackfireFactor = 0.5f;

        // =====================================================================
        //  CHARITY BROADCAST
        // =====================================================================

        /// <summary>Share of the gift values below that is sent.</summary>
        public const float CharityEffectFactor = 0.25f;

        /// <summary>Market value of the gift in silver, before CharityEffectFactor.</summary>
        public static readonly QualityTable CharityValueMin = new QualityTable(
            poor: 100f, normal: 300f, good: 400f, excellent: 500f, masterwork: 650f, legendary: 800f);
        public static readonly QualityTable CharityValueMax = new QualityTable(
            poor: 300f, normal: 600f, good: 750f, excellent: 900f, masterwork: 1200f, legendary: 1500f);

        /// <summary>Relative odds of each kind of gift.</summary>
        public const float CharitySilverWeight = 60f;
        public const float CharityComponentWeight = 20f;
        public const float CharityMedicineWeight = 10f;
        public const float CharityMealWeight = 10f;

        // =====================================================================
        //  RECRUITMENT BROADCAST
        // =====================================================================

        /// <summary>With Ideology: chance that the recruit shares the colony's ideoligion.</summary>
        public const float RecruitmentIdeologyMatchChance = 0.5f;

        /// <summary>Levels added to each of the recruit's skills.</summary>
        public static readonly QualityTable RecruitmentSkillOffset = new QualityTable(
            poor: -3f, normal: 0f, good: 1f, excellent: 2f, masterwork: 4f, legendary: 5f);

        // =====================================================================
        //  DISTRESS BROADCAST
        // =====================================================================

        /// <summary>
        /// How much likelier allies are to send free help while someone with Social 20 is calling: 10 is ten times as likely.
        /// It rises evenly from 1 at Social 0. The game's own chance is set by the storyteller.
        /// </summary>
        public const float DistressMaxHelpFactor = 10f;

        // While someone is calling, colonists who hear it over the intercom get a small combat bonus.

        /// <summary>In the units of the Shooting and Melee skills. The Careful Shooter trait has 5.</summary>
        public const float RallyShootingAccuracy = 2f;
        public const float RallyMeleeHitChance = 2f;

        /// <summary>Share of the aiming time that is saved.</summary>
        public const float RallyAimingTime = 0.10f;

        /// <summary>Hours the bonus lasts after they last heard it.</summary>
        public const float RallyHours = 1f;

        // =====================================================================
        //  LISTENING STATION: Loose Lips
        // =====================================================================

        /// <summary>Hours a raid is held back for each warning used, so that the colony can prepare.</summary>
        public const float RaidWarningHoursMin = 8f;
        public const float RaidWarningHoursMax = 12f;

        /// <summary>Warnings the radio tower can keep. The station can't be used for Loose Lips beyond that.</summary>
        public const int MaxRaidWarnings = 2;

        // =====================================================================
        //  INTERCOM STATION: every option
        // =====================================================================

        /// <summary>Chance that a finished cycle has any effect. The quality is rolled from the speaker's Social skill.</summary>
        public static readonly QualityTable IntercomSuccessChance = new QualityTable(
            poor: 0.60f, normal: 0.70f, good: 0.80f, excellent: 0.85f, masterwork: 0.90f, legendary: 0.95f);

        /// <summary>Successes until a buff is at its maximum. Each adds one level, and the values below are per level.</summary>
        public const int IntercomMaxLevel = 5;

        /// <summary>Hours until a buff drops by one level. At the maximum, it takes five times this long to wear off.</summary>
        public const float IntercomHoursPerLevel = 8f;

        /// <summary>
        /// Colonists only go to the station by themselves while the buff is below this level. They stay until it is
        /// at its maximum. The player can still send someone at this level or above, but not at the maximum.
        /// </summary>
        public const int IntercomWorkBelowLevel = 4;

        /// <summary>How far an intercom station and each intercom speaker can be heard, in cells. Walls don't matter.</summary>
        public const float IntercomRadius = 8.9f;

        // =====================================================================
        //  INTERCOM STATION: buffs, per level
        // =====================================================================

        /// <summary>Morning Show: mood of every colonist.</summary>
        public const float MoodPerLevel = 1f;

        /// <summary>Pep Talk: global work speed.</summary>
        public const float WorkSpeedPerLevel = 0.02f;

        /// <summary>Quiet Hour: taken off the mental break threshold. The Steadfast trait takes off 0.09.</summary>
        public const float MentalBreakPerLevel = 0.02f;

        /// <summary>Shout-Outs: every colonist's opinion of every other colonist.</summary>
        public const float OpinionPerLevel = 3f;

        /// <summary>Daily Sermon: certainty gained per day, before the pawn's own factor. A content colonist gains 0.02 by themselves.</summary>
        public const float CertaintyPerDayPerLevel = 0.01f;

        /// <summary>Daily Sermon: how much less certainty is lost when someone else tries to convert them.</summary>
        public const float CertaintyLossPerLevel = 0.08f;

        /// <summary>
        /// House Rules: suppression gained per day. By itself, it falls by 0.20 a day. A skullspike in view takes 0.15 off that,
        /// a legendary terror sculpture 0.24.
        /// </summary>
        public const float SuppressionPerDayPerLevel = 0.05f;

        /// <summary>House Rules: suppression isn't raised beyond this. Above it, the gain only makes up for what is lost.</summary>
        public const float HouseRulesMaxSuppression = 0.70f;
    }
}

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
        // =====================================================================

        public static readonly BuildingValues RadioTower = new BuildingValues
        {
            Steel = 150,
            Components = 8,
            WorkToBuild = 6000,
            ConstructionSkill = 6,
            HitPoints = 400
        };

        public static readonly BuildingValues RadioStation = new BuildingValues
        {
            Steel = 95,
            Components = 5,
            WorkToBuild = 4000,
            ConstructionSkill = 4,
            HitPoints = 200
        };

        public static readonly BuildingValues ListeningStation = new BuildingValues
        {
            Steel = 95,
            Components = 5,
            WorkToBuild = 4000,
            ConstructionSkill = 4,
            HitPoints = 200
        };

        // =====================================================================
        //  BUILDINGS: power, in watts
        // =====================================================================

        public const float StationPowerInUse = 75f;
        public const float StationPowerIdle = 10f;
        public const float TowerPowerReceiving = 50f;
        public const float TowerPowerTransmitting = 200f;

        // =====================================================================
        //  RESEARCH
        // =====================================================================

        public const float BroadcastingBasicsResearchCost = 1000f;
        public const float RadioCommunicationsResearchCost = 2000f;

        // =====================================================================
        //  STATIONS: the radio station and the listening station
        // =====================================================================

        /// <summary>Days of work between finds, on average and at most, at 100% speed. The vanilla ground-penetrating scanner has the same.</summary>
        public const float StationAverageDays = 3f;
        public const float StationGuaranteedDays = 6f;
        /// <summary>Social or Intellectual XP, before the pawn's own learning rate. Also the same as the vanilla scanner.</summary>
        public const float StationXpPerTick = 0.035f;

        // =====================================================================
        //  LISTENING TO THE RADIO
        // =====================================================================

        /// <summary>How often pawns pick it for recreation. Going for a walk, swimming and skygazing are each 1.</summary>
        public const float ListenToRadioWeight = 0.3f;

        // =====================================================================
        //  TOWER: quests and mechanoids
        // =====================================================================

        /// <summary>Vanilla storytellers average about this many random quests a day. The bonuses below are shares of it.</summary>
        public const float BaselineQuestsPerDay = 0.15f;
        public const float ReceiveQuestBonus = 0.15f;
        public const float TransmitQuestBonus = 0.40f;

        /// <summary>Chance of one extra mechanoid raid for every 15 days spent transmitting.</summary>
        public const float MechRaidChancePerQuadrum = 0.08f;

        /// <summary>Hours between a raid being provoked and arriving.</summary>
        public const float RaidDelayHoursMin = 4f;
        public const float RaidDelayHoursMax = 16f;

        // =====================================================================
        //  BACKFIRES, for every broadcast
        // =====================================================================

        public static readonly QualityTable BackfireChance = new QualityTable(
            poor: 0.15f, normal: 0.13f, good: 0.11f, excellent: 0.09f, masterwork: 0.07f, legendary: 0.05f);

        /// <summary>Goodwill lost with a friendly faction when a Charity or Recruitment Broadcast backfires.</summary>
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

        /// <summary>Market value of the gift, in silver.</summary>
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

        public static readonly QualityTable DistressFighters = new QualityTable(
            poor: 3f, normal: 4f, good: 5f, excellent: 6f, masterwork: 7f, legendary: 8f);

        /// <summary>Goodwill a faction needs before it will help. 75 is allied.</summary>
        public const int DistressMinGoodwill = 75;

        /// <summary>Extra goodwill with the helpers after a legendary broadcast.</summary>
        public const int DistressLegendaryGoodwill = 10;

        /// <summary>Size of the raid a backfire draws, relative to a normal one.</summary>
        public const float DistressBackfireRaidFactor = 0.5f;
    }
}

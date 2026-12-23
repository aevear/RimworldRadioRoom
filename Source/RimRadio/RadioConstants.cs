using RimWorld;

namespace RimRadio
{
    /// <summary>
    /// Every balance value in the mod: costs, work, power, odds and effects.
    /// Change a value here, then rebuild (see schema.mkd). DefPatches copies the building, item, recipe
    /// and research values onto the game's defs at startup, so they are left out of the XML on purpose.
    ///
    /// Chances and bonuses are fractions: 0.05f is 5%.
    /// Time: 60 ticks = 1 second at normal speed, 2,500 ticks = 1 in-game hour, 60,000 ticks = 1 in-game day.
    /// </summary>
    public static class RadioConstants
    {
        // =====================================================================
        //  BUILDINGS: cost and construction. The gravship variants use the same values.
        // =====================================================================

        public static readonly BuildingValues RecordingBooth = new BuildingValues
        {
            Steel = 85,
            Components = 4,
            WorkToBuild = 3000,
            ConstructionSkill = 4,
            HitPoints = 180
        };

        public static readonly BuildingValues RadioTower = new BuildingValues
        {
            Steel = 150,
            Components = 8,
            WorkToBuild = 6000,
            ConstructionSkill = 6,
            HitPoints = 400
        };

        public static readonly BuildingValues ShowDatabase = new BuildingValues
        {
            Steel = 60,
            Components = 3,
            WorkToBuild = 3000,
            ConstructionSkill = 4,
            HitPoints = 150
        };

        public static readonly BuildingValues RadioStation = new BuildingValues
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

        public const float BoothPowerInUse = 150f;
        public const float BoothPowerIdle = 10f;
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
        //  RECORDING
        // =====================================================================

        public const int RecordingWork = 12500;
        public const int RecordingSteel = 20;
        public const int RecordingComponents = 1;
        /// <summary>Social XP for one recording at normal work speed, before the pawn's own learning rate.</summary>
        public const float RecordingXp = 50f;

        // =====================================================================
        //  BROADCAST ITEMS
        // =====================================================================

        public const int ItemStackLimit = 25;
        public const float ItemMarketValue = 80f;
        public const int ItemHitPoints = 50;

        // =====================================================================
        //  COMMS CONSOLE
        // =====================================================================

        /// <summary>Time to play one broadcast.</summary>
        public const int PlayTicks = 600;

        // =====================================================================
        //  DATABASE
        // =====================================================================

        /// <summary>Broadcasts one database holds, in any mix.</summary>
        public const int DatabaseCapacity = 200;
        /// <summary>Time to load each broadcast. 60 ticks is one second.</summary>
        public const int DatabaseLoadTicksPerItem = 60;

        // =====================================================================
        //  RADIO STATION
        // =====================================================================

        public const int StationSessionTicks = 4000;
        public const float StationSessionXp = 40f;
        /// <summary>The boost right after a session. It is added to the tower's daily chance: 0.10 turns 3% a day into 13%.</summary>
        public const float StationMaxBoost = 0.10f;
        /// <summary>Boost lost per day since the last session.</summary>
        public const float StationBoostDecayPerDay = 0.01f;
        /// <summary>Pawns only host on their own once the boost is below this.</summary>
        public const float StationHostBelow = 0.09f;
        /// <summary>Multiplies the boost outdoors, or in a room shared with beds or workbenches.</summary>
        public const float StationSharedRoomFactor = 0.5f;

        // =====================================================================
        //  TOWER: chance per day that a broadcast triggers
        //
        //  (base + databases) x (1 + stored bonus) x the broadcast's own factor + station boost
        //
        //  Three databases and a decent archive give about 3% a day. A hosted station adds up to 10% on top.
        // =====================================================================

        /// <summary>Databases and stations must be within this many cells of the tower.</summary>
        public const float LinkRadius = 20f;

        public const float GoodwillBaseDailyChance = 0.01f;
        public const float AnimosityBaseDailyChance = 0.01f;
        public const float CharityBaseDailyChance = 0.01f;
        public const float RecruitmentBaseDailyChance = 0.005f;
        public const float DistressBaseDailyChance = 0.005f;
        public const float TradeBaseDailyChance = 0.01f;

        /// <summary>Added for each linked database holding the chosen broadcast.</summary>
        public const float DatabaseDailyChance = 0.005f;
        /// <summary>Further databases still add their contents to the stored bonus.</summary>
        public const int MaxDatabasesCounted = 3;

        /// <summary>
        /// Stored bonus: each stored copy of the chosen broadcast raises the chance by this share of itself.
        /// Copies that have already been played count too.
        /// </summary>
        public static readonly QualityTable StoredBonusPerItem = new QualityTable(
            poor: 0.0001f, normal: 0.00025f, good: 0.0005f, excellent: 0.001f, masterwork: 0.002f, legendary: 0.003f);
        public const float MaxStoredBonus = 0.30f;

        /// <summary>
        /// Extra multipliers for these two alone. At 1 they are below 10% of their original rate (about 52% a day
        /// with a full setup) without a station. Lower them to make both rarer still. The station boost is added afterwards.
        /// </summary>
        public const float GoodwillDailyChanceFactor = 1f;
        public const float AnimosityDailyChanceFactor = 1f;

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

        /// <summary>Goodwill lost with a friendly faction when a Charity, Recruitment or Trade Broadcast backfires.</summary>
        public const int BackfireGoodwill = -15;

        // =====================================================================
        //  GOODWILL BROADCAST
        // =====================================================================

        /// <summary>Share of the goodwill tables below that is applied. 0.2 is the 80% reduction.</summary>
        public const float GoodwillPlayedEffectFactor = 0.2f;
        public const float GoodwillTowerEffectFactor = 0.2f;

        public static readonly QualityTable GoodwillPlayed = new QualityTable(
            poor: 15f, normal: 22f, good: 29f, excellent: 36f, masterwork: 43f, legendary: 50f);
        public static readonly QualityTable GoodwillTower = new QualityTable(
            poor: 10f, normal: 18f, good: 26f, excellent: 34f, masterwork: 42f, legendary: 50f);

        /// <summary>Share of the goodwill gain that is lost instead when it backfires.</summary>
        public const float GoodwillBackfireFactor = 0.5f;

        // =====================================================================
        //  ANIMOSITY BROADCAST
        // =====================================================================

        /// <summary>Share of the tables below that is applied, raid chances included. 0.2 is the 80% reduction.</summary>
        public const float AnimosityPlayedEffectFactor = 0.2f;
        public const float AnimosityTowerEffectFactor = 0.2f;

        public static readonly QualityTable AnimosityGoodwillPlayed = new QualityTable(
            poor: -25f, normal: -32f, good: -39f, excellent: -46f, masterwork: -53f, legendary: -60f);
        public static readonly QualityTable AnimosityGoodwillTower = new QualityTable(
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

        /// <summary>Chance that someone answers when it is played at a comms console.</summary>
        public static readonly QualityTable RecruitmentPlayedChance = new QualityTable(
            poor: 0.05f, normal: 0.14f, good: 0.23f, excellent: 0.32f, masterwork: 0.41f, legendary: 0.50f);

        /// <summary>
        /// With Ideology: added to the played chance, and again if the listener shares the colony's ideoligion.
        /// The tower's daily chance is multiplied by 1 + this value.
        /// </summary>
        public const float RecruitmentIdeologyBonus = 0.10f;
        public const float RecruitmentIdeologyMatchChance = 0.5f;

        /// <summary>Levels added to each of the recruit's skills.</summary>
        public static readonly QualityTable RecruitmentSkillOffset = new QualityTable(
            poor: -3f, normal: 0f, good: 1f, excellent: 2f, masterwork: 4f, legendary: 5f);

        // =====================================================================
        //  DISTRESS BROADCAST
        // =====================================================================

        /// <summary>Chance that a faction answers when it is played at a comms console.</summary>
        public static readonly QualityTable DistressPlayedChance = new QualityTable(
            poor: 0.15f, normal: 0.20f, good: 0.25f, excellent: 0.30f, masterwork: 0.35f, legendary: 0.40f);

        public static readonly QualityTable DistressFighters = new QualityTable(
            poor: 3f, normal: 4f, good: 5f, excellent: 6f, masterwork: 7f, legendary: 8f);

        /// <summary>Goodwill a faction needs before it will help. 75 is allied.</summary>
        public const int DistressPlayedMinGoodwill = 0;
        public const int DistressTowerMinGoodwill = 75;

        /// <summary>Extra goodwill with the helpers after a legendary broadcast.</summary>
        public const int DistressLegendaryGoodwill = 10;

        /// <summary>Size of the raid a backfire draws, relative to a normal one.</summary>
        public const float DistressBackfireRaidFactor = 0.5f;

        // =====================================================================
        //  TRADE BROADCAST
        // =====================================================================

        /// <summary>Chance that a trader answers when it is played at a comms console.</summary>
        public static readonly QualityTable TradePlayedChance = new QualityTable(
            poor: 0.10f, normal: 0.18f, good: 0.26f, excellent: 0.34f, masterwork: 0.42f, legendary: 0.50f);

        /// <summary>
        /// The traders it can call, with their relative odds and the lowest quality that can reach them.
        /// A caravan also needs a faction that sends that kind and isn't hostile. Traders from other mods can be added by def name.
        /// </summary>
        public static readonly TraderOption[] TradeTraders =
        {
            new TraderOption("Caravan_Neolithic_BulkGoods", 10f),
            new TraderOption("Caravan_Neolithic_WarMerchant", 6f),
            new TraderOption("Caravan_Neolithic_ShamanMerchant", 4f, QualityCategory.Good),
            new TraderOption("Caravan_Neolithic_Slaver", 2f, QualityCategory.Good),
            new TraderOption("Caravan_Outlander_BulkGoods", 10f),
            new TraderOption("Caravan_Outlander_CombatSupplier", 6f, QualityCategory.Normal),
            new TraderOption("Caravan_Outlander_Exotic", 4f, QualityCategory.Good),
            new TraderOption("Caravan_Outlander_PirateMerchant", 2f, QualityCategory.Good),
            new TraderOption("Orbital_BulkGoods", 10f),
            new TraderOption("Orbital_CombatSupplier", 6f, QualityCategory.Normal),
            new TraderOption("Orbital_Exotic", 4f, QualityCategory.Good),
            new TraderOption("Orbital_PirateMerchant", 2f, QualityCategory.Good)
        };
    }
}

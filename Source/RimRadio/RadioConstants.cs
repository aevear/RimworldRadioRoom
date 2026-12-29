namespace RimRadio
{
    /// <summary>
    /// Every balance value in the mod: costs, work, power, odds and effects. Players can change them all in the mod settings
    /// (RadioSettings.cs), so nothing may keep a copy from startup, except for what is on the Buildings page.
    /// The values here are the defaults. DefPatches copies those that belong on the game's defs, so they are left out of the XML on purpose.
    ///
    /// The [Setting] says on which page it is, its lowest and highest value, and the step and unit of its slider.
    /// Its label is the text RR_Set_(field name). The field names are part of the settings file: renaming one resets it for players.
    ///
    /// Chances and bonuses are fractions: 0.05f is 5%.
    /// Time: 60 ticks = 1 second at normal speed, 2,500 ticks = 1 in-game hour, 60,000 ticks = 1 in-game day.
    /// </summary>
    public static class RadioConstants
    {
        // =====================================================================
        //  BUILDINGS: cost and construction. The gravship tower uses the same values as the normal one.
        //
        //  Stations: AverageHours and GuaranteedHours are the hours of work a cycle takes, on average and at
        //  most, at 100% speed. The vanilla ground-penetrating scanner has 72 and 144. Lower is faster.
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
            Steel = 100,
            Components = 3,
            PowerInUse = 100f,
            WorkToBuild = 4000,
            ConstructionSkill = 4,
            HitPoints = 200,
            AverageHours = 84f,
            GuaranteedHours = 168f
        };

        public static readonly StationValues ListeningStation = new StationValues
        {
            Steel = 75,
            Components = 3,
            PowerInUse = 50f,
            WorkToBuild = 4000,
            ConstructionSkill = 4,
            HitPoints = 200,
            AverageHours = 84f,
            GuaranteedHours = 168f
        };

        public static readonly StationValues IntercomStation = new StationValues
        {
            Steel = 75,
            Components = 1,
            PowerInUse = 50f,
            WorkToBuild = 4000,
            ConstructionSkill = 4,
            HitPoints = 200,
            AverageHours = 1f,
            GuaranteedHours = 2f
        };

        // Odyssey only. Pace and power are those of the normal stations.

        public static readonly AdvancedValues GravRadioStation = new AdvancedValues
        {
            Steel = 150,
            Components = 3,
            AdvancedComponents = 1,
            WorkToBuild = 4000,
            ConstructionSkill = 4,
            HitPoints = 200
        };

        public static readonly AdvancedValues GravListeningStation = new AdvancedValues
        {
            Steel = 150,
            Components = 3,
            AdvancedComponents = 1,
            WorkToBuild = 4000,
            ConstructionSkill = 4,
            HitPoints = 200
        };

        public static readonly AdvancedValues GravIntercomStation = new AdvancedValues
        {
            Steel = 100,
            Components = 3,
            AdvancedComponents = 0,
            WorkToBuild = 4000,
            ConstructionSkill = 4,
            HitPoints = 200
        };

        public static readonly BuildingValues IntercomSpeaker = new BuildingValues
        {
            Steel = 20,
            Components = 0,
            WorkToBuild = 400,
            ConstructionSkill = 0,
            HitPoints = 50
        };

        /// <summary>Biotech only. Its pace is the listening station's, times AutomatedListeningFactor.</summary>
        public static readonly AutomatedValues AutomatedListeningPost = new AutomatedValues
        {
            Steel = 200,
            Components = 1,
            AdvancedComponents = 1,
            HighSubcores = 1,
            WorkToBuild = 5000,
            ConstructionSkill = 6,
            HitPoints = 200
        };

        // =====================================================================
        //  BUILDINGS: power, in watts. What a station draws in use is above.
        // =====================================================================

        [Setting(SettingsPage.Buildings, 0, 1000, 5, Unit.Watts)] public static float StationPowerIdle = 0f;
        /// <summary>Only while someone uses an intercom station on the map. Otherwise nothing.</summary>
        [Setting(SettingsPage.Buildings, 0, 1000, 5, Unit.Watts)] public static float IntercomSpeakerPower = 10f;
        [Setting(SettingsPage.Buildings, 0, 1000, 5, Unit.Watts)] public static float AutomatedListeningPostPower = 300f;
        [Setting(SettingsPage.Buildings, 0, 1000, 5, Unit.Watts)] public static float TowerPowerReceiving = 50f;
        [Setting(SettingsPage.Buildings, 0, 1000, 5, Unit.Watts)] public static float TowerPowerTransmitting = 200f;

        // =====================================================================
        //  RESEARCH
        // =====================================================================

        [Setting(SettingsPage.Buildings, 100, 10000, 100)] public static float BroadcastingBasicsResearchCost = 1000f;
        [Setting(SettingsPage.Buildings, 100, 10000, 100)] public static float RadioCommunicationsResearchCost = 2000f;

        // =====================================================================
        //  STATIONS: all three
        // =====================================================================

        /// <summary>Social or Intellectual XP, before the pawn's own learning rate. The same as the vanilla scanner.</summary>
        [Setting(SettingsPage.Stations, 0, 0.5f, 0.005f)] public static float StationXpPerTick = 0.035f;

        /// <summary>How often pawns pick it for recreation. Going for a walk, swimming and skygazing are each 1.</summary>
        [Setting(SettingsPage.Stations, 0, 5, 0.1f)] public static float ListenToRadioWeight = 0.3f;

        // =====================================================================
        //  RADIO STATION: better reception
        // =====================================================================

        /// <summary>Chance that a random quest from the storyteller brings another one along, while the colony has a radio station that works.</summary>
        [Setting(SettingsPage.Broadcasts, 0, 1, 0.01f, Unit.Percent)] public static float RadioStationQuestBonus = 0.10f;

        // =====================================================================
        //  BACKFIRES, for every broadcast except Distress
        // =====================================================================

        [Setting(SettingsPage.Broadcasts, 0, 1, 0.01f, Unit.Percent)]
        public static readonly QualityTable BackfireChance = new QualityTable(
            poor: 0.15f, normal: 0.13f, good: 0.11f, excellent: 0.09f, masterwork: 0.07f, legendary: 0.05f);

        /// <summary>Goodwill lost when any of them except Goodwill backfires: with the targeted faction, or else a friendly one.</summary>
        [Setting(SettingsPage.Broadcasts, 0, 100, 1)] public static int BackfireGoodwillLoss = 15;

        // =====================================================================
        //  GOODWILL BROADCAST
        // =====================================================================

        [Setting(SettingsPage.Broadcasts, 1, 100, 1)]
        public static readonly QualityTable Goodwill = new QualityTable(
            poor: 2f, normal: 4f, good: 5f, excellent: 7f, masterwork: 8f, legendary: 10f);

        /// <summary>Share of the goodwill gain that is lost instead when it backfires.</summary>
        [Setting(SettingsPage.Broadcasts, 0, 3, 0.05f, Unit.Percent)] public static float GoodwillBackfireFactor = 0.5f;

        // =====================================================================
        //  CALL-IN BROADCAST
        // =====================================================================

        /// <summary>Chance that a second listener calls in, with another quest.</summary>
        [Setting(SettingsPage.Broadcasts, 0, 1, 0.01f, Unit.Percent)]
        public static readonly QualityTable CallInSecondQuestChance = new QualityTable(
            poor: 0f, normal: 0.10f, good: 0.20f, excellent: 0.30f, masterwork: 0.40f, legendary: 0.50f);

        // =====================================================================
        //  CHARITY BROADCAST
        // =====================================================================

        /// <summary>Market value of the gift, in silver.</summary>
        [Setting(SettingsPage.Broadcasts, 0, 5000, 5)]
        public static readonly QualityTable CharityValueMin = new QualityTable(
            poor: 12.5f, normal: 37.5f, good: 50f, excellent: 62.5f, masterwork: 81.25f, legendary: 100f);
        [Setting(SettingsPage.Broadcasts, 0, 5000, 5)]
        public static readonly QualityTable CharityValueMax = new QualityTable(
            poor: 37.5f, normal: 75f, good: 93.75f, excellent: 112.5f, masterwork: 150f, legendary: 187.5f);

        /// <summary>Relative odds of each kind of gift.</summary>
        [Setting(SettingsPage.Broadcasts, 0, 100, 1)] public static float CharitySilverWeight = 60f;
        [Setting(SettingsPage.Broadcasts, 0, 100, 1)] public static float CharityComponentWeight = 20f;
        [Setting(SettingsPage.Broadcasts, 0, 100, 1)] public static float CharityMedicineWeight = 10f;
        [Setting(SettingsPage.Broadcasts, 0, 100, 1)] public static float CharityMealWeight = 10f;

        // =====================================================================
        //  RECRUITMENT BROADCAST
        // =====================================================================

        /// <summary>With Ideology: chance that the recruit shares the colony's ideoligion.</summary>
        [Setting(SettingsPage.Broadcasts, 0, 1, 0.05f, Unit.Percent, NeedsIdeology = true)] public static float RecruitmentIdeologyMatchChance = 0.5f;

        /// <summary>Levels added to each of the recruit's skills.</summary>
        [Setting(SettingsPage.Broadcasts, -20, 20, 1)]
        public static readonly QualityTable RecruitmentSkillOffset = new QualityTable(
            poor: -3f, normal: 0f, good: 1f, excellent: 2f, masterwork: 4f, legendary: 5f);

        // =====================================================================
        //  DISTRESS BROADCAST
        // =====================================================================

        /// <summary>How much likelier allies are to send free help while someone is calling. The game's own chance is set by the storyteller.</summary>
        [Setting(SettingsPage.Broadcasts, 1, 20, 0.5f, Unit.Factor)] public static float DistressHelpFactor = 3f;

        // While someone is calling, colonists who hear it over the intercom get a small combat bonus.

        /// <summary>In the units of the Shooting and Melee skills. The Careful Shooter trait has 5.</summary>
        [Setting(SettingsPage.Broadcasts, 0, 20, 0.5f)] public static float RallyShootingAccuracy = 2f;
        [Setting(SettingsPage.Broadcasts, 0, 20, 0.5f)] public static float RallyMeleeHitChance = 2f;

        /// <summary>Share of the aiming time that is saved.</summary>
        [Setting(SettingsPage.Broadcasts, 0, 0.9f, 0.01f, Unit.Percent)] public static float RallyAimingTime = 0.10f;

        /// <summary>Hours the bonus lasts after they last heard it.</summary>
        [Setting(SettingsPage.Broadcasts, 0.5f, 24, 0.5f, Unit.Hours)] public static float RallyHours = 1f;

        // =====================================================================
        //  LISTENING
        // =====================================================================

        /// <summary>How well a slave listens, compared to a colonist. On top of the game's own slave penalty on work speed.</summary>
        [Setting(SettingsPage.Listening, 0.05f, 1, 0.05f, Unit.Percent, NeedsIdeology = true)] public static float SlaveListeningFactor = 0.7f;

        /// <summary>How well the automated listening post does, compared to a colonist who works at 100% speed.</summary>
        [Setting(SettingsPage.Listening, 0.01f, 2, 0.01f, Unit.Percent)] public static float AutomatedListeningFactor = 0.5f;

        /// <summary>Hostile Comms: chance that a raid is noticed while a colonist is listening. The two factors above lower it.</summary>
        [Setting(SettingsPage.Listening, 0, 1, 0.01f, Unit.Percent)] public static float HostileCommsChance = 0.9f;

        /// <summary>Hostile Comms: hours a noticed raid is held back, so that the colony can prepare.</summary>
        [Setting(SettingsPage.Listening, 0.5f, 72, 0.5f, Unit.Hours)] public static float RaidDelayHoursMin = 6f;
        [Setting(SettingsPage.Listening, 0.5f, 72, 0.5f, Unit.Hours)] public static float RaidDelayHoursMax = 12f;

        // =====================================================================
        //  INTERCOM STATION: every option
        // =====================================================================

        /// <summary>Chance that a finished cycle has any effect. The quality is rolled from the speaker's Social skill.</summary>
        [Setting(SettingsPage.Intercom, 0, 1, 0.01f, Unit.Percent)]
        public static readonly QualityTable IntercomSuccessChance = new QualityTable(
            poor: 0.60f, normal: 0.70f, good: 0.80f, excellent: 0.85f, masterwork: 0.90f, legendary: 0.95f);

        /// <summary>Successes until a buff is at its maximum. Each adds one level, and the values below are per level.</summary>
        [Setting(SettingsPage.Intercom, 1, 10, 1)] public static int IntercomMaxLevel = 5;

        /// <summary>Hours until a buff drops by one level. At the maximum, it takes this long times the number of levels to wear off.</summary>
        [Setting(SettingsPage.Intercom, 1, 72, 1, Unit.Hours)] public static float IntercomHoursPerLevel = 8f;

        /// <summary>
        /// Colonists only go to the station by themselves while the buff is below this level. They stay until it is
        /// at its maximum. The player can still send someone at this level or above, but not at the maximum.
        /// </summary>
        [Setting(SettingsPage.Intercom, 1, 10, 1)] public static int IntercomWorkBelowLevel = 4;

        /// <summary>How far an intercom station and each intercom speaker can be heard, in cells. Walls don't matter.</summary>
        [Setting(SettingsPage.Intercom, 1.9f, 49.9f, 1)] public static float IntercomRadius = 8.9f;

        // =====================================================================
        //  INTERCOM STATION: buffs, per level
        // =====================================================================

        /// <summary>Morning Show: mood of every colonist.</summary>
        [Setting(SettingsPage.Intercom, 0, 10, 0.5f)] public static float MoodPerLevel = 1f;

        /// <summary>Motivational Speech: global work speed.</summary>
        [Setting(SettingsPage.Intercom, 0, 0.5f, 0.01f, Unit.Percent)] public static float WorkSpeedPerLevel = 0.02f;

        /// <summary>Soothing Sounds: taken off the mental break threshold. The Steadfast trait takes off 0.09.</summary>
        [Setting(SettingsPage.Intercom, 0, 0.1f, 0.005f, Unit.Percent)] public static float MentalBreakPerLevel = 0.02f;

        /// <summary>Daily Sermon: certainty gained per day, before the pawn's own factor. A content colonist gains 0.02 by themselves.</summary>
        [Setting(SettingsPage.Intercom, 0, 0.2f, 0.005f, Unit.Percent, NeedsIdeology = true)] public static float CertaintyPerDayPerLevel = 0.01f;

        /// <summary>Daily Sermon: how much less certainty is lost when someone else tries to convert them.</summary>
        [Setting(SettingsPage.Intercom, 0, 0.2f, 0.01f, Unit.Percent, NeedsIdeology = true)] public static float CertaintyLossPerLevel = 0.08f;

        /// <summary>
        /// Suppress Slaves: suppression gained per day. By itself, it falls by 0.20 a day. A skullspike in view takes 0.15 off that,
        /// a legendary terror sculpture 0.24.
        /// </summary>
        [Setting(SettingsPage.Intercom, 0, 0.5f, 0.01f, Unit.Percent, NeedsIdeology = true)] public static float SuppressionPerDayPerLevel = 0.05f;

        /// <summary>Suppress Slaves: suppression isn't raised beyond this. Above it, the gain only makes up for what is lost.</summary>
        [Setting(SettingsPage.Intercom, 0, 1, 0.05f, Unit.Percent, NeedsIdeology = true)] public static float SuppressSlavesMaxSuppression = 0.70f;
    }
}

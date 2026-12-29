using System;
using RimWorld;

namespace RimRadio
{
    /// <summary>One value per quality level. Awful counts as poor.</summary>
    public class QualityTable
    {
        // From poor to legendary.
        public readonly float[] Values;

        public QualityTable(float poor, float normal, float good, float excellent, float masterwork, float legendary)
        {
            Values = new[] { poor, normal, good, excellent, masterwork, legendary };
        }

        public float this[QualityCategory quality] => Values[Math.Max(0, (int)quality - (int)QualityCategory.Poor)];
    }

    public class BuildingValues
    {
        [Setting(SettingsPage.Buildings, 0, 1000, 5)] public int Steel;
        [Setting(SettingsPage.Buildings, 0, 50, 1)] public int Components;
        [Setting(SettingsPage.Buildings, 100, 30000, 100)] public int WorkToBuild;
        [Setting(SettingsPage.Buildings, 0, 20, 1)] public int ConstructionSkill;
        [Setting(SettingsPage.Buildings, 10, 2000, 10)] public int HitPoints;
    }

    public class StationValues : BuildingValues
    {
        [Setting(SettingsPage.Buildings, 0, 1000, 5, Unit.Watts)] public float PowerInUse;
        [Setting(SettingsPage.Stations, 0.25f, 480, 0.25f, Unit.Hours)] public float AverageHours;
        [Setting(SettingsPage.Stations, 0.25f, 960, 0.25f, Unit.Hours)] public float GuaranteedHours;
    }

    public class AdvancedValues : BuildingValues
    {
        [Setting(SettingsPage.Buildings, 0, 20, 1)] public int AdvancedComponents;
    }

    public class AutomatedValues : AdvancedValues
    {
        [Setting(SettingsPage.Buildings, 0, 5, 1)] public int HighSubcores;
    }
}

using RimWorld;

namespace RadioRoom
{
    /// <summary>One value per quality level. Awful counts as poor.</summary>
    public class QualityTable
    {
        private readonly float[] values;

        public QualityTable(float poor, float normal, float good, float excellent, float masterwork, float legendary)
        {
            values = new[] { poor, poor, normal, good, excellent, masterwork, legendary };
        }

        public float this[QualityCategory quality] => values[(int)quality];
    }

    /// <summary>A trader that the Trade Broadcast can call. TraderKind is a TraderKindDef name.</summary>
    public class TraderOption
    {
        public readonly string TraderKind;
        public readonly float Weight;
        public readonly QualityCategory MinQuality;

        public TraderOption(string traderKind, float weight, QualityCategory minQuality = QualityCategory.Poor)
        {
            TraderKind = traderKind;
            Weight = weight;
            MinQuality = minQuality;
        }
    }

    public class BuildingValues
    {
        public int Steel;
        public int Components;
        public int WorkToBuild;
        public int ConstructionSkill;
        public int HitPoints;
    }
}

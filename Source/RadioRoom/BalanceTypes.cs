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

    public class BuildingValues
    {
        public int Steel;
        public int Components;
        public int WorkToBuild;
        public int ConstructionSkill;
        public int HitPoints;
    }
}

using Unity.Mathematics;

namespace GimmeDOTSGeometry
{
    /*! \addtogroup GeometryStructures Geometry Structures
     * @{
     */

    /// <summary>
    /// A generic interface that structures should implement for use in Ball* Trees etc.
    /// </summary>
    public interface IBoundingCircle : IBoundingArea

    {
        public float RadiusSq { get; set; }
        public float2 Center { get; set; }
    }

    /*! @} */
}

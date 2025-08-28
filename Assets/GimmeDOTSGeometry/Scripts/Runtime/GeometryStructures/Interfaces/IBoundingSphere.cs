using Unity.Mathematics;

namespace GimmeDOTSGeometry
{
    /*! \addtogroup GeometryStructures Geometry Structures
     * @{
     */

    /// <summary>
    /// A generic interface that structures should implement for use in Ball* Trees etc.
    /// </summary>
    public interface IBoundingSphere : IBoundingVolume

    {
        public float RadiusSq { get; set; }
        public float3 Center { get; set; }
    }


    /*! @} */
}

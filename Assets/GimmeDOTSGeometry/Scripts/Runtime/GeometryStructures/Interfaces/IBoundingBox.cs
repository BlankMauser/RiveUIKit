using UnityEngine;

namespace GimmeDOTSGeometry
{
    /*! \addtogroup GeometryStructures Geometry Structures
     * @{
     */

    /// <summary>
    /// A generic interface that structures should implement for use in R* Trees etc.
    /// </summary>
    public interface IBoundingBox : IBoundingVolume
    {
        public Bounds Bounds { get; set; }
    }

    /*! @} */
}

using UnityEngine;

namespace GimmeDOTSGeometry
{
    /*! \addtogroup GeometryStructures Geometry Structures
     * @{
     */

    /// <summary>
    /// A generic interface that structures should implement for use in R* Trees etc.
    /// </summary>
    public interface IBoundingRect : IBoundingArea
    {

        public Rect Bounds { get; set; }

    }

    /*! @} */
}

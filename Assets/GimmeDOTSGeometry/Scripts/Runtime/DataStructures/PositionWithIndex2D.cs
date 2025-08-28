using System;
using Unity.Mathematics;

namespace GimmeDOTSGeometry
{

    /*! \addtogroup DataStructures Data Structures
     * @{
     */

    /// <summary>
    /// A 2D Point with index information that can be used within generic spatial data structures like KD-Trees etc.
    /// </summary>
    public struct PositionWithIndex2D : IPosition2D, IIdentifiable, IEquatable<PositionWithIndex2D>
    {
        public float2 Position { get; set; }

        public int ID { get; set; }

        public PositionWithIndex2D(float2 position, int id)
        {
            this.Position = position;
            this.ID = id;
        }

        public bool Equals(PositionWithIndex2D other)
        {
            return this.ID == other.ID;
        }

        public override int GetHashCode()
        {
            return this.ID;
        }
    }

    /*! @} */
}

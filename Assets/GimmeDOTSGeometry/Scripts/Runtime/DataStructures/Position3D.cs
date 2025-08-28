using System;
using Unity.Mathematics;

namespace GimmeDOTSGeometry
{
    /*! \addtogroup DataStructures Data Structures
     * @{
     */

    /// <summary>
    /// A 3D Point that can be used within generic spatial data structures like KD-Trees etc.
    /// </summary>
    public struct Position3D : IPosition3D, IEquatable<Position3D>
    {
        public float3 Position { get; set; }

        public Position3D(float3 position)
        {
            this.Position = position;
        }

        public bool Equals(Position3D other)
        {
            return math.all(this.Position == other.Position);
        }

        public override int GetHashCode()
        {
            return this.Position.GetHashCode();
        }
    }

    /*! @} */
}

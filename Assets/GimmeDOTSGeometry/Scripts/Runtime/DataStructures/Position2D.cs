using System;
using Unity.Mathematics;

namespace GimmeDOTSGeometry
{

    /*! \addtogroup DataStructures Data Structures
     * @{
     */

    /// <summary>
    /// A 2D Point that can be used within generic spatial data structures like KD-Trees etc.
    /// </summary>
    public struct Position2D : IPosition2D, IEquatable<Position2D>
    {
        public float2 Position { get; set; }

        public Position2D(float2 position)
        {
            this.Position = position;
        }

        public Position2D(float x, float y)
        {
            this.Position = new float2(x, y);
        }

        public bool Equals(Position2D other)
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

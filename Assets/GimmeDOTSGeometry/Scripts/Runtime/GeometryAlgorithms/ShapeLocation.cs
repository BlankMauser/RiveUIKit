using Unity.Mathematics;

namespace GimmeDOTSGeometry
{
    /*! \addtogroup Shapes
     * @{
     */

    public static class ShapeLocation 
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="center"></param>
        /// <param name="radiusSq"></param>
        /// <param name="point"></param>
        /// <returns>True if the point is inside the circle, and false otherwise</returns>
        public static bool IsInsideCircle(float2 center, float radiusSq, float2 point)
        {
            float2 dir = point - center;
            return math.dot(dir, dir) < radiusSq;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="center"></param>
        /// <param name="radiusSq"></param>
        /// <param name="point"></param>
        /// <returns>True if the point is inside the sphere, and false otherwise</returns>
        public static bool IsInsideSphere(float3 center, float radiusSq, float3 point)
        {
            float3 dir = point - center;
            return math.dot(dir, dir) < radiusSq;
        }

    }

    /*! @} */
}

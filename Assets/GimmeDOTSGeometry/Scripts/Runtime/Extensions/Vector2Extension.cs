using Unity.Mathematics;
using UnityEngine;

namespace GimmeDOTSGeometry
{


    /*! \addtogroup Extensions
     * @{
     */

    public static class Vector2Extension
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="vec"></param>
        /// <param name="other"></param>
        /// <param name="epsilon"></param>
        /// <returns>True if the values of the coordinates are all withihn epsilon or less from each other</returns>
        public static bool ApproximatelyEquals(this Vector2 vec, Vector2 other, float epsilon = 10e-5f)
        {
            return math.abs(math.distancesq(vec, other)) < epsilon;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="vec"></param>
        /// <param name="cardinalPlane"></param>
        /// <returns>Creates a Vector3 from a Vector2 with the free axis set to 0</returns>
        public static Vector3 AsVector3(this Vector2 vec, CardinalPlane cardinalPlane)
        {
            var indices = cardinalPlane.GetAxisIndices();
            var newVec = new Vector3();
            newVec[indices.x] = vec.x;
            newVec[indices.y] = vec.y;

            return newVec;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="vec"></param>
        /// <returns>True, if the vector contains NaNs</returns>
        public static bool ContaintsNaNs(this Vector2 vec)
        {
            return float.IsNaN(vec.x) || float.IsNaN(vec.y);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="vec"></param>
        /// <returns>True, if the vector contains infinities</returns>
        public static bool ContainsInfinities(this Vector2 vec)
        {
            return float.IsInfinity(vec.x) || float.IsInfinity(vec.y);
        }
    }


    /*! @} */
}

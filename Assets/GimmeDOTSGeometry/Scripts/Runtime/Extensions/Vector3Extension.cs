using Unity.Mathematics;
using UnityEngine;

namespace GimmeDOTSGeometry
{
    /*! \addtogroup Extensions
     * @{
     */

    public static class Vector3Extension
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="vec"></param>
        /// <param name="other"></param>
        /// <param name="epsilon"></param>
        /// <returns>True if hte values of the coordinates are all within epsilon or less from each other</returns>
        public static bool ApproximatelyEquals(this Vector3 vec, Vector3 other, float epsilon = 10e-5f)
        {
            return math.abs(math.distancesq(vec, other)) < epsilon;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="vec"></param>
        /// <returns>True, if the vector contains NaNs</returns>
        public static bool ContaintsNaNs(this Vector3 vec)
        {
            return float.IsNaN(vec.x) || float.IsNaN(vec.y) || float.IsNaN(vec.z);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="vec"></param>
        /// <returns>True if the vector contains Infinities</returns>
        public static bool ContainsInfinities(this Vector3 vec)
        {
            return float.IsInfinity(vec.x) || float.IsInfinity(vec.y) || float.IsInfinity(vec.z);
        }
    }

    /*! @} */
}

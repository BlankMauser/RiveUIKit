using Unity.Mathematics;

namespace GimmeDOTSGeometry
{

    /*! \addtogroup Extensions
     * @{
     */

    public static class Float3Extension
    {

        public static readonly float3 Left = new float3(-1.0f, 0.0f, 0.0f);
        public static readonly float3 Right = new float3(1.0f, 0.0f, 0.0f);
        public static readonly float3 Up = new float3(0.0f, 1.0f, 0.0f);
        public static readonly float3 Down = new float3(0.0f, -1.0f, 0.0f);
        public static readonly float3 Back = new float3(0.0f, 0.0f, -1.0f);
        public static readonly float3 Forward = new float3(0.0f, 0.0f, 1.0f);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="vec"></param>
        /// <param name="other"></param>
        /// <param name="epsilon"></param>
        /// <returns>True if the values of the coordinates are all within epsilon or less from each other</returns>
        public static bool ApproximatelyEquals(this float3 vec, float3 other, float epsilon = 10e-5f)
        {
            return math.all(math.abs(vec - other) < epsilon);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="vec"></param>
        /// <param name="component"></param>
        /// <returns>Returns the n-th coordinate of the vector, where n = component</returns>
        public static float SelectComponent(this float3 vec, int component)
        {
            return vec[component];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="vec"></param>
        /// <param name="component0"></param>
        /// <param name="component1"></param>
        /// <returns>Returns the two coordinates from the vector, selected by the two parameters</returns>
        public static float2 SelectComponents(this float3 vec, int component0, int component1)
        {
            return new float2(vec[component0], vec[component1]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="vec"></param>
        /// <returns>True if the vector contains NaNs</returns>
        public static bool ContaintsNaNs(this float3 vec)
        {
            return float.IsNaN(vec.x) || float.IsNaN(vec.y) || float.IsNaN(vec.z);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="vec"></param>
        /// <returns>True if the vector contains Infinities</returns>
        public static bool ContainsInfinities(this float3 vec)
        {
            return float.IsInfinity(vec.x) || float.IsInfinity(vec.y) || float.IsInfinity(vec.z);
        }
    }


    /*! @} */
}

using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace GimmeDOTSGeometry
{

    /*! \addtogroup Extensions
     * @{
     */

    public static class NativeArrayExtensions 
    {
        /// <summary>
        /// Swaps two elements within the Native Array
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="arr"></param>
        /// <param name="a"></param>
        /// <param name="b"></param>
        public static void Swap<T>(this NativeArray<T> arr, int a, int b) where T : unmanaged
        {
            var elemA = arr[a];
            var elemB = arr[b];
            AlgoUtil.Swap(ref elemA, ref elemB);
            arr[a] = elemA;
            arr[b] = elemB;
        }

        public static void DisposeIfCreated<T>(this NativeArray<T> arr) where T : unmanaged
        {
            if (arr.IsCreated) arr.Dispose();
        }

        //=============================================================================
        //These extensions are supposed to help people not so versed in Jobs converting
        //between the data types with ease
        //
        //Can be safely removed, if you do not like them
        //=============================================================================

        /// <summary>
        /// Reinterprets the Vector3-Array as a float3-Array
        /// </summary>
        /// <param name="arr"></param>
        /// <returns></returns>
        public static NativeArray<float3> ToFloatArray(this NativeArray<Vector3> arr)
        {
            return arr.Reinterpret<float3>();
        }

        /// <summary>
        /// Reinterprets the Vector2-Array as a float2-Array
        /// </summary>
        /// <param name="arr"></param>
        /// <returns></returns>
        public static NativeArray<float2> ToFloatArray(this NativeArray<Vector2> arr)
        {
            return arr.Reinterpret<float2>();
        }

        /// <summary>
        /// Reinterprets the float2-Array as a Vector2-Array
        /// </summary>
        /// <param name="arr"></param>
        /// <returns></returns>
        public static NativeArray<Vector3> ToVectorArray(this NativeArray<float3> arr)
        {
            return arr.Reinterpret<Vector3>();
        }

        /// <summary>
        /// Reinterprets the float3-Array as a Vector3-Array
        /// </summary>
        /// <param name="arr"></param>
        /// <returns></returns>
        public static NativeArray<Vector2> ToVectorArray(this NativeArray<float2> arr)
        {
            return arr.Reinterpret<Vector2>();
        }
    }

    /*! @} */
}

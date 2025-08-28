using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace GimmeDOTSGeometry
{

    /*! \addtogroup Extensions
     * @{
     */

    public static class GradientExtension
    {
        /// <summary>
        /// Allocates a graphics buffer with the given length and initializes it with the gradient values for use with compute shaders
        /// </summary>
        /// <param name="gradient"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public unsafe static GraphicsBuffer ToGraphicsBuffer(this Gradient gradient, int length)
        {
            var graphicsBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, length, sizeof(float4));

            var arr = new Color[length];
            for (int i = 0; i < length; i++)
            {
                arr[i] = gradient.Evaluate(i / (float)length);
            }
            graphicsBuffer.SetData(arr);
            return graphicsBuffer;
        }

        /// <summary>
        /// Allocates a native array with the given length and initializes it with the gradient values for use with the Job System
        /// </summary>
        /// <param name="gradient"></param>
        /// <param name="length"></param>
        /// <param name="allocator"></param>
        /// <returns></returns>
        public static NativeArray<Color> ToNativeArray(this Gradient gradient, int length, Allocator allocator = Allocator.TempJob)
        {
            var gradientArray = new NativeArray<Color>(length, allocator);
            for (int i = 0; i < length; i++)
            {
                gradientArray[i] = gradient.Evaluate(i / (float)length);
            }
            return gradientArray;
        }

    }

    /*! @} */
}

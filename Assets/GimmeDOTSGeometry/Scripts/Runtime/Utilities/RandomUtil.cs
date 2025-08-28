using Unity.Mathematics;
using UnityEngine;

namespace GimmeDOTSGeometry
{
    /*! \addtogroup Mathematics
     * @{
     */

    public static class RandomUtil 
    {
        private static readonly int PERLIN_PERMUTATIONS = 256;

        private static int[] Permutation;
        private static float3[] Gradients;

        static RandomUtil() {

            Permutation = new int[PERLIN_PERMUTATIONS * 2];
            Gradients = new float3[PERLIN_PERMUTATIONS];

            for (int i = 0; i < PERLIN_PERMUTATIONS; i++)
            {
                Gradients[i] = UnityEngine.Random.onUnitSphere;
                Permutation[i] = i;
            }

            for(int i = 0; i < PERLIN_PERMUTATIONS; i++)
            {
                int swapPos = UnityEngine.Random.Range(0, PERLIN_PERMUTATIONS);
                AlgoUtil.Swap(ref Permutation[i], ref Permutation[swapPos]);
            }

            for (int i = PERLIN_PERMUTATIONS; i < PERLIN_PERMUTATIONS * 2; i++)
            {
                Permutation[i] = Permutation[i - PERLIN_PERMUTATIONS];
            }
        }


        /// <summary>
        /// Returns a random vector on the unit cirlce
        /// </summary>
        /// <returns></returns>
        public static Vector2 OnUnitCircle()
        {
            float angle = UnityEngine.Random.Range(0.0f, Constants.TAU);
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }

        /// <summary>
        /// Returns a random point within a rectangle
        /// </summary>
        /// <param name="rect"></param>
        /// <returns></returns>
        public static Vector2 WithinRectangle(Rect rect)
        {
            float rndX = UnityEngine.Random.Range(rect.xMin, rect.xMax);
            float rndY = UnityEngine.Random.Range(rect.yMin, rect.yMax);

            return new Vector2(rndX, rndY);
        }

        /// <summary>
        /// Returns a random point within the given bounds
        /// </summary>
        /// <param name="bounds"></param>
        /// <returns></returns>
        public static Vector3 WithinBounds(Bounds bounds)
        {
            var min = bounds.min;
            var max = bounds.max;

            float rndX = UnityEngine.Random.Range(min.x, max.x);
            float rndY = UnityEngine.Random.Range(min.y, max.y);
            float rndZ = UnityEngine.Random.Range(min.z, max.z);

            return new Vector3(rndX, rndY, rndZ);
        }

        /// <summary>
        /// Returns a random point where each axis is between a minimum and a maximum
        /// </summary>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        public static Vector2 Range(Vector2 min, Vector2 max)
        {
            float rndX = UnityEngine.Random.Range(min.x, max.x);
            float rndY = UnityEngine.Random.Range(min.y, max.y);

            return new Vector2(rndX, rndY);
        }

        /// <summary>
        /// Returns a random point where each axis is between a minimum and a maximum
        /// </summary>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        public static Vector3 Range(Vector3 min, Vector3 max)
        {
            float rndX = UnityEngine.Random.Range(min.x, max.x);
            float rndY = UnityEngine.Random.Range(min.y, max.y);
            float rndZ = UnityEngine.Random.Range(min.z, max.z);

            return new Vector3(rndX, rndY, rndZ);
        }

        private static int PerlinHash(int3 pos)
        {
            return Permutation[Permutation[Permutation[pos.x] + pos.y] + pos.z];
        }

        //https://web.archive.org/web/20180616011332/http://www.scratchapixel.com/lessons/procedural-generation-virtual-worlds%20/perlin-noise-part-2
        /// <summary>
        /// Calculates perlin noise at a position in space (analogous to Mathf.PerlinNoise)
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="z"></param>
        /// <returns></returns>
        public static float PerlinNoise3D(float x, float y, float z)
        {
            float3 p = new float3(x, y, z);

            int3 pos0 = (int3)math.floor(p) % PERLIN_PERMUTATIONS;
            int3 pos1 = (pos0 + 1) % PERLIN_PERMUTATIONS;

            float3 t = math.frac(p - pos0);
            float3 tMinus = t - 1;

            float3 uvw = math.smoothstep(0, 1, t);

            float3 c000 = Gradients[PerlinHash(pos0)];
            float3 c100 = Gradients[PerlinHash(new int3(pos1.x, pos0.y, pos0.z))];
            float3 c010 = Gradients[PerlinHash(new int3(pos0.x, pos1.y, pos0.z))];
            float3 c110 = Gradients[PerlinHash(new int3(pos1.x, pos1.y, pos0.z))];

            float3 c001 = Gradients[PerlinHash(new int3(pos0.x, pos0.y, pos1.z))];
            float3 c101 = Gradients[PerlinHash(new int3(pos1.x, pos0.y, pos1.z))];
            float3 c011 = Gradients[PerlinHash(new int3(pos0.x, pos1.y, pos1.z))];
            float3 c111 = Gradients[PerlinHash(pos1)];

            float3 p000 = t;
            float3 p100 = new float3(tMinus.x, t.y, t.z);
            float3 p010 = new float3(t.x, tMinus.y, t.z);
            float3 p110 = new float3(tMinus.x, tMinus.y, t.z);

            float3 p001 = new float3(t.x, t.y, tMinus.z);
            float3 p101 = new float3(tMinus.x, t.y, tMinus.z);
            float3 p011 = new float3(t.x, tMinus.y, tMinus.z);
            float3 p111 = tMinus;

            float a = math.lerp(math.dot(c000, p000), math.dot(c100, p100), uvw.x);
            float b = math.lerp(math.dot(c010, p010), math.dot(c110, p110), uvw.x);
            float c = math.lerp(math.dot(c001, p001), math.dot(c101, p101), uvw.x);
            float d = math.lerp(math.dot(c011, p011), math.dot(c110, p111), uvw.x);

            float e = math.lerp(a, b, uvw.y);
            float f = math.lerp(c, d, uvw.y);

            return math.lerp(e, f, uvw.z);
        }

        
     }

    /*! @} */
}

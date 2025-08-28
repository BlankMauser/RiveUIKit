using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace GimmeDOTSGeometry
{
    /*! \addtogroup Clustering
     * @{
     */

    public static class DBSCAN
    {
        public static int UNDEFINED_LABEL = -1;
        public static int NOISE_LABEL = 0;

        [BurstCompile]
        public unsafe struct DBSCANJob : IJob
        {
            [ReadOnly, NoAlias]
            public NativeList<UnsafeList<int>> neighbors;

            [NoAlias]
            public NativeArray<int> clusters;

            public int minPts;

            public int noiseLabel;
            public int undefinedLabel;

            public void Execute()
            {
                UnsafeUtility.MemSet(this.clusters.GetUnsafePtr(), byte.MaxValue, sizeof(int) * this.neighbors.Length);
                int clusterCount = 0;
                UnsafeList<int> pointNeighbors = new UnsafeList<int>(4, Allocator.Temp);
                for(int i = 0; i < this.neighbors.Length; i++)
                {
                    pointNeighbors.Clear();
                    int currentCluster = this.clusters[i];
                    if (currentCluster != this.undefinedLabel) continue;

                    pointNeighbors.AddRange(this.neighbors[i]);
                    if(pointNeighbors.Length < this.minPts)
                    {
                        this.clusters[i] = this.noiseLabel;
                        continue;
                    }

                    clusterCount++;
                    this.clusters[i] = clusterCount;

                    for(int j = 0; j < pointNeighbors.Length; j++)
                    {
                        int neighborIdx = pointNeighbors[j];
                        if (neighborIdx == i) continue;

                        if (this.clusters[neighborIdx] == this.noiseLabel) this.clusters[neighborIdx] = clusterCount;
                        if (this.clusters[neighborIdx] > this.undefinedLabel) continue;

                        this.clusters[neighborIdx] = clusterCount;
                        var neighbors = this.neighbors[neighborIdx];
                        if(neighbors.Length >= this.minPts)
                        {
                            pointNeighbors.AddRange(neighbors);
                        }
                    }

                }
            }
        }


        /// <summary>
        /// Labels a point set based on their proximity. For more information, take look at <see href="https://en.wikipedia.org/wiki/DBSCAN">Wikipedia</see>
        /// </summary>
        /// <param name="points">The points to be clustered</param>
        /// <param name="minPts">The minimum number of points that have to be in a group to be considered a cluster</param>
        /// <param name="epsilon">The search radius to find neighboring points</param>
        /// <param name="neighbors">The list of neighbors within an epsilon-radius for each point that has to be preallocated before calling the method</param>
        /// <param name="clusters">An array of integers, where each number represents a cluster</param>
        /// <param name="batchSize"></param>
        /// <param name="allocator"></param>
        /// <param name="dependsOn"></param>
        /// <returns></returns>
        public static JobHandle DBSCAN2D(NativeArray<float2> points, int minPts, float epsilon,
            ref NativeList<UnsafeList<int>> neighbors, ref NativeList<int> clusters, int batchSize = 512, Allocator allocator = Allocator.TempJob, JobHandle dependsOn = default)
        {

            var allRadiusHandle = SpecialQuery.AllRadiusParallelQuery2D(epsilon, points, ref neighbors, batchSize, allocator, dependsOn);

            var dbscanJob = new DBSCANJob()
            {
                clusters = clusters.AsArray(),
                neighbors = neighbors,
                minPts = minPts,
                noiseLabel = NOISE_LABEL,
                undefinedLabel = UNDEFINED_LABEL,
            };

            var dbscanHandle = dbscanJob.Schedule(allRadiusHandle);

            return dbscanHandle;
        }

        /// <summary>
        /// Labels a point set based on their proximity. For more information, take look at <see href="https://en.wikipedia.org/wiki/DBSCAN">Wikipedia</see>.
        /// </summary>
        /// <param name="points">The points to be clustered</param>
        /// <param name="minPts">The minimum number of points that have to be in a group to be considered a cluster</param>
        /// <param name="epsilon">The search radius to find neighboring points</param>
        /// <param name="clusters">An array of integers, where each number represents a cluster</param>
        /// <param name="batchSize"></param>
        /// <param name="allocator"></param>
        /// <param name="dependsOn"></param>
        /// <returns></returns>
        public static void DBSCAN2D(NativeArray<float2> points, int minPts, float epsilon,
            ref NativeArray<int> clusters, int batchSize = 512, Allocator allocator = Allocator.TempJob, JobHandle dependsOn = default)
        {
            NativeList<UnsafeList<int>> neighbors = new NativeList<UnsafeList<int>>(points.Length, allocator);
            for (int i = 0; i < points.Length; i++)
            {
                neighbors.Add(new UnsafeList<int>(32, allocator));
            }

            var allRadiusHandle = SpecialQuery.AllRadiusParallelQuery2D(epsilon, points, ref neighbors, batchSize, allocator, dependsOn);

            var dbscanJob = new DBSCANJob()
            {
                clusters = clusters,
                neighbors = neighbors,
                minPts = minPts,
                noiseLabel = NOISE_LABEL,
                undefinedLabel = UNDEFINED_LABEL,
            };

            dbscanJob.Schedule(allRadiusHandle).Complete();
            for (int i = 0; i < points.Length; i++)
            {
                neighbors[i].Dispose();
            }
            neighbors.Dispose();
        }

        public static JobHandle DBSCAN3D(NativeArray<float3> points, int minPts, float epsilon,
            ref NativeList<UnsafeList<int>> neighbors, ref NativeList<int> clusters, int batchSize = 512, Allocator allocator = Allocator.TempJob, JobHandle dependsOn = default)
        {
            var allRadiusHandle = SpecialQuery.AllRadiusParallelQuery3D(epsilon, points, ref neighbors, batchSize, allocator, dependsOn);

            var dbscanJob = new DBSCANJob()
            {
                clusters = clusters.AsArray(),
                neighbors = neighbors,
                minPts = minPts,
                noiseLabel = NOISE_LABEL,
                undefinedLabel = UNDEFINED_LABEL,
            };

            var dbscanHandle = dbscanJob.Schedule(allRadiusHandle);

            return dbscanHandle;
        }
 
        public static void DBSCAN3D(NativeArray<float3> points, int minPts, float epsilon,
            ref NativeArray<int> clusters, int batchSize = 512, Allocator allocator = Allocator.TempJob, JobHandle dependsOn = default)
        {
            NativeList<UnsafeList<int>> neighbors = new NativeList<UnsafeList<int>>(points.Length, allocator);
            for(int i = 0; i < points.Length; i++)
            {
                neighbors.Add(new UnsafeList<int>(32, allocator));
            }

            var allRadiushandle = SpecialQuery.AllRadiusParallelQuery3D(epsilon, points, ref neighbors, batchSize, allocator, dependsOn);

            var dbscanJob = new DBSCANJob()
            {
                clusters = clusters,
                neighbors = neighbors,
                minPts = minPts,
                noiseLabel = NOISE_LABEL,
                undefinedLabel = UNDEFINED_LABEL
            };

            
            dbscanJob.Schedule(allRadiushandle).Complete();
            for (int i = 0; i < points.Length; i++)
            {
                neighbors[i].Dispose();
            }
            neighbors.Dispose();
        }

    }

    /*! @} */
}

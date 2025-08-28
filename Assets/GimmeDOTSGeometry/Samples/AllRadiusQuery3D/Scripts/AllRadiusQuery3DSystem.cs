using System.Collections.Generic;
using Unity.Burst;
using Unity.Burst.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Jobs;
using UnityEngine.Profiling;

namespace GimmeDOTSGeometry.Samples
{
    public class AllRadiusQuery3DSystem : MonoBehaviour
    {

        #region Public Fields

        public Gradient heatmap;

        public float pointSize = 0.1f;
        public float allRadius = 0.5f;

        public int initialPoints;
        public int maxHeat = 16;

        public Material sphereMaterial;
        public Material boundsMaterial;

        public Vector3 maxVelocity;

        public Bounds bounds;

        #endregion

        #region Private Fields

        private bool useParallelQuery = false;
        private bool usePresortedQueue = false;

        private int positionCount = 0;
        private int batches = 512;

        private List<MeshRenderer> sphereRenderers = new List<MeshRenderer>();
        private List<MeshFilter> sphereFilter = new List<MeshFilter>();

        private MaterialPropertyBlock mpb;

        private NativeList<UnsafeList<int>> queryResults;
        private NativeArray<SpecialQueryJobs.ShapeEventPoint3D> presortedQueue;

        private NativeList<float3> positions;
        private NativeList<float3> velocities;

        private Sampler allRadiusQuerySampler = null;

        private TransformAccessArray pointsAccessArray;

        #endregion

        private static readonly string SHADER_COLOR = "_Color";
        private static readonly ProfilerMarker allRadiusQueryMarker = new ProfilerMarker("AllRadiusQuery");


        public bool IsUsingParallelQuery() => this.useParallelQuery;
        public bool IsUsingPresortedQueue() => this.usePresortedQueue;

        public Sampler GetAllRadiusQuerySampler() => this.allRadiusQuerySampler;

        public int GetNrOfPoints() => this.positionCount;

        public void EnableParallelQuery(bool enable)
        {
            this.useParallelQuery = enable;
        }

        public void CreateNewPresortedQueue()
        {
            this.presortedQueue.Dispose();

            this.presortedQueue = new NativeArray<SpecialQueryJobs.ShapeEventPoint3D>(this.positionCount * 2, Allocator.Persistent);

            var presortJob = SpecialQuery.CreateSortedRadiusEventQueue3D(this.allRadius, this.positions.AsArray(), ref this.presortedQueue);
            presortJob.Complete();
        }

        public void EnablePresortedQueue(bool enable)
        {
            this.usePresortedQueue = enable;
            if(this.usePresortedQueue)
            {
                this.CreateNewPresortedQueue();
            }
        }

        public int GetBatches() => this.batches;

        public void SetBatches(int batches)
        {
            this.batches = batches;
        }

        private void Start()
        {
            this.mpb = new MaterialPropertyBlock();
            Color c = this.heatmap.Evaluate(0.0f);
            this.mpb.SetColor(SHADER_COLOR, c);

            this.pointsAccessArray = new TransformAccessArray(this.initialPoints);
            this.positions = new NativeList<float3>(this.initialPoints, Allocator.Persistent);
            this.velocities = new NativeList<float3>(this.initialPoints, Allocator.Persistent);
            this.queryResults = new NativeList<UnsafeList<int>>(this.initialPoints, Allocator.Persistent);

            this.presortedQueue = new NativeArray<SpecialQueryJobs.ShapeEventPoint3D>(1, Allocator.Persistent);

            var boundsGo = new GameObject("Bounds");
            var mr = boundsGo.AddComponent<MeshRenderer>();
            var mf = boundsGo.AddComponent<MeshFilter>();

            mr.material = this.boundsMaterial;
            mf.mesh = MeshUtil.CreateBoxOutline(this.bounds, 0.1f);

            var boundsGo2 = new GameObject("Bounds 2");
            mr = boundsGo2.AddComponent<MeshRenderer>();
            mf = boundsGo2.AddComponent<MeshFilter>();

            var outerBounds = this.bounds;
            outerBounds.Expand(0.5f);

            mr.material = this.boundsMaterial;
            mf.mesh = MeshUtil.CreateBoxOutline(outerBounds, 0.1f);

            this.AddPoints(this.initialPoints);
        }

        public void SetAllRadius(float radius)
        {
            this.allRadius = radius;

            var mesh = MeshUtil.CreateUVSphere(this.allRadius, 12, 12);
            for (int i = 0; i < this.sphereFilter.Count; i++)
            {
                this.sphereFilter[i].sharedMesh = mesh;
            }
        }

        public void AddPoints(int nrOfPoints)
        {
            this.positionCount += nrOfPoints;

            var pointBounds = this.bounds;
            pointBounds.Expand(-this.pointSize);

            for(int i = 0; i < nrOfPoints; i++)
            {
                var worldPos = RandomUtil.WithinBounds(pointBounds);

                var point = new GameObject($"Point_{this.positionCount + i}");
                point.transform.parent = this.transform;
                point.transform.position = worldPos;

                var meshRenderer = point.AddComponent<MeshRenderer>();
                var meshFilter = point.AddComponent<MeshFilter>();

                meshRenderer.material = this.sphereMaterial;
                meshFilter.mesh = MeshUtil.CreateUVSphere(this.allRadius, 12, 12);

                this.sphereFilter.Add(meshFilter);
                this.sphereRenderers.Add(meshRenderer);

                this.positions.Add(worldPos);

                float3 velocity = RandomUtil.Range(-this.maxVelocity, this.maxVelocity);

                this.velocities.Add(velocity);

                this.queryResults.Add(new UnsafeList<int>(32, Allocator.Persistent));

                this.pointsAccessArray.Add(point.transform);
            }

            this.CreateNewPresortedQueue();
        }


        [BurstCompile]
        private struct UpdatePointsJob : IJobParallelForTransform
        {
            public Bounds bounds;

            public float deltaTime;
            public float pointSize;

            [NoAlias]
            public NativeArray<float3> positions;

            [NoAlias]
            public NativeArray<float3> velocities;

            public void Execute(int index, TransformAccess transform)
            {
                var pos = this.positions[index];

                var velocity = this.velocities[index];

                float3 nextPos = math.mad(velocity, this.deltaTime, pos);

                float3 min = (float3)this.bounds.min + this.pointSize;
                float3 max = (float3)this.bounds.max - this.pointSize;

                if (Hint.Unlikely(nextPos.x > max.x))
                {
                    velocity = math.reflect(velocity, new float3(-1.0f, 0.0f, 0.0f));
                    nextPos.x -= (nextPos.x - max.x) * 2.0f;
                }
                else if (Hint.Unlikely(nextPos.x < min.x))
                {
                    velocity = math.reflect(velocity, new float3(1.0f, 0.0f, 0.0f));
                    nextPos.x += (min.x - nextPos.x) * 2.0f;
                }

                if (Hint.Unlikely(nextPos.y > max.y))
                {
                    velocity = math.reflect(velocity, new float3(0.0f, -1.0f, 0.0f));
                    nextPos.y -= (nextPos.y - max.y) * 2.0f;
                }
                else if (Hint.Unlikely(nextPos.y < min.y))
                {
                    velocity = math.reflect(velocity, new float3(0.0f, 1.0f, 0.0f));
                    nextPos.y += (min.y - nextPos.y) * 2.0f;
                }

                if (Hint.Unlikely(nextPos.z > max.z))
                {
                    velocity = math.reflect(velocity, new float3(0.0f, 0.0f, -1.0f));
                    nextPos.z -= (nextPos.z - max.z) * 2.0f;
                }
                else if (Hint.Unlikely(nextPos.z < min.z))
                {
                    velocity = math.reflect(velocity, new float3(0.0f, 0.0f, 1.0f));
                    nextPos.z += (min.z - nextPos.z) * 2.0f;
                }

                this.velocities[index] = velocity;
                this.positions[index] = nextPos;

                transform.position = nextPos;
            }
        }

        private void UpdateColor()
        {
            for(int i = 0; i < this.queryResults.Length; i++)
            {
                var list = this.queryResults[i];
                float percent = list.Length / (float)maxHeat;
                var color = this.heatmap.Evaluate(percent);

                this.mpb.SetColor(SHADER_COLOR, color);
                this.sphereRenderers[i].SetPropertyBlock(this.mpb);
            }
        }

        private void Update()
        {
            var updatePointsJob = new UpdatePointsJob()
            {
                bounds = this.bounds,
                deltaTime = Time.deltaTime,
                pointSize = this.pointSize,
                positions = this.positions.AsArray(),
                velocities = this.velocities.AsArray(),
            };

            updatePointsJob.Schedule(this.pointsAccessArray).Complete();

            if(this.useParallelQuery)
            {
                allRadiusQueryMarker.Begin();

                if(this.usePresortedQueue)
                {
                    
                    var presortedAllRadiusParallelQueryJob = SpecialQuery.PresortedAllRadiusParallelQuery3D(this.allRadius,
                        this.positions.AsArray(), ref this.queryResults, ref this.presortedQueue, this.batches);
                    presortedAllRadiusParallelQueryJob.Complete();
                }
                else
                {
                    
                    var allRadiusParallelQueryJob = SpecialQuery.AllRadiusParallelQuery3D(this.allRadius,
                        this.positions.AsArray(), ref this.queryResults, this.batches);
                    allRadiusParallelQueryJob.Complete();
                }

                allRadiusQueryMarker.End();
            } else
            {
                allRadiusQueryMarker.Begin();
                
                var allRadiusQueryJob = SpecialQuery.AllRadiusQuery3D(this.allRadius, this.positions.AsArray(), ref this.queryResults);
                allRadiusQueryJob.Complete();
                

                allRadiusQueryMarker.End();
            }

            this.UpdateColor();

            if(this.allRadiusQuerySampler == null || this.allRadiusQuerySampler.isValid)
            {
                this.allRadiusQuerySampler = Sampler.Get("AllRadiusQuery");
            }
        }

        private void Dispose()
        {
            this.velocities.DisposeIfCreated();
            this.positions.DisposeIfCreated();
            this.presortedQueue.DisposeIfCreated();

            if(this.pointsAccessArray.isCreated)
            {
                this.pointsAccessArray.Dispose();
            }

            if(this.queryResults.IsCreated)
            {
                for(int i = 0; i < this.queryResults.Length; i++)
                {
                    var list = this.queryResults[i];
                    list.Dispose();
                }
                this.queryResults.Dispose();
            }
        }

        private void OnDestroy()
        {
            this.Dispose();
        }
    }
}

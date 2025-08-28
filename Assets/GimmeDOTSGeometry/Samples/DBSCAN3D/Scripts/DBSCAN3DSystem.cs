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
    public class DBSCAN3DSystem : MonoBehaviour
    {

        #region Public Fields

        public float pointSize = 0.1f;
        public float perlinScale = 0.01f;
        public float gradientStrength = 1.0f;
        public float dampening = 0.1f;

        public int initialPoints;
        public int minClusterPoints = 7;
        public int gradientResolution = 128;

        public Material colorMaterial;
        public Material boundsMaterial;

        public Vector3 maxVelocity;

        public Bounds bounds;

        #endregion

        #region Private Fields

        private float epsilon = 0.5f;

        private int positionCount;

        private List<MeshRenderer> pointRenderers = new List<MeshRenderer>();

        private Dictionary<int, MaterialPropertyBlock> clusterColors = new();

        private NativeArray<float> noiseField;
        private NativeArray<float3> gradientField;

        private NativeList<int> clusteringResult;

        private NativeList<float3> positions;
        private NativeList<float3> velocities;

        private NativeList<UnsafeList<int>> neighbors;

        private Sampler dbscanSampler = null;

        private TransformAccessArray pointsAccessArray;

        #endregion

        private static readonly string SHADER_COLOR = "_Color";
        private static readonly ProfilerMarker dbscanMarker = new ProfilerMarker("DBSCAN");

        public float Epsilon
        {
            get => this.epsilon;
            set => this.epsilon = value;
        }

        public Sampler GetDBSCANSampler() => this.dbscanSampler;

        public int GetNrOfPoints() => this.positionCount;

        private void FillGradientGrid()
        {
            for(int x = 0; x < this.gradientResolution; x++)
            {
                for(int y = 0; y < this.gradientResolution; y++)
                {
                    for(int z = 0; z < this.gradientResolution; z++)
                    {
                        int idx = z * this.gradientResolution * this.gradientResolution + y * this.gradientResolution + x;
                        this.noiseField[idx] = RandomUtil.PerlinNoise3D(x * this.perlinScale, y * this.perlinScale, z * this.perlinScale);
                    }
                }
            }

            for(int x = 0; x < this.gradientResolution; x++)
            {
                for(int y = 0; y < this.gradientResolution; y++)
                {
                    for(int z = 0; z < this.gradientResolution; z++)
                    {
                        int xMinus = Mathf.Clamp(x - 1, 0, this.gradientResolution - 1);
                        int yMinus = Mathf.Clamp(y - 1, 0, this.gradientResolution - 1);
                        int zMinus = Mathf.Clamp(z - 1, 0, this.gradientResolution - 1);

                        int xPlus = Mathf.Clamp(x + 1, 0, this.gradientResolution - 1);
                        int yPlus = Mathf.Clamp(y + 1, 0, this.gradientResolution - 1);
                        int zPlus = Mathf.Clamp(z + 1, 0, this.gradientResolution - 1);

                        int xMinIdx = z * this.gradientResolution * this.gradientResolution + y * this.gradientResolution + xMinus;
                        int xPlusIdx = z * this.gradientResolution * this.gradientResolution + y * this.gradientResolution + xPlus;

                        int yMinIdx = z * this.gradientResolution * this.gradientResolution + yMinus * this.gradientResolution + x;
                        int yPlusIdx = z * this.gradientResolution * this.gradientResolution + yPlus * this.gradientResolution + x;

                        int zMinIdx = zMinus * this.gradientResolution * this.gradientResolution + y * this.gradientResolution + x;
                        int zPlusIdx = zPlus * this.gradientResolution * this.gradientResolution + y * this.gradientResolution + x;

                        float xMinVal = this.noiseField[xMinIdx];
                        float xPlusVal = this.noiseField[xPlusIdx];

                        float yMinVal = this.noiseField[yMinIdx];
                        float yPlusVal = this.noiseField[yPlusIdx];

                        float zMinVal = this.noiseField[zMinIdx];
                        float zPlusVal = this.noiseField[zPlusIdx];

                        float xDir = xPlusVal - xMinVal;
                        float yDir = yPlusVal - yMinVal;
                        float zDir = zPlusVal - zMinVal;

                        int idx = z * this.gradientResolution * this.gradientResolution + y * this.gradientResolution + x;
                        this.gradientField[idx] = new float3(xDir, yDir, zDir);
                    }
                }
            }
        }

        private void Start()
        {
            this.pointsAccessArray = new TransformAccessArray(this.initialPoints);
            this.positions = new NativeList<float3>(this.initialPoints, Allocator.Persistent);
            this.velocities = new NativeList<float3>(this.initialPoints, Allocator.Persistent);
            this.clusteringResult = new NativeList<int>(this.initialPoints, Allocator.Persistent);
            this.noiseField = new NativeArray<float>(this.gradientResolution * this.gradientResolution * this.gradientResolution, Allocator.Persistent);
            this.gradientField = new NativeArray<float3>(this.gradientResolution * this.gradientResolution * this.gradientResolution, Allocator.Persistent);
            this.neighbors = new NativeList<UnsafeList<int>>(this.initialPoints, Allocator.Persistent);

            this.FillGradientGrid();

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

        public void AddPoints(int nrOfPoints)
        {
            this.positionCount += nrOfPoints;

            var pointBounds = this.bounds;
            pointBounds.Expand(-this.pointSize);
            for(int i = 0; i < nrOfPoints; i++)
            {
                Vector3 worldPos = RandomUtil.WithinBounds(pointBounds);

                var point = new GameObject($"Point_{this.positionCount + i}");
                point.transform.parent = this.transform;
                point.transform.position = worldPos;

                var meshRenderer = point.AddComponent<MeshRenderer>();
                var meshFilter = point.AddComponent<MeshFilter>();

                meshRenderer.material = this.colorMaterial;
                meshFilter.mesh = MeshUtil.CreateUVSphere(this.pointSize, 12, 12);

                this.pointRenderers.Add(meshRenderer);

                this.positions.Add(worldPos);
                this.clusteringResult.Add(DBSCAN.NOISE_LABEL);
                this.neighbors.Add(new UnsafeList<int>(32, Allocator.Persistent));

                float3 velocity = RandomUtil.Range(-this.maxVelocity, this.maxVelocity);

                this.velocities.Add(velocity);

                this.pointsAccessArray.Add(point.transform);
            }
        }

        [BurstCompile]
        private struct UpdatePointsJob : IJobParallelForTransform
        {
            public Bounds bounds;

            public float deltaTime;
            public float pointSize;
            public float gradientStrength;
            public float dampening;

            public int gradientResolution;

            [NoAlias]
            public NativeArray<float3> positions;

            [NoAlias]
            public NativeArray<float3> velocities;

            [NoAlias, ReadOnly, NativeDisableParallelForRestriction]
            public NativeArray<float3> gradientField;


            public void Execute(int index, TransformAccess transform)
            {
                var pos = this.positions[index];
                var velocity = this.velocities[index];

                float3 nextPos = math.mad(velocity, this.deltaTime, pos);

                float3 max = (float3)this.bounds.max - this.pointSize;
                float3 min = (float3)this.bounds.min + this.pointSize;

                float3 percent = (pos - (float3)this.bounds.min) / this.bounds.size;
                int3 coords = (int3)(percent * this.gradientResolution);
                int idx = coords.z * this.gradientResolution * this.gradientResolution + coords.y * this.gradientResolution + coords.x;
                idx = math.clamp(idx, 0, this.gradientResolution * this.gradientResolution * this.gradientResolution);
                float3 gradient = this.gradientField[idx] * this.gradientStrength;

                velocity += gradient * this.deltaTime;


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

                velocity = velocity * (1.0f - this.dampening * this.deltaTime);

                this.velocities[index] = velocity;
                this.positions[index] = nextPos;

                transform.position = nextPos;
            }
        }

        private void UpdateColor()
        {
            for(int i = 0; i < this.clusteringResult.Length; i++)
            {
                int cluster = this.clusteringResult[i];

                MaterialPropertyBlock mpb;
                if(this.clusterColors.ContainsKey(cluster))
                {
                    mpb = this.clusterColors[cluster];
                }
                else
                {
                    mpb = new MaterialPropertyBlock();
                    Color rndColor = new Color(UnityEngine.Random.Range(0.1f, 1.0f),
                        UnityEngine.Random.Range(0.1f, 1.0f),
                        UnityEngine.Random.Range(0.5f, 1.0f));

                    mpb.SetColor(SHADER_COLOR, rndColor);

                    this.clusterColors.Add(cluster, mpb);
                }

                this.pointRenderers[i].SetPropertyBlock(mpb);
            }

        }

        public void NegateGradients()
        {
            this.gradientStrength = -this.gradientStrength;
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
                gradientField = this.gradientField,
                gradientResolution = this.gradientResolution,
                gradientStrength = this.gradientStrength,
                dampening = this.dampening,
            };

            updatePointsJob.Schedule(this.pointsAccessArray).Complete();

            dbscanMarker.Begin();

            var dbscanJob = DBSCAN.DBSCAN3D(this.positions.AsArray(), this.minClusterPoints, this.epsilon, ref this.neighbors, ref this.clusteringResult);
            dbscanJob.Complete();

            dbscanMarker.End();

            this.UpdateColor();

            if(this.dbscanSampler == null || !this.dbscanSampler.isValid)
            {
                this.dbscanSampler = Sampler.Get("DBSCAN");
            }
        }


        private void Dispose()
        {
            this.velocities.DisposeIfCreated();
            this.positions.DisposeIfCreated();
            this.clusteringResult.DisposeIfCreated();
            this.noiseField.DisposeIfCreated();
            this.gradientField.DisposeIfCreated();

            if(this.pointsAccessArray.isCreated)
            {
                this.pointsAccessArray.Dispose();
            }

            if (this.neighbors.IsCreated)
            {
                for (int i = 0; i < this.neighbors.Length; i++)
                {
                    var list = this.neighbors[i];
                    list.Dispose();
                }
                this.neighbors.Dispose();
            }
        }

        private void OnDestroy()
        {
            this.Dispose();
        }
    }
}

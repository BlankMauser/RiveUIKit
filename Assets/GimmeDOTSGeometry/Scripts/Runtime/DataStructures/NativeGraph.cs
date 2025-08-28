using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace GimmeDOTSGeometry
{


    public struct GraphVertex
    {
        public int dataPtr;

        public UnsafeList<int> vertexPointers;
    }

    /*! \addtogroup DataStructures Data Structures
     * @{
     */

    /// <summary>
    /// A directional graph represenation using an adjacency list for use with the Unity Job System. Each vertex can store
    /// a pointer (int). It is up to the user to connect vertices and data
    /// </summary>
    public struct NativeGraph : IDisposable
    {
        public Allocator allocator;

        public NativeList<GraphVertex> vertices;

        public NativeGraph(Allocator allocator)
        {
            this.vertices = new NativeList<GraphVertex>(allocator);
            this.allocator = allocator;
        }

        /// <summary>
        /// Adds a vertex to the graph with a given pointer
        /// </summary>
        /// <param name="dataPtr"></param>
        public void AddVertex(int dataPtr)
        {
            this.vertices.Add(new GraphVertex()
            {
                dataPtr = dataPtr,
                vertexPointers = new UnsafeList<int>(1, this.allocator),
            });
        }

        /// <summary>
        /// Connects the first vertex index with the second vertex index with a directional edge
        /// </summary>
        /// <param name="vertexIdx"></param>
        /// <param name="connectedVertexIdx"></param>
        public unsafe void AddEdge(int vertexIdx, int connectedVertexIdx)
        {
            //Copying lists is expensive -> pointers are better
            var vertex = this.vertices[vertexIdx];
            var list = &vertex.vertexPointers;
            list->Add(connectedVertexIdx);
            this.vertices[vertexIdx] = vertex;
        }

        /// <summary>
        /// Clears all adjacency lists and vertices
        /// </summary>
        public void Clear()
        {
            for (int i = 0; i < this.vertices.Length; i++)
            {
                if (this.vertices[i].vertexPointers.IsCreated)
                {
                    var vertex = this.vertices[i];
                    var list = vertex.vertexPointers;
                    list.m_length = 0;
                    vertex.vertexPointers = list;
                    this.vertices[i] = vertex;
                }
            }
            this.vertices.Clear();
        }

        public void Dispose()
        {
            for (int i = 0; i < this.vertices.Length; i++)
            {
                if (this.vertices[i].vertexPointers.IsCreated)
                {
                    this.vertices[i].vertexPointers.Dispose();
                }
            }
            this.vertices.DisposeIfCreated();
        }


    }

    /*! @} */
}

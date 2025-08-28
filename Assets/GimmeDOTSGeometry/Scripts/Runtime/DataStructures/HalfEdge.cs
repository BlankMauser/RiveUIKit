namespace GimmeDOTSGeometry
{
    /*! \addtogroup DataStructures Data Structures
     * @{
     */

    /// <summary>
    /// A useful edge data structure, that can be used to build polygons, maps, diagrams etc.
    /// </summary>
    public struct HalfEdge
    {
        /// <summary>
        /// Pointer to a forward half edge
        /// </summary>
        public int fwd;

        /// <summary>
        /// Pointer to a backwards half edge
        /// </summary>
        public int back;

        /// <summary>
        /// Index of the forward vertex
        /// </summary>
        public int vertexFwd;

        /// <summary>
        /// Index of the backwards vertex
        /// </summary>
        public int vertexBack;

        /// <summary>
        /// Pointer to the twin of the half edge
        /// </summary>
        public int twin;

        /// <summary>
        /// Index of the face this half edge is assigned to (if it exists)
        /// </summary>
        public int face;

        public HalfEdge(int backwards, int forward, int vertexBack, int vertexFwd, int twin, int face)
        {
            this.fwd = forward;
            this.back = backwards;
            this.vertexFwd = vertexFwd;
            this.vertexBack = vertexBack;
            this.twin = twin;
            this.face = face;
        }
    }


    /*! @} */
}

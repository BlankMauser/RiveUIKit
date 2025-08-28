namespace GimmeDOTSGeometry
{
    /*! \addtogroup Algorithms
     * @{
     */

    public static class AlgoUtil 
    {
        /// <summary>
        /// Swaps the values of two elements by means of a temporary
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="a"></param>
        /// <param name="b"></param>
        public static void Swap<T>(ref T a, ref T b)
        {
            var tmp = a;
            a = b; 
            b = tmp;
        }

       
    }

    /*! @} */
}

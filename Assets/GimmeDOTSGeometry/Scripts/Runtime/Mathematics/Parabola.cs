using System;

namespace GimmeDOTSGeometry
{
    /*! \addtogroup Mathematics
     * @{
     */

    /// <summary>
    /// Parameters of a parabola function
    /// </summary>
    [Serializable]
    public struct Parabola : IGraphFunction
    {
        public float a;
        public float b;
        public float c;

        public Parabola(float a, float b, float c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        /// <summary>
        /// The value of this parabola at x
        /// </summary>
        /// <param name="x"></param>
        /// <returns></returns>
        public float Evaluate(float x)
        {
            return this.a * x * x 
                 + this.b * x 
                 + this.c;
        }
    }


    /*! @} */
}

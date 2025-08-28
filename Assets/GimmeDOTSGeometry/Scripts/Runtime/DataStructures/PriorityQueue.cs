using System.Collections.Generic;


namespace GimmeDOTSGeometry
{
    /*! \addtogroup DataStructures Data Structures
     * @{
     */

    /// <summary>
    /// Managed implementation of a priority queue (based on a binary heap)
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class PriorityQueue<T> : APriorityQueue<T>
    {

        private BinaryHeap<T> heap;


        public PriorityQueue(IComparer<T> comparer)
        {
            this.heap = new BinaryHeap<T>(comparer);
        }

        /// <summary>
        /// Enqueues an element into the queue
        /// </summary>
        /// <param name="element"></param>
        public override void Enqueue(T element)
        {
            this.heap.Insert(element);
        }

        /// <summary>
        /// Returns the value of the highest-priority element and removes it from the queue
        /// </summary>
        /// <returns></returns>
        public override T Dequeue()
        {
            return this.heap.Remove();
        }

        /// <summary>
        /// Retrieves the value of the highest-priority element, without taking it from the queue
        /// </summary>
        /// <returns></returns>
        public override T Peek()
        {
            return this.heap.Peek();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns>True if the queue is empty, and false otherwise</returns>
        public override bool IsEmpty()
        {
            return this.heap.IsEmpty();
        }

        public override int Count()
        {
            return this.heap.Count();
        }
    }


    /*! @} */
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_AdvC_02
{
    internal class QueueReverser
    {
        public static void ReverseFirstKElements(Queue<int> queue, int k)
        {
            if (queue == null || k <= 0 || k > queue.Count)
                return;

            Stack<int> stack = new Stack<int>();

            
            for (int i = 0; i < k; i++)
            {
                stack.Push(queue.Dequeue());
            }


            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }

         
            int remainingCount = queue.Count - k;
            for (int i = 0; i < remainingCount; i++)
            {
                queue.Enqueue(queue.Dequeue());
            }
        }
    }
}

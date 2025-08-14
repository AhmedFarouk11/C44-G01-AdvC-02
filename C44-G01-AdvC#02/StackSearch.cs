using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_AdvC_02
{
    public class StackSearch
    {
        public StackSearch() { }
        public void stackpush(Stack<int> stack , int[] numbers) 
        {
            foreach (var num in numbers)
            {
                stack.Push(num);
            }
        }
        public void SearchTarget(Stack<int> stack, int target)
        {
            int count = 0;
            bool found = false;

            foreach (var item in stack)
            {
                count++;
                if (item == target)
                {
                    Console.WriteLine($"Target was found successfully and the count = {count}");
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("Target was not found");
            }
        }
    }
}

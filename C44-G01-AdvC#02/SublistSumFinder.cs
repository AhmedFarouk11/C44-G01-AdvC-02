using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_AdvC_02
{
    internal class SublistSumFinder
    {
        public static List<int> FindSublistWithSum(List<int> numbers, int target)
        {
            int start = 0;
            int currentSum = 0;

            for (int end = 0; end < numbers.Count; end++)
            {
                currentSum += numbers[end];

                while (currentSum > target && start <= end)
                {
                    currentSum -= numbers[start];
                    start++;
                }

              
                if (currentSum == target)
                {
                    return numbers.GetRange(start, end - start + 1);
                }
            }

            return new List<int>(); 
        }
    }
}

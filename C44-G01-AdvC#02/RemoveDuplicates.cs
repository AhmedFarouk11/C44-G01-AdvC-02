using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_AdvC_02
{
    public class RemoveDuplicates
    {
        public RemoveDuplicates()
        {
        }

        public static int[] Remove(int[] arr) 
        {
            HashSet<int> uniqueSet = new HashSet<int>();
            foreach (int num in arr)
            {
                uniqueSet.Add(num);
            }
            int[] result = new int[uniqueSet.Count];
            uniqueSet.CopyTo(result);
            return result;
        }
    }
}

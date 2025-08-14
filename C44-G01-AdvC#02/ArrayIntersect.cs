using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_AdvC_02
{
    public class ArrayIntersect
    {
        public ArrayIntersect() { }
        public static int[] intersectin(int[] a, int[] b)
        {
            Dictionary<int , int> find = new Dictionary<int , int>();
            foreach (int num in a)
            {
                if (find.ContainsKey(num))
                    find[num]++;
                else
                    find[num] = 1;
            }

            List<int> result = new List<int>();

            
            foreach (int num in b)
            {
                if (find.ContainsKey(num) && find[num] > 0)
                {
                    result.Add(num);
                    find[num]--; 
                }
            }
            return result.ToArray();
        }
    }
}

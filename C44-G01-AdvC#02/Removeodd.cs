using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_AdvC_02
{
    public class Removeodd
    {
        public static void RemoveOddNumbers(ArrayList list)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if ((int)list[i] % 2 != 0) 
                {
                    list.RemoveAt(i);
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroductionClass
{
    internal class Building
    {
       public int floor;
       public int area;
       public string color;
       public int total_area()
        {
            return floor * area;
        }

    }
}

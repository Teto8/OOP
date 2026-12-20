using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroductionClass
{
    internal class Program
    {
        static void Main(string[] args)
        {

            /*int a;
            a = 5;
            Console.WriteLine("number is:" + a);*/

            Building house = new Building();
            house.floor = 2;
            house.area = 100;
            house.color = "red";

            Building office = new Building();
            office.floor = 3;
            office.area = 400;
            office.color = "blue";

            Console.WriteLine("the area of office:" + office.total_area());
            Console.WriteLine("the area of house:{0}", house.total_area());
            Console.ReadLine();
        }
    }
}

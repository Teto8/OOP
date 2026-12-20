using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code_Crafters_project2
{
    internal class TV: product
    {
        public int Size;
        public int ResponseTime;
        public bool Smart;

        public TV(string id, string model, string brand, double price, int size, int responsetime, bool smart)
            : base("TV", id, model, brand, price)
        {
            Size = size;
            ResponseTime = responsetime;
            Smart = smart;
        }
        public string Gettv()
        {
            return "Smart: " + Smart + "\n\n" +
                   "Size: " + Size + "\n\n" +
                   "Response Time: " + ResponseTime;
        }
    }
}

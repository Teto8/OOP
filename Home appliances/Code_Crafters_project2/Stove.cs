using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code_Crafters_project2
{
    internal class Stove:product
    {
        public int NumberOfHeaters;
        public bool Oven;
        public bool Gas;

        public Stove(string id, string model, string brand, double price, int numberOfHeaters, bool oven, bool gas)
            : base("Stove", id, model, brand, price)
        {
            NumberOfHeaters = numberOfHeaters;
            Oven = oven;
            Gas = gas;
        }
        public string Getstove()
        {
            return "Number of Heaters: " + NumberOfHeaters + "\n\n" +
                   "Oven: " + Oven + "\n\n" +
                   "Gas: " + Gas;
        }
    }
}

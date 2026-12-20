using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code_Crafters_project2
{
    internal class Fridge:product
    {
        public int Capacity;
        public int Electricity;
        public int Noise;

        public Fridge(string id, string model, string brand, double price, int capacity, int electricity, int noise) : base("Fridge", id, model, brand, price)
        {
            Capacity = capacity;
            Electricity = electricity;
            Noise = noise;
        }
        public string Getfridge()
        {
            return  "Capacity: " + Capacity +"\n\n" +
                   "Electricity: " + Electricity + "\n\n" +
                   "Noise: " + Noise;
        }
    }
}

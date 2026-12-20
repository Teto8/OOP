using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code_Crafters_project2
{
    internal class product
    {
        public string ProductType;   
        public string ID;
        public string Model;
        public string Brand;
        public double Price;

        public product(string productType, string id, string model, string brand, double price)
        {
            ProductType = productType;
            ID = id;
            Model = model;
            Brand = brand;
            Price = price;
        }
        public virtual string Getdata()
        {
            return "ID: " + ID + "\n\n" +
                   "Brand: " + Brand + "\n\n" +
                   "Model: " + Model + "\n\n" +
                   "Price: " + Price;
        }

    }
}

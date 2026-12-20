using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace randomcodegenerator
{
    internal class CodeGeneration
    {
        public string name;
        public string surname;
        public int age;
        public bool status;//true:married
        public bool gender;//true:boy
        public string code()
        {
            return
            name.Substring(0, 1).ToUpper()
            +surname.Substring(0, 2).ToUpper()
            +age.ToString()
            +(status ? "M" : "N")
            +(gender ? "B" : "G")
            +ThreeDigit().ToString();

        }
        private int ThreeDigit()
        {
            Random r = new Random();
            return r.Next(100, 999);

        }
    }
}

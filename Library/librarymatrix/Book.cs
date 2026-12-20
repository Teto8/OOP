using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace librarymatrix
{
    internal struct Book
    {
        public string name;
        /*public string Name
        {
            set { if (value != "") name = value; else name = "default";  }
            get { return name; }
        }*/
        public string code;
        public int page;
        public string author;
        public Type type;

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp10
{
    public class Book
    {
        // private int _numPages; 

        // //Property (get and set block)
        // public int NumPages
        // {
        //     get {return _numPages; }
        //     set {_numPages = value; }
        // }

        //Auto Implemented Property 
        //The complier will create a private field for you 
        public int NumPages { get; set;}
    }
}
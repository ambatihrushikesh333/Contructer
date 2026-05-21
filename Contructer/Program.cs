
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contructer
{
    class myclass
    {
        int a ;
        int b;
      public myclass()
        {
            a = 10;
            b = 20;
        }
        public void display(int a,int b)
        {
            this.a = a;
            this.b = b;
        }
        public void Add()
        {
            int c= a + b;
            Console.WriteLine("Addition is " + c);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj = new myclass();
            obj.Add();
             Console.ReadLine();
        }
    }
}

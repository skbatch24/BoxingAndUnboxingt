using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoxingAndUnboxingt
{
    /*
     * Boxing and Unboxing:
     * 
     * Boxing is a process of converting from value types to reference types.
     * ex:Converting from int to object.
     * 
     * Unboxing is process of converting from reference types to value types.
     * ex:Converting from object to int.
     * 
     * 
     */
    class myclass
    {
        public void Add()
        {
            int a, b, c;
            a = 10;
            b = 20;
            c = a + b;
            Console.WriteLine("sum is {0}", c);

        }
        public void Display()
        {
            Console.WriteLine("Hello world");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass ob=new myclass();
            ob.Add();
            ob.Display();
            ob.Add();
            ob.Display();
            Console.WriteLine("Welcome");
            ob.Add();
            ob.Display();

            int i = 100;
            object obj=(object)i;//boxing
            Console.WriteLine("obj value is " + obj);
            int j = (int)obj;//unboxing
            Console.WriteLine("value of j is" + j);
        }
    }
}

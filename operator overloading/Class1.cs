using operatoroverloading;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace operator_overloading
{
    internal class Class1
    {
        int a, b;


        public Class1(int a, int b)
        {
            this.a = a; this.b = b;
        }
        public static Class1 operator -(Class1 obj1, Class1 obj2)
        {
            Class1 obj = new Class1(obj1.a - obj2.a, obj1.b - obj2.b);
            return obj;

        }
        static void Main(string[] args)
        {

            //Class1 c1 = new Class1(10, 20);
            //Class1 c2 = new Class1(30, 40);
            //Class1 c3 = c1 - c2;
            //Console.WriteLine(c3.a + "" + c3.b);
            Program p1 = new Program(20, 10, 30, 40);
            Program p2 = new Program(30, 20, 10, 10);
            Program p3 = p1 + p2;
            Console.WriteLine(p1);
            Console.WriteLine(p2);
            Console.WriteLine(p3);
            //Console.ReadLine();

        }
    }
}

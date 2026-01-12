using System;
using System.Runtime.Serialization;
using System.Security.Cryptography;
namespace operatoroverloading;

 class Program
    
{
    int a, b, c, d;
    //public Program(int ab, int b, int c, int d)
    //{
    //    a = ab; this.b = b; this.c = c; this.d = d;

    //}

    public void name()
    {

    }

    public static Program operator +(Program obj1,Program obj2)
    {
        Program obj = new Program(obj1.a + obj2.a, obj1.b + obj2.b, obj1.c + obj2.c, obj1.d + obj2.d);
        return obj;
    }

        static void Main(string[] args)
{
        Program p1 = new Program(20, 10, 30, 40);
        Program p2= new Program(30, 20, 10, 10);
        Program p3 = p1 + p2;
        Console.WriteLine(p1);
        Console.WriteLine(p2);
        Console.WriteLine(p3); 

        //Console.ReadLine();

}
}


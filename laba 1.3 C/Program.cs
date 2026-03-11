using System;
using System.Security.Cryptography;
using classic;

namespace lab__1._2__C_
{
    internal class Program
    {
        static void Main()
        {
            Class1 R1 = new Class1();
            Class1 R2 = new Class1("ZADACHA");
            Class1 R3 = new Class1(c: "DONE");
            R2 = R2 / R3;
            R2.show();
            R1 = R1 + R2 + R3;
            R1.show();
        }
    }
}
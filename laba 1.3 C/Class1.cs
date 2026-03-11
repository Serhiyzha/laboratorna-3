using System;
namespace classic
{
    public class Class1
    {
        private string value;
        public void show()
        {
            Console.WriteLine(value);
        }
        public int length()
        {
            return value.Length;
        }
        public Class1(string c = "LABA")
        {
            this.value = c;
        }
        public Class1(Class1 c)
        {
            this.value = c.value;
        }
        public static Class1 operator +(Class1 a, Class1 b)
        {
            return new Class1(a.value + b.value);
        }
        public static Class1 operator /(Class1 a, Class1 b)
        {
            string res = "";
            for (int i = 0; i < a.value.Length; i++)
            {
                if (i % 2 == 0)
                    res += a.value[i];
            }
            return new Class1(res);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThePlanter
{
    public static class Math
    {

        public static string Random()
        {
            return new Random().NextDouble().ToString();
        }

        public static string Random(int from, int to)
        {
            return new Random().Next(from, to).ToString();
        }

        public static int GetTimer()
        {
            return new Random().Next(10000, 999999);
        }

    }
}

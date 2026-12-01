using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_2
{
    internal class Program
    {
        static bool IsTriangle(int a, int b, int c)
        {
            if (a + b > c && a + c > 0 && b + c > a)
            {
                return true;
            }
            return false;
        }
        static bool IsRightTriangle(int a, int b, int c)
        {

                if ( a*a + b*b == c*c || a*a + c*c == b*b || b*b + c*c == a*a ) return true;
            return false;
        }
        static void Main(string[] args)
        {
            int a, b, c;
            do
            {
                a = int.Parse(Console.ReadLine());
            } while (a < -100 && a > 100);
            do
            {
                b = int.Parse(Console.ReadLine());
            } while (b < -100 && b > 100);
            do
            {
                c = int.Parse(Console.ReadLine());
            } while (c < -100 && c > 100);
            if (IsTriangle(a, b, c))
            {
                if (IsRightTriangle(a, b, c))
                {
                    Console.WriteLine("Day la tam giac vuong");
                }
            }
        }
    }
}

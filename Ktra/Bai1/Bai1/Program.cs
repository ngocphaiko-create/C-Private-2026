using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 4, 7, 2, 9, 5, 7, 1, 8, 3, 6 };
            int n;
            n = int.Parse(Console.ReadLine());
            for(int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] == n)
                {
                    Console.WriteLine("So da ton tai trong mang");
                }
                else
                {
                    Console.WriteLine("So khong ton tai trong mang");
                }
            }
        }
    }
}

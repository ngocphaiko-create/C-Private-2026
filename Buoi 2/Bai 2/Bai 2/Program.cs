using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_2
{
    internal class Program
    {
        static int CalculateTotalDamage(int[] damages)
        {
            int total = 0;
            foreach (int damage in damages)
            {
                total += damage;
            }
            return total;
        }
        static void Main(string[] args)
        {
            int n;
            do
            {
                Console.Write("Nhap so luong don danh n (tu 1 den 100): ");
                n = int.Parse(Console.ReadLine());
            } while (n < 1 || n > 100);
            int[] damages = new int[n];
            for (int i = 0; i < n; i++)
            {
                do
                {
                    Console.Write("Nhap sat thương cho don " + (i+1) +  "tu 0 den 1000 :"  ) ;
                    damages[i] = int.Parse(Console.ReadLine());
                } while (damages[i] < 0 || damages[i] > 1000);
            }
            int totalDamage = CalculateTotalDamage(damages);
            int hitCount = 0;  
            int missCount = 0;  
            int maxDamage = 0;
            for (int i = 0; i < n; i++)
            {
                if (damages[i] > 0)
                {
                    hitCount++;
                }
                else
                {
                    missCount++;
                }
                if (damages[i] > maxDamage)
                {
                    maxDamage = damages[i];
                }
                
            }
            Console.WriteLine("Tong sat thuong: " + totalDamage);
            Console.WriteLine($"So don danh trung " + hitCount);
            Console.WriteLine($"So don danh truot: " + missCount);
            Console.WriteLine($"Sat thuong lon nhat:" + maxDamage);
        }
    }
}

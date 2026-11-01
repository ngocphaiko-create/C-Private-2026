using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_1
{
    class Program
    {
        static int CalculateDamage(int attack, int armor)
        {
            int damage = attack - armor; 
            if (damage < 0)
            {
                return 0;
            }
            return damage;
        }

        static int CalculateRemainingHp(int currentHp, int damage)
        {
            int hp = currentHp - damage; 
            if(hp < 0)
            {
                return 0;
            }
            return hp;
        }

        static void Main(string[] args)
        {
            int initialHp, armor, n;

            do
            {
                Console.Write("Nhap mau ban dau (tu 1 den 1.000): "); 
                initialHp = int.Parse(Console.ReadLine());
            } while (initialHp < 1 || initialHp > 1000); 

            do
            {
                Console.Write("Nhap giap (tu 0 den 100): ");
                armor = int.Parse(Console.ReadLine());
            } while (armor < 0 || armor > 100);

            do
            {
                Console.Write("Nhap n (tu 1 den 100): ");
                n = int.Parse(Console.ReadLine());
            } while (n < 1 || n > 100);

            int[] attack = new int[n];

           
            for (int i = 0; i < n; i++)
            {
                do
                {
                    Console.Write("Nhap chi so tan cong cho don " + (i + 1) + " (tu 0 den 1.000): ");
                    attack[i] = int.Parse(Console.ReadLine());
                } while (attack[i] < 0 || attack[i] > 1000);
            }

            int currentHp = initialHp;
            int step = 0;
            int totalhpLost = 0;
            int killing = 0;

         
            for (int i = 0; i < n; i++)
            {
                if (currentHp <= 0) break; 

                step++;
                int damage = CalculateDamage(attack[i], armor);

                int hpLostThisHit = damage;
                if (hpLostThisHit > currentHp) hpLostThisHit = currentHp;
                totalhpLost += hpLostThisHit;

                int newHp = CalculateRemainingHp(currentHp, damage);

                Console.WriteLine("Don: " + (i+1) + " Sat thuong: " + damage + " | HP " + newHp);

                if (newHp == 0 && killing == 0)
                {
                    killing = step;
                }

                currentHp = newHp;
            }
            if (currentHp > 0)
            {
                Console.WriteLine("Trang thai: Song sot");
            }
            else
            {
                Console.WriteLine("Trang thai: Da bi ha");
            }

            Console.WriteLine("So don da xu ly: " + step); 
            Console.WriteLine("Tong HP da mat: " + totalhpLost);

            if (killing != 0)
            {
                Console.WriteLine("Don ket lieu: " + killing);
            }
        }
    }
}
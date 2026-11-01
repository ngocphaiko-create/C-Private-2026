using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_3
{
    internal class Program
    {
        static int CalculateScore(int kills, int assists)
        {
            return (kills * 100) + (assists * 30);
        }
        static void Main(string[] args)
        {
            int player;    
            do
            {
                Console.Write("Nhap so luong nguoi choi n (tu 1 den 20): ");
                player = int.Parse(Console.ReadLine());
            } while (player < 1 || player > 20);
            string bestPlayerName = "";
            int maxScore = 0; 
            for (int i =0; i < player; i++)
            {
                Console.Write("Nhap ten nguoi choi: " + (i+1) + " ");
                string name = Console.ReadLine();
                int kill, assists;
                do
                {
                    Console.Write("Nhap so dich đa ha (kills tu 0 den 100): " );
                    kill = int.Parse(Console.ReadLine());
                } while (kill < 0 || kill > 100);
                do
                {
                    Console.Write("Nhap so lan ho tro (assists tu 0 den 100): " );
                    assists = int.Parse(Console.ReadLine());
                } while (assists < 0 || assists > 100);
                int score = CalculateScore(kill, assists);
                Console.WriteLine(name + ": " + score + " diem");
                if (score > maxScore)
                {
                    maxScore = score;
                    bestPlayerName = name;
                }

            }
            Console.WriteLine("Dan dau: " + bestPlayerName);
            Console.WriteLine("Diem cao nhat: " + maxScore );
        }
    }
}

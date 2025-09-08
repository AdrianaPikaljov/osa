using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace osa3
{
    internal class ArvuTöötlus
    {
        public int[] GenereeriRuudud(int min, int max)
        {
            Random rand = new Random();

            // Genereerime 2 juhuslikku täisarvu vahemikus -100, 100
            int N = rand.Next(-100, 101);
            int M = rand.Next(-100, 101);

            // Leia väiksem ja suurem
            int start = int.Min(N, M);
            int end = int.Max(N, M);

            int length = end - start + 1;
            int[] ruudud = new int[length];

            for (int i = 0; i < length; i++)
            {
                int value = start + i;
                ruudud[i] = value * value;
            }

            // Trüki tulemused koos algväärtusega
            for (int i = 0; i < length; i++)
            {
                int value = start + i;
                Console.WriteLine($"{value} → {ruudud[i]}");
            }

            return ruudud;
        }


    }
}


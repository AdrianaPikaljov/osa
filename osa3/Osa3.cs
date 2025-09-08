using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace osa3
{
    internal class Osa3
    
    {
        public static void Main(string[] args)
        {
            Random rnd = new Random();
            Console.OutputEncoding = Encoding.UTF8;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.DarkRed;

            //3. osa massiivid, list, kordused
            List<string> nimed = new List<string>();
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"{i + 1} nimi: ");
                nimed.Add(Console.ReadLine());
            }

            foreach (string nimi in nimed)
            {
                Console.WriteLine(nimi);
            }

            int[] arvud = new int[10];
            int j = 0;
            while (j < 10)
            {
                Console.WriteLine(j + 1);
                arvud[j] = rnd.Next(1, 101);
                j++;
            }
            foreach (int arv in arvud)
            {
                Console.WriteLine(arv);
            }

            List<Isik> isikud = new List<Isik>();
            j = 0;
            do
            {
                Console.WriteLine(j + 1);
                Isik isik = new Isik();
                Console.WriteLine("eesnimi: ");
                isik.eesnimi = Console.ReadLine();
                Console.WriteLine("perenimi: ");
                isik.perenimi = Console.ReadLine();

                isikud.Add(isik);

                j++;
            }
            while (j < 10);
            isikud.Sort((x, y) => x.eesnimi.CompareTo(y.eesnimi));
            Console.WriteLine($"kokku on {isikud.Count()} isikud");

            foreach (Isik isik in isikud)
            {
                isik.andmed();
            }
            Console.WriteLine($"kolmandal kohal on {isikud[2].eesnimi} isik");
        }
    }
}

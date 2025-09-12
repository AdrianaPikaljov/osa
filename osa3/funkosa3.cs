using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace osa3
{
    internal class funkosa3
    {
        public static string KuniMarksona(string marksona)
        {
            string fraas = "";
            do
            {
                Console.WriteLine("osta elevant ara");
                fraas = Console.ReadLine();
            } while (fraas.ToLower() != marksona.ToLower());
            return marksona;

        }
        
            public static bool ArvaArv()
        {
            Random rnd = new Random();
            int number = rnd.Next(1, 101);  // UHEST SAJANI ARVAME ARVU RANDOOOM
            int attempts = 5;

            for (int i = 1; i <= attempts; i++)
            {
                Console.Write($"Sisesta arv ({i}/{attempts}): ");
                bool parsed = int.TryParse(Console.ReadLine(), out int guess);

                if (!parsed)
                {
                    Console.WriteLine("Palun sisesta korrektne täisarv.");
                    i--; // EI LOE KATSEKS KUI SA KIRJUTAD TAHE VOI UJUVKOMAGA ARVE
                    continue;
                }

                if (guess < number)
                {
                    Console.WriteLine("Liiga väike");
                }
                else if (guess > number)
                {
                    Console.WriteLine("Liiga suur");
                }
                else
                {
                    Console.WriteLine("Õige!");
                    return true;  //OIGE GAME END or kusimus kas tahad veel
                }
            }

            Console.WriteLine($"Mäng läbi! Õige arv oli {number}.");
            return false;
        }
        public static int SuurimNeljarv(int[] arvud)
        {
            // KontROOOOLL ET ON 4 ARVU JA NEED ON 0-9
            foreach (int arv in arvud)
            {
                if (arv < 0 || arv > 9)
                {
                    Console.WriteLine("Viga: Arvud peavad olema vahemikus 0 kuni 9.");
                }
            }

            // SORTEERIME NEID KAHANEVAS JARJESTUSES
            Array.Sort(arvud);
            Array.Reverse(arvud);

            // KONSTRUEERIME SUURIMA NELJAKOHALISE ARVU
            int tulemus = 0;
            foreach (int arv in arvud)
            {
                tulemus = tulemus * 10 + arv;
            }

            return tulemus;


        }
        public static int[,] GenereeriKorrutustabel(int ridadeArv, int veergudeArv)
        {
            int[,] tabel = new int[ridadeArv, veergudeArv]; //loome dvyhmernyi massiv dlja veerud i ridad

            for (int i = 1; i <= ridadeArv; i++) // shag 1 i poka ne stanet kak ridade arv
            {
                for (int j = 1; j <= veergudeArv; j++) // toze samoe
                {
                    tabel[i - 1, j - 1] = i * j; //chto by nachat s null/ korrutame dlja korrutus tabel
                    Console.Write((i * j).ToString().PadLeft(4)); //probely s leva chto bylo ilus
                }
                Console.WriteLine();
            }

            return tabel;
        }

        public static int OtsiTulemus(int[,] tabel, int a, int b)
        {
            return tabel[a - 1, b - 1]; //s null alustada deb
        }

    }
}

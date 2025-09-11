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
                    return true;  //OIGE GAME END
                }
            }

            Console.WriteLine($"Mäng läbi! Õige arv oli {number}.");
            return false;
        }   
    }
}

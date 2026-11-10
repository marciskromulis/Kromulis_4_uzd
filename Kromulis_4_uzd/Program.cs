using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            int skaitlis = -1;
            int skaits = 0;
            int summa = 0;
            Console.WriteLine("ievadiet veselus skaitlus, bet 0 lai beigtu ");
            while (skaitlis != 0) 
            {
                Console.Write("ievadi skaitli ");
                 skaitlis = int.Parse(Console.ReadLine());
                if (skaitlis != 0) 
                {
                    skaits ++;
                    summa += skaitlis;
                }
                Console.WriteLine("Rezultāti");
                Console.WriteLine("Ievadīto skaitļu summa:" + summa);
                Console.WriteLine("ievadīto skaitļu summa " + summa);
            }
            }

        }
    }
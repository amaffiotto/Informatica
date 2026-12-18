using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace Esercizio01
{
    internal class Program
    {
        // Volatile = il primo che arriva alla risorsa la può utilizzare
        static volatile int buffer;
        static int nVolte = 100000;
        static SemaphoreSlim semaforo = new SemaphoreSlim(1);
        static void Main(string[] args)
        {
            Console.WriteLine("***************************************");
            Console.WriteLine("***    Esercizio 01  (Thread)       ***");
            Console.WriteLine("***************************************");
            //************
            //** Step 1 **
            //************
            /*
            buffer = 0;
            for (int i = 0; i < nVolte; i++)
            {
                buffer++;
            }
            for (int i = 0; i < nVolte; i++)
            {
                buffer--;
            }
            */


            //************
            //** Step 2 **
            //************

            /*
            for(int i = 1; i <= 100; i++)
                Test();
            */

            //************
            //** Step 3 **
            //************

            Test();

            Console.WriteLine("Buffer: " + buffer);
            Console.WriteLine("**  Fine  **");
            Console.WriteLine("\n\n\n\n\n\n\n\n");
        }

        private static void Sottrai()
        {
            for (int i = 0; i < nVolte; i++)
            {
                semaforo.Wait();
                buffer--;
                semaforo.Release();
                Console.WriteLine("Sottrai: " + buffer);

            }
            Console.WriteLine("Thread Sottrai Terminato");
        }

        private static void Somma()
        {
            for (int i = 0; i < nVolte; i++)
            {
                semaforo.Wait();
                buffer++;
                semaforo.Release();
                Console.WriteLine("Somma: " + buffer);

            }
            Console.WriteLine("Thread Somma Terminato");

        }
        private static void Test()
        {
            buffer = 0;
            Thread tSomma, tSottrai;

            // Creo i Thread
            tSomma = new Thread(Somma);
            tSottrai = new Thread(Sottrai);

            // Avvio i thread
            tSomma.Start();
            tSottrai.Start();

            // Aspetto che i thread terminino
            tSomma.Join();
            tSottrai.Join();

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MaffiottoVerifica
{
    internal class Program
    {
        static List<Articolo> elencoArticoli = new List<Articolo>();
        static void Main(string[] args)
        {
            // Reimpimento con i dati iniziali
            // Senza fare due classi diverse per scontati o normali se lo sconto è 0 verranno visualizzati come normali altrimenti come scontati
            Articolo a1 = new Articolo("AB123", 50, 0);
            Articolo a2 = new Articolo("CD456", 80, 25);
            Articolo a3 = new Articolo("EF789", 30, 10);
            Articolo a4 = new Articolo("ab12", 30, 10);
            elencoArticoli.Add(a1);
            elencoArticoli.Add(a2);
            elencoArticoli.Add(a3);
            elencoArticoli.Add(a4);

            int scelta;
            do
            {
                scelta = VisualizzaMenu();
                switch (scelta)
                {
                    case 1:
                        Console.WriteLine("Inserire il codice dell'articolo da visualizzare");
                        string cod = Console.ReadLine();
                        VisualizzaArticolo(cod);
                        break;
                    case 2:
                        AggiungiArticolo();
                        break;
                    case 3:
                        VisualizzaElenco();
                        break;
                }
            } while (scelta != 0);
        }

        private static void VisualizzaElenco()
        {
            // Funziona già cosi perché è stato definito il .CompareTo()
            elencoArticoli.Sort();
            bool errore = false;
            foreach(var art in elencoArticoli)
            {
                string regex = @"[A-Z]{2}[0-9]{3}";
                if (Regex.IsMatch(art.Codice, regex))
                {
                    Console.WriteLine(art.ToString());
                }
                else
                {
                    errore = true;
                }
            }
                if (errore)
                {
                    Console.WriteLine("Alcuni Articoli NON sono stati visualizzati perché la loro regex NON è valida !!!");
                }
        }

        private static void VisualizzaArticolo(string cod)
        {
            Articolo art = elencoArticoli.Find(a => a.Codice == cod);
            if(art == null)
            {
                Console.WriteLine("Articolo NON trovato");
            }
            else
            {
                Console.WriteLine(art.ToString());
            }
        }

        private static void AggiungiArticolo()
        {
            Console.WriteLine("Inserire il codice del prodotto da aggiungere");
            string codice = Console.ReadLine();
            double prezzo;
            uint sconto;
            string regex = @"[A-Z]{2}[0-9]{3}";
            Articolo art = elencoArticoli.Find(a => a.Codice == codice);
            if(art == null)
            {
                if (Regex.IsMatch(codice, regex))
                {
                    Console.WriteLine("Inserire Il prezzo");
                    prezzo = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Inserire lo sconto (0 se il prodotto NON è scontato)");
                    sconto = Convert.ToUInt32(Console.ReadLine());
                    elencoArticoli.Add(new Articolo(codice, prezzo, sconto));
                }
                else
                {
                    Console.WriteLine("Il codice NON rispetta la RegEx");
                }
            }
            else
            {
                Console.WriteLine("Il codice è GIA presente nell elenco !!!");
            }
        }

        private static int VisualizzaMenu()
        {
            int scelta;
            Console.WriteLine("1) Visualizza Articolo in base al codice");
            Console.WriteLine("2) Aggiungi Articolo");
            Console.WriteLine("3) Visualizza Elenco Articoli in ordine crescente");
            Console.WriteLine("0) Esci");
            scelta = Convert.ToInt32(Console.ReadLine());
            return scelta;
        }
    }
}

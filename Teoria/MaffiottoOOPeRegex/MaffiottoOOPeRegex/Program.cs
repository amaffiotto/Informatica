using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace MaffiottoOOPeRegex
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ES 2
            List<Materiale> materiali = new List<Materiale>();
            Libro l1 = new Libro("La Chimera", "Vassalli, Roberto");
            Libro l2 = new Libro("Sparta e Atene", "Cantarella, Eva");
            Rivista r1 = new Rivista("Dylan Dog", 12);
            Rivista r2 = new Rivista("Tempo", 12);
            DVD d1 = new DVD("Tom Pearl", 120);

            materiali.Add(l1);
            materiali.Add(l2);
            materiali.Add(r1);
            materiali.Add(r2);
            materiali.Add(d1);

            foreach (var item in materiali)
            {
                Console.WriteLine(item.Descrivi());
            }

            // ES 3
            Queue<string> listaDiAttesa = new Queue<string>();
            listaDiAttesa.Enqueue("Marco");
            listaDiAttesa.Enqueue("Andrea");
            Console.WriteLine($"Prossimo in coda: {listaDiAttesa.Peek()}");
            Console.WriteLine($"Prestito fatto, {listaDiAttesa.Dequeue()} Rimosso dalla lista di attesa");

            // ES 4

            Dictionary<string, Materiale> dizionarioMateriali = new Dictionary<string, Materiale>();
            RiempiDizionarioConLista(dizionarioMateriali, materiali);
            Console.WriteLine("Inserisci un codice da cercare nel dictonary: ");
            string codiceToSearch = Console.ReadLine();
            Materiale matTrovato = TrovaDescrizione(codiceToSearch, dizionarioMateriali);
            if(matTrovato != null)
            {
                Console.WriteLine($"Descrizione materiale trovato: {matTrovato.Descrivi()}");
            }
            else
            {
                Console.WriteLine("Materiale NON trovato!!!");
            }

            Console.WriteLine($"Codice '{codiceToSearch}' valido: {ValidaCodice(codiceToSearch)}");
            Console.WriteLine($"Codice '{l1.Codice}' valido: {ValidaCodice(l1.Codice)}");

            Console.WriteLine("Inserisci una parola chiave per cercare nel titolo: ");
            string parolaChiave = Console.ReadLine();
            List<Materiale> materialiTrovati = CercaPerTitolo(materiali, parolaChiave);
            if (materialiTrovati.Count > 0)
            {
                foreach (var item in materialiTrovati)
                {
                    Console.WriteLine($"Materiale trovato per titolo: {item.Descrivi()}");
                }
            }
            else
            {
                Console.WriteLine("Nessun materiale trovato con questa parola chiave.");
            }

            Console.WriteLine("Inserisci il nome dell'autore (formato Cognome, Nome): ");
            string autoreInput = Console.ReadLine();
            Console.WriteLine($"Autore '{autoreInput}' valido: {ValidaAutore(autoreInput)}");

            Stack<string> cronologiaAzioni = new Stack<string>();
            cronologiaAzioni.Push("Prestito effettuato");
            cronologiaAzioni.Push("Materiale restituito");
            cronologiaAzioni.Push("Ricerca materiale eseguita");

            EseguiUndo(cronologiaAzioni);
            EseguiUndo(cronologiaAzioni);
        }

        private static Materiale TrovaDescrizione(string codice, Dictionary<string, Materiale> dizionario)
        {
            dizionario.TryGetValue(codice, out var material);
            return material;
        }

        private static void RiempiDizionarioConLista(Dictionary<string, Materiale> dizionario,List<Materiale> lista)
        {
            foreach (var mat in lista)
            {
                dizionario.Add(mat.Codice, mat);
            }
        }
        private static bool ValidaCodice(string codice)
        {
            return Regex.IsMatch(codice, @"^[A-Z]{2}[0-9]{3,5}$");
        }

        private static List<Materiale> CercaPerTitolo(List<Materiale> lista, string parolaChiave)
        {
            List<Materiale> risultati = new List<Materiale>();
            foreach (var mat in lista)
            {
                if (Regex.IsMatch(mat.Titolo, parolaChiave, RegexOptions.IgnoreCase))
                {
                    risultati.Add(mat);
                }
            }
            return risultati;
        }

        private static bool ValidaAutore(string autore)
        {
            return Regex.IsMatch(autore, @"^[A-Z][a-z]+, [A-Z][a-z]+$");
        }

        private static void EseguiUndo(Stack<string> cronologia)
        {
            if (cronologia.Count > 0)
            {
                string ultimaAzione = cronologia.Pop();
                Console.WriteLine($"Undo - Ultima azione eseguita e rimossa: {ultimaAzione}");
            }
            else
            {
                Console.WriteLine("Nessuna azione presente nella cronologia.");
            }
        }
    }
}

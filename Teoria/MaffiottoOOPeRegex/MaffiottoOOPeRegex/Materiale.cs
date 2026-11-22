using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaffiottoOOPeRegex
{
    public class Materiale
    {
        private static Random random = new Random();
        private static List<string> codiciGenerati = new List<string>();

        private string titolo;
        private string codice;

        public Materiale(string titolo)
        {
            this.titolo = titolo;
            this.codice = GeneraCodiceRandom();
        }

        internal string GeneraCodiceRandom()
        {
            string codice = "";
            do
            {
                codice = "";
                for(int i = 0; i < 2; i++)
                {
                    char randomLetter = (char)('A' + random.Next(0, 26));
                    codice += randomLetter;
                }
                int nNumCodice = random.Next(3, 6);
                for(int i = 0; i < nNumCodice; i++)
                {
                    int randomNumber = random.Next(0, 10);
                    codice += randomNumber.ToString();
                }
            } while (codiciGenerati.Contains(codice));
            codiciGenerati.Add(codice);
            return codice;
        }

        public virtual string Descrivi()
        {
            return $"Titolo: {this.Titolo}; Codice: {this.Codice}";
        }

        public string Titolo { get => titolo; set => titolo = value; }
        public string Codice { get => codice; set => codice = value; }
    }
}

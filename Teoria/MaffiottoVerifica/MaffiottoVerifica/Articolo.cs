using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace MaffiottoVerifica
{
    internal class Articolo : IComparable<Articolo>
    {
        private string codice;
        private double prezzo;
        private uint sconto;

        public Articolo(string codice, double prezzo, uint sconto)
        {
            Codice = codice;
            Prezzo = prezzo;
            Sconto = sconto;
        }

        public string Codice { get => codice; set => codice = value; }
        public double Prezzo { get => prezzo; set => prezzo = value; }
        public uint Sconto { get => sconto; set => sconto = value; }

        public int CompareTo(Articolo other)
        {
            if(other == null)
            { 
                return 1; 
            }
            else if(other == this)
            {
                return 0;
            }
            else if (other.prezzo >= this.prezzo)
            {
                return -1;
            }
            else
            {
                return 1;
            }
        }

        public override string ToString()
        {
            string scontato;
            string scontoVis;
            if (this.sconto == 0)
            {
                scontato = "Normale";
                scontoVis = "---";
                return $"{scontato} | {this.codice} | {this.prezzo} | {scontoVis}";
            }
            else
            {
                scontato = "Scontato";
                scontoVis = $"{this.sconto}";
                return $"{scontato} | {this.codice} | {this.prezzo} | {scontoVis}% | Prezzo Finale: {this.prezzo - this.prezzo * (this.sconto / 100)}";
            }
        }
    }
}

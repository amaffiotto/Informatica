using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaffiottoOOPeRegex
{
    internal class DVD : Materiale
    {
        private double durata;

        public DVD(string titolo, double dur) : base(titolo)
        {
            this.DurataMinuti = dur;
        }

        public override string Descrivi()
        {
            return $"{base.Descrivi()}; Durata: {this.durata} minuti";
        }
        public double DurataMinuti { get => durata; set => durata = value; }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaffiottoAbbigliamento
{
    public class clsBorse : clsIndumento
    {
        private string tipologia; //tracolla, zainetto, marsupio, pochette
        private string taglia; //PICCOLA, MEDIA, GRANDE
        private string stagione; //invernale, estiva

        public clsBorse() : base()
        {
            Tipologia = "";
            Taglia = "";
            Stagione = "";
        }
        public clsBorse(string m, double p, string c, string mat, string g, string tip, string tag, string stag) : base(m, p, c, mat, g)
        {
            Tipologia = tip;
            Taglia = tag;
            Stagione = stag;
        }

        public string Tipologia { get => tipologia; set => tipologia = value; }
        public string Taglia { get => taglia; set => taglia = value; }
        public string Stagione { get => stagione; set => stagione = value; }

        public override string IndToString()
        {
            return $"{base.IndToString()};{Tipologia};{Taglia};{Stagione}";
        }

        public static List<clsBorse> CaricaDaFile(string path)
        {
            List<clsBorse> lista = new List<clsBorse>();
            if (!File.Exists(path)) return lista;
            using (StreamReader sr = new StreamReader(path, Encoding.UTF8))
            {
                string riga;
                while ((riga = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(riga)) continue;
                    string[] campi = riga.Split(';');
                    if (campi.Length == 8)
                    {
                        lista.Add(new clsBorse(campi[0], Convert.ToDouble(campi[1]), campi[2], campi[3], campi[4], campi[5], campi[6], campi[7]));
                    }
                }
            }
            return lista;
        }
    }
}

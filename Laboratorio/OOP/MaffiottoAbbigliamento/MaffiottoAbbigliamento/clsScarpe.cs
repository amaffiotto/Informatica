using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaffiottoAbbigliamento
{
    public class clsScarpe : clsIndumento
    {
        private string tipologia; //sandali, da ginnastica, mocassini, stivali, ciabatte
        private uint taglia; // 18....50
        private string apertura; //lacci, velcro, zip, aperte
        private string suola; //cuoio, gomma, plastica, legno

        public clsScarpe() : base()
        {
            Tipologia = "";
            Taglia = 0;
            Apertura = "";
            Suola = "";
        }
        public clsScarpe(string m, double p, string c, string mat, string g, string tip, uint tag, string ap, string s) : base(m, p, c, mat, g)
        {
            Tipologia = tip;
            Taglia = tag;
            Apertura = ap;
            Suola = s;
        }

        public string Tipologia { get => tipologia; set => tipologia = value; }
        public uint Taglia { get => taglia; set => taglia = value; }
        public string Apertura { get => apertura; set => apertura = value; }
        public string Suola { get => suola; set => suola = value; }

        public override string IndToString()
        {
            return $"{base.IndToString()};{Tipologia};{Taglia};{Apertura};{Suola}";
        }

        public static List<clsScarpe> CaricaDaFile(string path)
        {
            List<clsScarpe> lista = new List<clsScarpe>();
            if (!File.Exists(path)) return lista;
            using (StreamReader sr = new StreamReader(path, Encoding.UTF8))
            {
                string riga;
                while ((riga = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(riga)) continue;
                    string[] campi = riga.Split(';');
                    if (campi.Length == 9)
                    {
                        lista.Add(new clsScarpe(campi[0], Convert.ToDouble(campi[1]), campi[2], campi[3], campi[4], campi[5], Convert.ToUInt32(campi[6]), campi[7], campi[8]));
                    }
                }
            }
            return lista;
        }
    }
}

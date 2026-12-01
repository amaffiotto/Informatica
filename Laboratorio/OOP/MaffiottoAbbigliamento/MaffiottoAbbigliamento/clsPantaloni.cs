
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaffiottoAbbigliamento
{
    public class clsPantaloni : clsIndumento
    {
        private string tipo; // JEANS, felpati, leggings, classici
        private uint taglia; // 44, 46, 48, 50, 52, 54, 56, 58, 60
        private string lunghezza; // lunghi, corti, pinocchietti
        private string vestibilità; // slim skinny

        public clsPantaloni() : base()
        {
            Tipo = "";
            Taglia = 0;
            Lunghezza = "";
            Vestibilità = "";
        }
        public clsPantaloni(string m, double p, string c, string mat, string g, string tip, uint tag, string lun, string ves) : base(m, p, c, mat, g)
        {
            Tipo = tip;
            Taglia = tag;
            Lunghezza = lun;
            Vestibilità = ves;
        }

        public string Tipo { get => tipo; set => tipo = value; }
        public uint Taglia { get => taglia; set => taglia = value; }
        public string Lunghezza { get => lunghezza; set => lunghezza = value; }
        public string Vestibilità { get => vestibilità; set => vestibilità = value; }

        public override string IndToString()
        {
            return $"{base.IndToString()};{Tipo};{Taglia};{Lunghezza};{Vestibilità}";
        }

        public static List<clsPantaloni> CaricaDaFile(string path)
        {
            List<clsPantaloni> lista = new List<clsPantaloni>();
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
                        lista.Add(new clsPantaloni(campi[0], Convert.ToDouble(campi[1]), campi[2], campi[3], campi[4], campi[5], Convert.ToUInt32(campi[6]), campi[7], campi[8]));
                    }
                }
            }
            return lista;
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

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

        public static void LoadToDGV(ref DataGridView dgv, List<clsScarpe> lista)
        {
            dgv.DataSource = null;
            dgv.DataSource = lista;
        }

        public static void SalvaSuFile(string path, List<clsScarpe> lista)
        {
            using (StreamWriter sw = new StreamWriter(path))
            {
                foreach (clsScarpe s in lista)
                {
                    sw.WriteLine(s.IndToString());
                }
            }
        }

        public static List<clsScarpe> CaricaDaFile(string path)
        {
            List<clsScarpe> lista = new List<clsScarpe>();
            if (File.Exists(path))
            {
                using (StreamReader sr = new StreamReader(path))
                {
                    while (!sr.EndOfStream)
                    {
                        string riga = sr.ReadLine();
                        string[] dati = riga.Split(';');
                        if (dati.Length == 9)
                        {
                            clsScarpe s = new clsScarpe(
                                dati[0],
                                Convert.ToDouble(dati[1]),
                                dati[2],
                                dati[3],
                                dati[4],
                                dati[5],
                                Convert.ToUInt32(dati[6]),
                                dati[7],
                                dati[8]
                            );
                            lista.Add(s);
                        }
                    }
                }
            }
            return lista;
        }

        public static void EsportaXml(string path, List<clsScarpe> lista)
        {
            XmlSerializer ser = new XmlSerializer(typeof(List<clsScarpe>));
            using (StreamWriter sw = new StreamWriter(path))
            {
                ser.Serialize(sw, lista);
            }
        }
    }
}

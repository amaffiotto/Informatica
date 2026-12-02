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
    public class clsGiacche : clsIndumento
    {
        private string tipologia; // impermeabile, piumino, giacca, kway, giubbotto, cappotto
        private string taglia; // XS/S/M/L/XL/XXL/XXXL
        private string stagione; // invernale, estivo, primaverile

        public clsGiacche() : base()
        {
            Tipologia = "";
            Taglia = "";
            Stagione = "";
        }
        public clsGiacche(string m, double p, string c, string mat, string g, string tip, string tag, string stag) : base(m, p, c, mat, g)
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

        public static void LoadToDGV(ref DataGridView dgv, List<clsGiacche> lista)
        {
            dgv.DataSource = null;
            dgv.DataSource = lista;
        }

        public static void SalvaSuFile(string path, List<clsGiacche> lista)
        {
            using (StreamWriter sw = new StreamWriter(path))
            {
                foreach (clsGiacche g in lista)
                {
                    sw.WriteLine(g.IndToString());
                }
            }
        }

        public static List<clsGiacche> CaricaDaFile(string path)
        {
            List<clsGiacche> lista = new List<clsGiacche>();
            if (File.Exists(path))
            {
                using (StreamReader sr = new StreamReader(path))
                {
                    while (!sr.EndOfStream)
                    {
                        string riga = sr.ReadLine();
                        string[] dati = riga.Split(';');
                        if (dati.Length == 8)
                        {
                            clsGiacche g = new clsGiacche(
                                dati[0],
                                Convert.ToDouble(dati[1]),
                                dati[2],
                                dati[3],
                                dati[4],
                                dati[5],
                                dati[6],
                                dati[7]
                            );
                            lista.Add(g);
                        }
                    }
                }
            }
            return lista;
        }

        public static void EsportaXml(string path, List<clsGiacche> lista)
        {
            XmlSerializer ser = new XmlSerializer(typeof(List<clsGiacche>));
            using (StreamWriter sw = new StreamWriter(path))
            {
                ser.Serialize(sw, lista);
            }
        }
    }
}

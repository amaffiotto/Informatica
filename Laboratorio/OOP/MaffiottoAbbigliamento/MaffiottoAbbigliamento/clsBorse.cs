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

        public static void LoadToDGV(ref DataGridView dgv, List<clsBorse> lista)
        {
            dgv.DataSource = null;
            dgv.DataSource = lista;
        }

        public static void SalvaSuFile(string path, List<clsBorse> lista)
        {
            using (StreamWriter sw = new StreamWriter(path))
            {
                foreach (clsBorse b in lista)
                {
                    sw.WriteLine(b.IndToString());
                }
            }
        }

        public static List<clsBorse> CaricaDaFile(string path)
        {
            List<clsBorse> lista = new List<clsBorse>();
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
                            clsBorse b = new clsBorse(
                                dati[0],
                                Convert.ToDouble(dati[1]),
                                dati[2],
                                dati[3],
                                dati[4],
                                dati[5],
                                dati[6],
                                dati[7]
                            );
                            lista.Add(b);
                        }
                    }
                }
            }
            return lista;
        }

        public static void EsportaXml(string path, List<clsBorse> lista)
        {
            XmlSerializer ser = new XmlSerializer(typeof(List<clsBorse>));
            using (StreamWriter sw = new StreamWriter(path))
            {
                ser.Serialize(sw, lista);
            }
        }
    }
}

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

        public static void LoadToDGV(ref DataGridView dgv, List<clsPantaloni> lista)
        {
            dgv.DataSource = null;
            dgv.DataSource = lista;
        }

        public static void SalvaSuFile(string path, List<clsPantaloni> lista)
        {
            using (StreamWriter sw = new StreamWriter(path))
            {
                foreach (clsPantaloni p in lista)
                {
                    sw.WriteLine(p.IndToString());
                }
            }
        }

        public static List<clsPantaloni> CaricaDaFile(string path)
        {
            List<clsPantaloni> lista = new List<clsPantaloni>();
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
                            clsPantaloni p = new clsPantaloni(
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
                            lista.Add(p);
                        }
                    }
                }
            }
            return lista;
        }

        public static void EsportaXml(string path, List<clsPantaloni> lista)
        {
            XmlSerializer ser = new XmlSerializer(typeof(List<clsPantaloni>));
            using (StreamWriter sw = new StreamWriter(path))
            {
                ser.Serialize(sw, lista);
            }
        }
    }
}

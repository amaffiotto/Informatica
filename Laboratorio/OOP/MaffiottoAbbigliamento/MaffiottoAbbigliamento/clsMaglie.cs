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
    public class clsMaglie : clsIndumento
    {
        private string tipo;
        private string taglia; // XS/S/M/L/XL/XXL/XXXL
        private string manica; // CORTA/LUNGA/MEZZAMANICA/SMANICATA
        private string apertura; //Zip, bottoni, velcro, senza

        public clsMaglie() : base()
        {
            Tipo = "";
            Taglia = "";
            Manica = "";
            Apertura = "";
        }
        public clsMaglie(string m, double p, string c, string mat, string g, string tip, string tag, string man, string ap) : base(m, p, c, mat, g)
        {
            Tipo = tip;
            Taglia = tag;
            Manica = man;
            Apertura = ap;
        }

        public string Tipo { get => tipo; set => tipo = value; }
        public string Taglia { get => taglia; set => taglia = value; }
        public string Manica { get => manica; set => manica = value; }
        public string Apertura { get => apertura; set => apertura = value; }

        public override string IndToString()
        {
            return $"{base.IndToString()};{Tipo};{Taglia};{Manica};{Apertura}";
        }

        public static void LoadToDGV(ref DataGridView dgv, List<clsMaglie> lista)
        {
            dgv.DataSource = null;
            dgv.DataSource = lista;
        }

        public static void SalvaSuFile(string path, List<clsMaglie> lista)
        {
            using (StreamWriter sw = new StreamWriter(path))
            {
                foreach (clsMaglie m in lista)
                {
                    sw.WriteLine(m.IndToString());
                }
            }
        }

        public static List<clsMaglie> CaricaDaFile(string path)
        {
            List<clsMaglie> lista = new List<clsMaglie>();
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
                            clsMaglie m = new clsMaglie(
                                dati[0],
                                Convert.ToDouble(dati[1]),
                                dati[2],
                                dati[3],
                                dati[4],
                                dati[5],
                                dati[6],
                                dati[7],
                                dati[8]
                            );
                            lista.Add(m);
                        }
                    }
                }
            }
            return lista;
        }

        public static void EsportaXml(string path, List<clsMaglie> lista)
        {
            XmlSerializer ser = new XmlSerializer(typeof(List<clsMaglie>));
            using (StreamWriter sw = new StreamWriter(path))
            {
                ser.Serialize(sw, lista);
            }
        }
    }
}

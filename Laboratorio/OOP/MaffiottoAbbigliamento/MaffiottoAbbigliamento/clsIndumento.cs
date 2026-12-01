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
    public class clsIndumento : clsAstratta
    {
        private string marca;
        private double prezzo;
        private string colore;
        private string materiale;
        private string genere; // UOMO/DONNA/BAMBINO/BAMBINA

        public clsIndumento()
        {
            Marca = "";
            Prezzo = 0;
            Colore = "";
            Materiale = "";
            Genere = "";
        }
        public clsIndumento(string m, double p, string c, string mat, string g)
        {
            Marca = m;
            Prezzo = p;
            Colore = c;
            Materiale = mat;
            Genere = g;
        }

        public string Marca { get => marca; set => marca = value; }
        public double Prezzo { get => prezzo; set => prezzo = value; }
        public string Colore { get => colore; set => colore = value; }
        public string Materiale { get => materiale; set => materiale = value; }
        public string Genere { get => genere; set => genere = value; }

        public override string IndToString()
        {
            return $"{Marca};{Prezzo};{Colore};{Materiale};{Genere}";
        }

        public static void LoadToDGV(ref DataGridView dgv, object lista)
        {
            dgv.DataSource = null;
            dgv.DataSource = lista;
        }

        public static void SalvaSuFile<T>(string path, List<T> lista) where T : clsIndumento
        {
            using (StreamWriter sw = new StreamWriter(path, false, Encoding.UTF8))
            {
                foreach (T item in lista)
                {
                    sw.WriteLine(item.IndToString());
                }
            }
        }

        public static void EsportaXml<T>(string path, List<T> lista) where T : clsIndumento
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<T>));
            using (StreamWriter sw = new StreamWriter(path, false, Encoding.UTF8))
            {
                serializer.Serialize(sw, lista);
            }
        }
    }
}

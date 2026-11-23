using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Xceed.Document.NET;
using Xceed.Words.NET;

namespace Esercizio01
{
    public partial class Form1 : Form
    {
        string nomeWord = "NuovoDocumento.docx";
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCreaDocx_Click(object sender, EventArgs e)
        {

            using(DocX document = DocX.Create(nomeWord))
            {
                document.InsertParagraph("Esempio Documento WORD")
                    .FontSize(20)
                    .Bold()
                    .Color(Xceed.Drawing.Color.Blue)
                    .Alignment = Alignment.center;

                document.InsertParagraph("QUESTO è UN PO ILLEGALE IO GIRUO CHE NON AVEVO IL TELEFONO QUESTO è UN PO ILLEGALE IO GIRUO CHE NON AVEVO IL TELEFONO QUESTO è UN PO ILLEGALE IO GIRUO CHE NON AVEVO IL TELEFONO QUESTO è UN PO ILLEGALE IO GIRUO CHE NON AVEVO IL TELEFONO QUESTO è UN PO ILLEGALE IO GIRUO CHE NON AVEVO IL TELEFONO QUESTO è UN PO ILLEGALE IO GIRUO CHE NON AVEVO IL TELEFONO QUESTO è UN PO ILLEGALE IO GIRUO CHE NON AVEVO IL TELEFONO QUESTO è UN PO ILLEGALE IO GIRUO CHE NON AVEVO IL TELEFONO QUESTO è UN PO ILLEGALE IO GIRUO CHE NON AVEVO IL TELEFONO QUESTO è UN PO ILLEGALE IO GIRUO CHE NON AVEVO IL TELEFONO")
                    .FontSize(14)
                    .Italic()
                    .SpacingAfter(20)
                    .Color(Xceed.Drawing.Color.Black)
                    .Alignment = Alignment.left;

                document.Save();

                Process.Start(nomeWord);
            }
        }

        private void btnLeggiDocX_Click(object sender, EventArgs e)
        {
            lstDatiDocx.Items.Clear();
            using (DocX document = DocX.Load(nomeWord))
            {
                foreach (var paragrafo in document.Paragraphs)
                {
                    lstDatiDocx.Items.Add($"Paragrafo trovato: {paragrafo.Text}");
                }
            }
        }
    }
}

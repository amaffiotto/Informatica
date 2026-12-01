using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MaffiottoAbbigliamento
{
    public partial class Form1 : Form
    {
        List<clsMaglie> maglie = new List<clsMaglie>();
        List<clsPantaloni> pantaloni = new List<clsPantaloni>();
        List<clsBorse> borse = new List<clsBorse>();
        List<clsScarpe> scarpe = new List<clsScarpe>();
        List<clsGiacche> giacche = new List<clsGiacche>();

        string pathMaglie;
        string pathPantaloni;
        string pathScarpe;
        string pathGiacche;
        string pathBorse;

        public Form1()
        {
            InitializeComponent();
            pathMaglie = Path.Combine(Application.StartupPath, "maglie.txt");
            pathPantaloni = Path.Combine(Application.StartupPath, "pantaloni.txt");
            pathScarpe = Path.Combine(Application.StartupPath, "scarpe.txt");
            pathGiacche = Path.Combine(Application.StartupPath, "giacche.txt");
            pathBorse = Path.Combine(Application.StartupPath, "borse.txt");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            maglie = clsMaglie.CaricaDaFile(pathMaglie);
            pantaloni = clsPantaloni.CaricaDaFile(pathPantaloni);
            scarpe = clsScarpe.CaricaDaFile(pathScarpe);
            giacche = clsGiacche.CaricaDaFile(pathGiacche);
            borse = clsBorse.CaricaDaFile(pathBorse);

            clsIndumento.LoadToDGV(ref dgvMaglie, maglie);
            clsIndumento.LoadToDGV(ref dgvPantaloni, pantaloni);
            clsIndumento.LoadToDGV(ref dgvScarpe, scarpe);
            clsIndumento.LoadToDGV(ref dgvGiacche, giacche);
            clsIndumento.LoadToDGV(ref dgvBorse, borse);
        }

        private bool ValidaCampi(TextBox[] texts, ComboBox[] combos)
        {
            foreach (TextBox txt in texts)
            {
                if (string.IsNullOrWhiteSpace(txt.Text))
                {
                    MessageBox.Show("Compila tutti i campi prima di procedere.");
                    return false;
                }
                if (txt.Text.Contains(";"))
                {
                    MessageBox.Show("Il carattere ';' non è consentito nei campi di testo.");
                    return false;
                }
            }
            foreach (ComboBox cmb in combos)
            {
                if (cmb.SelectedIndex == -1)
                {
                    MessageBox.Show("Seleziona un valore in tutti i menu a tendina.");
                    return false;
                }
            }
            return true;
        }

        private void EsportaXmlDialog<T>(List<T> lista, string nomeDefault) where T : clsIndumento
        {
            if (lista.Count == 0)
            {
                MessageBox.Show("Nessun elemento da esportare.");
                return;
            }
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "File XML (*.xml)|*.xml";
                sfd.FileName = nomeDefault;
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    clsIndumento.EsportaXml(sfd.FileName, lista);
                    MessageBox.Show("Esportazione XML completata.");
                }
            }
        }

        private void PulisciMaglie()
        {
            txtMaglieMarca.Clear();
            nudMagliePrezzo.Value = 0;
            txtMaglieColore.Clear();
            txtMaglieMateriale.Clear();
            cmbMaglieGenere.SelectedIndex = -1;
            cmbMaglieTipo.SelectedIndex = -1;
            cmbMaglieTaglia.SelectedIndex = -1;
            cmbMaglieManica.SelectedIndex = -1;
            cmbMaglieApertura.SelectedIndex = -1;
            nudMaglieIndice.Value = 0;
        }

        private void btnMaglieAggiungi_Click(object sender, EventArgs e)
        {
            if (!ValidaCampi(
                new TextBox[] { txtMaglieMarca, txtMaglieColore, txtMaglieMateriale },
                new ComboBox[] { cmbMaglieGenere, cmbMaglieTipo, cmbMaglieTaglia, cmbMaglieManica, cmbMaglieApertura }))
                return;

            clsMaglie m = new clsMaglie(
                txtMaglieMarca.Text.Trim(),
                Convert.ToDouble(nudMagliePrezzo.Value),
                txtMaglieColore.Text.Trim(),
                txtMaglieMateriale.Text.Trim(),
                cmbMaglieGenere.Text,
                cmbMaglieTipo.Text,
                cmbMaglieTaglia.Text,
                cmbMaglieManica.Text,
                cmbMaglieApertura.Text);

            maglie.Add(m);
            clsIndumento.LoadToDGV(ref dgvMaglie, maglie);
            clsIndumento.SalvaSuFile(pathMaglie, maglie);
            PulisciMaglie();
        }

        private void btnMaglieModifica_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudMaglieIndice.Value);
            if (index < 0 || index >= maglie.Count)
            {
                MessageBox.Show("Indice non valido.");
                return;
            }
            if (!ValidaCampi(
                new TextBox[] { txtMaglieMarca, txtMaglieColore, txtMaglieMateriale },
                new ComboBox[] { cmbMaglieGenere, cmbMaglieTipo, cmbMaglieTaglia, cmbMaglieManica, cmbMaglieApertura }))
                return;

            maglie[index] = new clsMaglie(
                txtMaglieMarca.Text.Trim(),
                Convert.ToDouble(nudMagliePrezzo.Value),
                txtMaglieColore.Text.Trim(),
                txtMaglieMateriale.Text.Trim(),
                cmbMaglieGenere.Text,
                cmbMaglieTipo.Text,
                cmbMaglieTaglia.Text,
                cmbMaglieManica.Text,
                cmbMaglieApertura.Text);

            clsIndumento.LoadToDGV(ref dgvMaglie, maglie);
            clsIndumento.SalvaSuFile(pathMaglie, maglie);
            PulisciMaglie();
        }

        private void btnMaglieRimuovi_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudMaglieIndice.Value);
            if (index < 0 || index >= maglie.Count)
            {
                MessageBox.Show("Indice non valido.");
                return;
            }
            maglie.RemoveAt(index);
            clsIndumento.LoadToDGV(ref dgvMaglie, maglie);
            clsIndumento.SalvaSuFile(pathMaglie, maglie);
            PulisciMaglie();
        }

        private void btnMaglieEsportaXml_Click(object sender, EventArgs e)
        {
            EsportaXmlDialog(maglie, "maglie.xml");
        }

        private void PulisciPantaloni()
        {
            txtPantaloniMarca.Clear();
            nudPantaloniPrezzo.Value = 0;
            txtPantaloniColore.Clear();
            txtPantaloniMateriale.Clear();
            cmbPantaloniGenere.SelectedIndex = -1;
            cmbPantaloniTipo.SelectedIndex = -1;
            cmbPantaloniTaglia.SelectedIndex = -1;
            cmbPantaloniLunghezza.SelectedIndex = -1;
            cmbPantaloniVestibilita.SelectedIndex = -1;
            nudPantaloniIndice.Value = 0;
        }

        private void btnPantaloniAggiungi_Click(object sender, EventArgs e)
        {
            if (!ValidaCampi(
                new TextBox[] { txtPantaloniMarca, txtPantaloniColore, txtPantaloniMateriale },
                new ComboBox[] { cmbPantaloniGenere, cmbPantaloniTipo, cmbPantaloniTaglia, cmbPantaloniLunghezza, cmbPantaloniVestibilita }))
                return;

            clsPantaloni p = new clsPantaloni(
                txtPantaloniMarca.Text.Trim(),
                Convert.ToDouble(nudPantaloniPrezzo.Value),
                txtPantaloniColore.Text.Trim(),
                txtPantaloniMateriale.Text.Trim(),
                cmbPantaloniGenere.Text,
                cmbPantaloniTipo.Text,
                Convert.ToUInt32(cmbPantaloniTaglia.Text),
                cmbPantaloniLunghezza.Text,
                cmbPantaloniVestibilita.Text);

            pantaloni.Add(p);
            clsIndumento.LoadToDGV(ref dgvPantaloni, pantaloni);
            clsIndumento.SalvaSuFile(pathPantaloni, pantaloni);
            PulisciPantaloni();
        }

        private void btnPantaloniModifica_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudPantaloniIndice.Value);
            if (index < 0 || index >= pantaloni.Count)
            {
                MessageBox.Show("Indice non valido.");
                return;
            }
            if (!ValidaCampi(
                new TextBox[] { txtPantaloniMarca, txtPantaloniColore, txtPantaloniMateriale },
                new ComboBox[] { cmbPantaloniGenere, cmbPantaloniTipo, cmbPantaloniTaglia, cmbPantaloniLunghezza, cmbPantaloniVestibilita }))
                return;

            pantaloni[index] = new clsPantaloni(
                txtPantaloniMarca.Text.Trim(),
                Convert.ToDouble(nudPantaloniPrezzo.Value),
                txtPantaloniColore.Text.Trim(),
                txtPantaloniMateriale.Text.Trim(),
                cmbPantaloniGenere.Text,
                cmbPantaloniTipo.Text,
                Convert.ToUInt32(cmbPantaloniTaglia.Text),
                cmbPantaloniLunghezza.Text,
                cmbPantaloniVestibilita.Text);

            clsIndumento.LoadToDGV(ref dgvPantaloni, pantaloni);
            clsIndumento.SalvaSuFile(pathPantaloni, pantaloni);
            PulisciPantaloni();
        }

        private void btnPantaloniRimuovi_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudPantaloniIndice.Value);
            if (index < 0 || index >= pantaloni.Count)
            {
                MessageBox.Show("Indice non valido.");
                return;
            }
            pantaloni.RemoveAt(index);
            clsIndumento.LoadToDGV(ref dgvPantaloni, pantaloni);
            clsIndumento.SalvaSuFile(pathPantaloni, pantaloni);
            PulisciPantaloni();
        }

        private void btnPantaloniEsportaXml_Click(object sender, EventArgs e)
        {
            EsportaXmlDialog(pantaloni, "pantaloni.xml");
        }

        private void PulisciScarpe()
        {
            txtScarpeMarca.Clear();
            nudScarpePrezzo.Value = 0;
            txtScarpeColore.Clear();
            txtScarpeMateriale.Clear();
            cmbScarpeGenere.SelectedIndex = -1;
            cmbScarpeTipologia.SelectedIndex = -1;
            nudScarpeTaglia.Value = nudScarpeTaglia.Minimum;
            cmbScarpeApertura.SelectedIndex = -1;
            cmbScarpeSuola.SelectedIndex = -1;
            nudScarpeIndice.Value = 0;
        }

        private void btnScarpeAggiungi_Click(object sender, EventArgs e)
        {
            if (!ValidaCampi(
                new TextBox[] { txtScarpeMarca, txtScarpeColore, txtScarpeMateriale },
                new ComboBox[] { cmbScarpeGenere, cmbScarpeTipologia, cmbScarpeApertura, cmbScarpeSuola }))
                return;

            clsScarpe s = new clsScarpe(
                txtScarpeMarca.Text.Trim(),
                Convert.ToDouble(nudScarpePrezzo.Value),
                txtScarpeColore.Text.Trim(),
                txtScarpeMateriale.Text.Trim(),
                cmbScarpeGenere.Text,
                cmbScarpeTipologia.Text,
                Convert.ToUInt32(nudScarpeTaglia.Value),
                cmbScarpeApertura.Text,
                cmbScarpeSuola.Text);

            scarpe.Add(s);
            clsIndumento.LoadToDGV(ref dgvScarpe, scarpe);
            clsIndumento.SalvaSuFile(pathScarpe, scarpe);
            PulisciScarpe();
        }

        private void btnScarpeModifica_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudScarpeIndice.Value);
            if (index < 0 || index >= scarpe.Count)
            {
                MessageBox.Show("Indice non valido.");
                return;
            }
            if (!ValidaCampi(
                new TextBox[] { txtScarpeMarca, txtScarpeColore, txtScarpeMateriale },
                new ComboBox[] { cmbScarpeGenere, cmbScarpeTipologia, cmbScarpeApertura, cmbScarpeSuola }))
                return;

            scarpe[index] = new clsScarpe(
                txtScarpeMarca.Text.Trim(),
                Convert.ToDouble(nudScarpePrezzo.Value),
                txtScarpeColore.Text.Trim(),
                txtScarpeMateriale.Text.Trim(),
                cmbScarpeGenere.Text,
                cmbScarpeTipologia.Text,
                Convert.ToUInt32(nudScarpeTaglia.Value),
                cmbScarpeApertura.Text,
                cmbScarpeSuola.Text);

            clsIndumento.LoadToDGV(ref dgvScarpe, scarpe);
            clsIndumento.SalvaSuFile(pathScarpe, scarpe);
            PulisciScarpe();
        }

        private void btnScarpeRimuovi_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudScarpeIndice.Value);
            if (index < 0 || index >= scarpe.Count)
            {
                MessageBox.Show("Indice non valido.");
                return;
            }
            scarpe.RemoveAt(index);
            clsIndumento.LoadToDGV(ref dgvScarpe, scarpe);
            clsIndumento.SalvaSuFile(pathScarpe, scarpe);
            PulisciScarpe();
        }

        private void btnScarpeEsportaXml_Click(object sender, EventArgs e)
        {
            EsportaXmlDialog(scarpe, "scarpe.xml");
        }

        private void PulisciGiacche()
        {
            txtGiaccheMarca.Clear();
            nudGiacchePrezzo.Value = 0;
            txtGiaccheColore.Clear();
            txtGiaccheMateriale.Clear();
            cmbGiaccheGenere.SelectedIndex = -1;
            cmbGiaccheTipologia.SelectedIndex = -1;
            cmbGiaccheTaglia.SelectedIndex = -1;
            cmbGiaccheStagione.SelectedIndex = -1;
            nudGiaccheIndice.Value = 0;
        }

        private void btnGiaccheAggiungi_Click(object sender, EventArgs e)
        {
            if (!ValidaCampi(
                new TextBox[] { txtGiaccheMarca, txtGiaccheColore, txtGiaccheMateriale },
                new ComboBox[] { cmbGiaccheGenere, cmbGiaccheTipologia, cmbGiaccheTaglia, cmbGiaccheStagione }))
                return;

            clsGiacche g = new clsGiacche(
                txtGiaccheMarca.Text.Trim(),
                Convert.ToDouble(nudGiacchePrezzo.Value),
                txtGiaccheColore.Text.Trim(),
                txtGiaccheMateriale.Text.Trim(),
                cmbGiaccheGenere.Text,
                cmbGiaccheTipologia.Text,
                cmbGiaccheTaglia.Text,
                cmbGiaccheStagione.Text);

            giacche.Add(g);
            clsIndumento.LoadToDGV(ref dgvGiacche, giacche);
            clsIndumento.SalvaSuFile(pathGiacche, giacche);
            PulisciGiacche();
        }

        private void btnGiaccheModifica_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudGiaccheIndice.Value);
            if (index < 0 || index >= giacche.Count)
            {
                MessageBox.Show("Indice non valido.");
                return;
            }
            if (!ValidaCampi(
                new TextBox[] { txtGiaccheMarca, txtGiaccheColore, txtGiaccheMateriale },
                new ComboBox[] { cmbGiaccheGenere, cmbGiaccheTipologia, cmbGiaccheTaglia, cmbGiaccheStagione }))
                return;

            giacche[index] = new clsGiacche(
                txtGiaccheMarca.Text.Trim(),
                Convert.ToDouble(nudGiacchePrezzo.Value),
                txtGiaccheColore.Text.Trim(),
                txtGiaccheMateriale.Text.Trim(),
                cmbGiaccheGenere.Text,
                cmbGiaccheTipologia.Text,
                cmbGiaccheTaglia.Text,
                cmbGiaccheStagione.Text);

            clsIndumento.LoadToDGV(ref dgvGiacche, giacche);
            clsIndumento.SalvaSuFile(pathGiacche, giacche);
            PulisciGiacche();
        }

        private void btnGiaccheRimuovi_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudGiaccheIndice.Value);
            if (index < 0 || index >= giacche.Count)
            {
                MessageBox.Show("Indice non valido.");
                return;
            }
            giacche.RemoveAt(index);
            clsIndumento.LoadToDGV(ref dgvGiacche, giacche);
            clsIndumento.SalvaSuFile(pathGiacche, giacche);
            PulisciGiacche();
        }

        private void btnGiaccheEsportaXml_Click(object sender, EventArgs e)
        {
            EsportaXmlDialog(giacche, "giacche.xml");
        }

        private void PulisciBorse()
        {
            txtBorseMarca.Clear();
            nudBorsePrezzo.Value = 0;
            txtBorseColore.Clear();
            txtBorseMateriale.Clear();
            cmbBorseGenere.SelectedIndex = -1;
            cmbBorseTipologia.SelectedIndex = -1;
            cmbBorseTaglia.SelectedIndex = -1;
            cmbBorseStagione.SelectedIndex = -1;
            nudBorseIndice.Value = 0;
        }

        private void btnBorseAggiungi_Click(object sender, EventArgs e)
        {
            if (!ValidaCampi(
                new TextBox[] { txtBorseMarca, txtBorseColore, txtBorseMateriale },
                new ComboBox[] { cmbBorseGenere, cmbBorseTipologia, cmbBorseTaglia, cmbBorseStagione }))
                return;

            clsBorse b = new clsBorse(
                txtBorseMarca.Text.Trim(),
                Convert.ToDouble(nudBorsePrezzo.Value),
                txtBorseColore.Text.Trim(),
                txtBorseMateriale.Text.Trim(),
                cmbBorseGenere.Text,
                cmbBorseTipologia.Text,
                cmbBorseTaglia.Text,
                cmbBorseStagione.Text);

            borse.Add(b);
            clsIndumento.LoadToDGV(ref dgvBorse, borse);
            clsIndumento.SalvaSuFile(pathBorse, borse);
            PulisciBorse();
        }

        private void btnBorseModifica_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudBorseIndice.Value);
            if (index < 0 || index >= borse.Count)
            {
                MessageBox.Show("Indice non valido.");
                return;
            }
            if (!ValidaCampi(
                new TextBox[] { txtBorseMarca, txtBorseColore, txtBorseMateriale },
                new ComboBox[] { cmbBorseGenere, cmbBorseTipologia, cmbBorseTaglia, cmbBorseStagione }))
                return;

            borse[index] = new clsBorse(
                txtBorseMarca.Text.Trim(),
                Convert.ToDouble(nudBorsePrezzo.Value),
                txtBorseColore.Text.Trim(),
                txtBorseMateriale.Text.Trim(),
                cmbBorseGenere.Text,
                cmbBorseTipologia.Text,
                cmbBorseTaglia.Text,
                cmbBorseStagione.Text);

            clsIndumento.LoadToDGV(ref dgvBorse, borse);
            clsIndumento.SalvaSuFile(pathBorse, borse);
            PulisciBorse();
        }

        private void btnBorseRimuovi_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudBorseIndice.Value);
            if (index < 0 || index >= borse.Count)
            {
                MessageBox.Show("Indice non valido.");
                return;
            }
            borse.RemoveAt(index);
            clsIndumento.LoadToDGV(ref dgvBorse, borse);
            clsIndumento.SalvaSuFile(pathBorse, borse);
            PulisciBorse();
        }

        private void btnBorseEsportaXml_Click(object sender, EventArgs e)
        {
            EsportaXmlDialog(borse, "borse.xml");
        }
    }
}

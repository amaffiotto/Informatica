using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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

        const string pathMaglie = "maglie.txt";
        const string pathPantaloni = "pantaloni.txt";
        const string pathScarpe = "scarpe.txt";
        const string pathGiacche = "giacche.txt";
        const string pathBorse = "borse.txt";

        public Form1()
        {
            InitializeComponent();
        }

        private void ClearMaglie()
        {
            txtMaglieMarca.Text = "";
            nudMagliePrezzo.Value = 0;
            txtMaglieColore.Text = "";
            txtMaglieMateriale.Text = "";
            cmbMaglieGenere.SelectedIndex = -1;
            cmbMaglieTipo.SelectedIndex = -1;
            cmbMaglieTaglia.SelectedIndex = -1;
            cmbMaglieManica.SelectedIndex = -1;
            cmbMaglieApertura.SelectedIndex = -1;
            nudMaglieIndice.Value = 0;
        }

        private bool CheckMaglie()
        {
            if (txtMaglieMarca.Text == string.Empty)
            {
                MessageBox.Show("Campo Marca Vuoto");
                txtMaglieMarca.Focus();
                return false;
            }
            if (txtMaglieColore.Text == string.Empty)
            {
                MessageBox.Show("Campo Colore Vuoto");
                txtMaglieColore.Focus();
                return false;
            }
            if (txtMaglieMateriale.Text == string.Empty)
            {
                MessageBox.Show("Campo Materiale Vuoto");
                txtMaglieMateriale.Focus();
                return false;
            }
            if (cmbMaglieGenere.SelectedIndex == -1 || cmbMaglieTipo.SelectedIndex == -1 || cmbMaglieTaglia.SelectedIndex == -1 || cmbMaglieManica.SelectedIndex == -1 || cmbMaglieApertura.SelectedIndex == -1)
            {
                MessageBox.Show("Selezionare tutti i campi");
                return false;
            }
            return true;
        }

        private void ClearPantaloni()
        {
            txtPantaloniMarca.Text = "";
            nudPantaloniPrezzo.Value = 0;
            txtPantaloniColore.Text = "";
            txtPantaloniMateriale.Text = "";
            cmbPantaloniGenere.SelectedIndex = -1;
            cmbPantaloniTipo.SelectedIndex = -1;
            cmbPantaloniTaglia.SelectedIndex = -1;
            cmbPantaloniLunghezza.SelectedIndex = -1;
            cmbPantaloniVestibilita.SelectedIndex = -1;
            nudPantaloniIndice.Value = 0;
        }

        private bool CheckPantaloni()
        {
            if (txtPantaloniMarca.Text == string.Empty)
            {
                MessageBox.Show("Campo Marca Vuoto");
                txtPantaloniMarca.Focus();
                return false;
            }
            if (txtPantaloniColore.Text == string.Empty)
            {
                MessageBox.Show("Campo Colore Vuoto");
                txtPantaloniColore.Focus();
                return false;
            }
            if (txtPantaloniMateriale.Text == string.Empty)
            {
                MessageBox.Show("Campo Materiale Vuoto");
                txtPantaloniMateriale.Focus();
                return false;
            }
            if (cmbPantaloniGenere.SelectedIndex == -1 || cmbPantaloniTipo.SelectedIndex == -1 || cmbPantaloniTaglia.SelectedIndex == -1 || cmbPantaloniLunghezza.SelectedIndex == -1 || cmbPantaloniVestibilita.SelectedIndex == -1)
            {
                MessageBox.Show("Selezionare tutti i campi");
                return false;
            }
            return true;
        }

        private void ClearScarpe()
        {
            txtScarpeMarca.Text = "";
            nudScarpePrezzo.Value = 0;
            txtScarpeColore.Text = "";
            txtScarpeMateriale.Text = "";
            cmbScarpeGenere.SelectedIndex = -1;
            cmbScarpeTipologia.SelectedIndex = -1;
            nudScarpeTaglia.Value = 18;
            cmbScarpeApertura.SelectedIndex = -1;
            cmbScarpeSuola.SelectedIndex = -1;
            nudScarpeIndice.Value = 0;
        }

        private bool CheckScarpe()
        {
            if (txtScarpeMarca.Text == string.Empty)
            {
                MessageBox.Show("Campo Marca Vuoto");
                txtScarpeMarca.Focus();
                return false;
            }
            if (txtScarpeColore.Text == string.Empty)
            {
                MessageBox.Show("Campo Colore Vuoto");
                txtScarpeColore.Focus();
                return false;
            }
            if (txtScarpeMateriale.Text == string.Empty)
            {
                MessageBox.Show("Campo Materiale Vuoto");
                txtScarpeMateriale.Focus();
                return false;
            }
            if (cmbScarpeGenere.SelectedIndex == -1 || cmbScarpeTipologia.SelectedIndex == -1 || cmbScarpeApertura.SelectedIndex == -1 || cmbScarpeSuola.SelectedIndex == -1)
            {
                MessageBox.Show("Selezionare tutti i campi");
                return false;
            }
            return true;
        }

        private void ClearGiacche()
        {
            txtGiaccheMarca.Text = "";
            nudGiacchePrezzo.Value = 0;
            txtGiaccheColore.Text = "";
            txtGiaccheMateriale.Text = "";
            cmbGiaccheGenere.SelectedIndex = -1;
            cmbGiaccheTipologia.SelectedIndex = -1;
            cmbGiaccheTaglia.SelectedIndex = -1;
            cmbGiaccheStagione.SelectedIndex = -1;
            nudGiaccheIndice.Value = 0;
        }

        private bool CheckGiacche()
        {
            if (txtGiaccheMarca.Text == string.Empty)
            {
                MessageBox.Show("Campo Marca Vuoto");
                txtGiaccheMarca.Focus();
                return false;
            }
            if (txtGiaccheColore.Text == string.Empty)
            {
                MessageBox.Show("Campo Colore Vuoto");
                txtGiaccheColore.Focus();
                return false;
            }
            if (txtGiaccheMateriale.Text == string.Empty)
            {
                MessageBox.Show("Campo Materiale Vuoto");
                txtGiaccheMateriale.Focus();
                return false;
            }
            if (cmbGiaccheGenere.SelectedIndex == -1 || cmbGiaccheTipologia.SelectedIndex == -1 || cmbGiaccheTaglia.SelectedIndex == -1 || cmbGiaccheStagione.SelectedIndex == -1)
            {
                MessageBox.Show("Selezionare tutti i campi");
                return false;
            }
            return true;
        }

        private void ClearBorse()
        {
            txtBorseMarca.Text = "";
            nudBorsePrezzo.Value = 0;
            txtBorseColore.Text = "";
            txtBorseMateriale.Text = "";
            cmbBorseGenere.SelectedIndex = -1;
            cmbBorseTipologia.SelectedIndex = -1;
            cmbBorseTaglia.SelectedIndex = -1;
            cmbBorseStagione.SelectedIndex = -1;
            nudBorseIndice.Value = 0;
        }

        private bool CheckBorse()
        {
            if (txtBorseMarca.Text == string.Empty)
            {
                MessageBox.Show("Campo Marca Vuoto");
                txtBorseMarca.Focus();
                return false;
            }
            if (txtBorseColore.Text == string.Empty)
            {
                MessageBox.Show("Campo Colore Vuoto");
                txtBorseColore.Focus();
                return false;
            }
            if (txtBorseMateriale.Text == string.Empty)
            {
                MessageBox.Show("Campo Materiale Vuoto");
                txtBorseMateriale.Focus();
                return false;
            }
            if (cmbBorseGenere.SelectedIndex == -1 || cmbBorseTipologia.SelectedIndex == -1 || cmbBorseTaglia.SelectedIndex == -1 || cmbBorseStagione.SelectedIndex == -1)
            {
                MessageBox.Show("Selezionare tutti i campi");
                return false;
            }
            return true;
        }

        // =============== Metodi Utente ^^^^ Metodi Generati VVVVV ===============

        private void Form1_Load(object sender, EventArgs e)
        {
            maglie = clsMaglie.CaricaDaFile(pathMaglie);
            pantaloni = clsPantaloni.CaricaDaFile(pathPantaloni);
            scarpe = clsScarpe.CaricaDaFile(pathScarpe);
            giacche = clsGiacche.CaricaDaFile(pathGiacche);
            borse = clsBorse.CaricaDaFile(pathBorse);

            clsMaglie.LoadToDGV(ref dgvMaglie, maglie);
            clsPantaloni.LoadToDGV(ref dgvPantaloni, pantaloni);
            clsScarpe.LoadToDGV(ref dgvScarpe, scarpe);
            clsGiacche.LoadToDGV(ref dgvGiacche, giacche);
            clsBorse.LoadToDGV(ref dgvBorse, borse);
        }

        private void btnMaglieAggiungi_Click(object sender, EventArgs e)
        {
            if (CheckMaglie())
            {
                clsMaglie m = new clsMaglie(
                    txtMaglieMarca.Text,
                    Convert.ToDouble(nudMagliePrezzo.Value),
                    txtMaglieColore.Text,
                    txtMaglieMateriale.Text,
                    cmbMaglieGenere.Text,
                    cmbMaglieTipo.Text,
                    cmbMaglieTaglia.Text,
                    cmbMaglieManica.Text,
                    cmbMaglieApertura.Text
                );

                maglie.Add(m);
                clsMaglie.LoadToDGV(ref dgvMaglie, maglie);
                clsMaglie.SalvaSuFile(pathMaglie, maglie);
                ClearMaglie();
            }
        }

        private void btnMaglieModifica_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudMaglieIndice.Value);
            if (index < 0 || index >= maglie.Count)
            {
                MessageBox.Show("Indice non valido");
            }
            else if (CheckMaglie())
            {
                maglie[index] = new clsMaglie(
                    txtMaglieMarca.Text,
                    Convert.ToDouble(nudMagliePrezzo.Value),
                    txtMaglieColore.Text,
                    txtMaglieMateriale.Text,
                    cmbMaglieGenere.Text,
                    cmbMaglieTipo.Text,
                    cmbMaglieTaglia.Text,
                    cmbMaglieManica.Text,
                    cmbMaglieApertura.Text
                );

                clsMaglie.LoadToDGV(ref dgvMaglie, maglie);
                clsMaglie.SalvaSuFile(pathMaglie, maglie);
                ClearMaglie();
            }
        }

        private void btnMaglieRimuovi_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudMaglieIndice.Value);
            if (index < 0 || index >= maglie.Count)
            {
                MessageBox.Show("Indice non valido");
            }
            else
            {
                maglie.RemoveAt(index);
                clsMaglie.LoadToDGV(ref dgvMaglie, maglie);
                clsMaglie.SalvaSuFile(pathMaglie, maglie);
                ClearMaglie();
            }
        }

        private void btnMaglieEsportaXml_Click(object sender, EventArgs e)
        {
            if (maglie.Count == 0)
            {
                MessageBox.Show("Nessun elemento da esportare");
            }
            else
            {
                clsMaglie.EsportaXml("maglie.xml", maglie);
                MessageBox.Show("Esportazione XML completata");
            }
        }

        private void btnPantaloniAggiungi_Click(object sender, EventArgs e)
        {
            if (CheckPantaloni())
            {
                clsPantaloni p = new clsPantaloni(
                    txtPantaloniMarca.Text,
                    Convert.ToDouble(nudPantaloniPrezzo.Value),
                    txtPantaloniColore.Text,
                    txtPantaloniMateriale.Text,
                    cmbPantaloniGenere.Text,
                    cmbPantaloniTipo.Text,
                    Convert.ToUInt32(cmbPantaloniTaglia.Text),
                    cmbPantaloniLunghezza.Text,
                    cmbPantaloniVestibilita.Text
                );

                pantaloni.Add(p);
                clsPantaloni.LoadToDGV(ref dgvPantaloni, pantaloni);
                clsPantaloni.SalvaSuFile(pathPantaloni, pantaloni);
                ClearPantaloni();
            }
        }

        private void btnPantaloniModifica_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudPantaloniIndice.Value);
            if (index < 0 || index >= pantaloni.Count)
            {
                MessageBox.Show("Indice non valido");
            }
            else if (CheckPantaloni())
            {
                pantaloni[index] = new clsPantaloni(
                    txtPantaloniMarca.Text,
                    Convert.ToDouble(nudPantaloniPrezzo.Value),
                    txtPantaloniColore.Text,
                    txtPantaloniMateriale.Text,
                    cmbPantaloniGenere.Text,
                    cmbPantaloniTipo.Text,
                    Convert.ToUInt32(cmbPantaloniTaglia.Text),
                    cmbPantaloniLunghezza.Text,
                    cmbPantaloniVestibilita.Text
                );

                clsPantaloni.LoadToDGV(ref dgvPantaloni, pantaloni);
                clsPantaloni.SalvaSuFile(pathPantaloni, pantaloni);
                ClearPantaloni();
            }
        }

        private void btnPantaloniRimuovi_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudPantaloniIndice.Value);
            if (index < 0 || index >= pantaloni.Count)
            {
                MessageBox.Show("Indice non valido");
            }
            else
            {
                pantaloni.RemoveAt(index);
                clsPantaloni.LoadToDGV(ref dgvPantaloni, pantaloni);
                clsPantaloni.SalvaSuFile(pathPantaloni, pantaloni);
                ClearPantaloni();
            }
        }

        private void btnPantaloniEsportaXml_Click(object sender, EventArgs e)
        {
            if (pantaloni.Count == 0)
            {
                MessageBox.Show("Nessun elemento da esportare");
            }
            else
            {
                clsPantaloni.EsportaXml("pantaloni.xml", pantaloni);
                MessageBox.Show("Esportazione XML completata");
            }
        }

        private void btnScarpeAggiungi_Click(object sender, EventArgs e)
        {
            if (CheckScarpe())
            {
                clsScarpe s = new clsScarpe(
                    txtScarpeMarca.Text,
                    Convert.ToDouble(nudScarpePrezzo.Value),
                    txtScarpeColore.Text,
                    txtScarpeMateriale.Text,
                    cmbScarpeGenere.Text,
                    cmbScarpeTipologia.Text,
                    Convert.ToUInt32(nudScarpeTaglia.Value),
                    cmbScarpeApertura.Text,
                    cmbScarpeSuola.Text
                );

                scarpe.Add(s);
                clsScarpe.LoadToDGV(ref dgvScarpe, scarpe);
                clsScarpe.SalvaSuFile(pathScarpe, scarpe);
                ClearScarpe();
            }
        }

        private void btnScarpeModifica_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudScarpeIndice.Value);
            if (index < 0 || index >= scarpe.Count)
            {
                MessageBox.Show("Indice non valido");
            }
            else if (CheckScarpe())
            {
                scarpe[index] = new clsScarpe(
                    txtScarpeMarca.Text,
                    Convert.ToDouble(nudScarpePrezzo.Value),
                    txtScarpeColore.Text,
                    txtScarpeMateriale.Text,
                    cmbScarpeGenere.Text,
                    cmbScarpeTipologia.Text,
                    Convert.ToUInt32(nudScarpeTaglia.Value),
                    cmbScarpeApertura.Text,
                    cmbScarpeSuola.Text
                );

                clsScarpe.LoadToDGV(ref dgvScarpe, scarpe);
                clsScarpe.SalvaSuFile(pathScarpe, scarpe);
                ClearScarpe();
            }
        }

        private void btnScarpeRimuovi_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudScarpeIndice.Value);
            if (index < 0 || index >= scarpe.Count)
            {
                MessageBox.Show("Indice non valido");
            }
            else
            {
                scarpe.RemoveAt(index);
                clsScarpe.LoadToDGV(ref dgvScarpe, scarpe);
                clsScarpe.SalvaSuFile(pathScarpe, scarpe);
                ClearScarpe();
            }
        }

        private void btnScarpeEsportaXml_Click(object sender, EventArgs e)
        {
            if (scarpe.Count == 0)
            {
                MessageBox.Show("Nessun elemento da esportare");
            }
            else
            {
                clsScarpe.EsportaXml("scarpe.xml", scarpe);
                MessageBox.Show("Esportazione XML completata");
            }
        }

        private void btnGiaccheAggiungi_Click(object sender, EventArgs e)
        {
            if (CheckGiacche())
            {
                clsGiacche g = new clsGiacche(
                    txtGiaccheMarca.Text,
                    Convert.ToDouble(nudGiacchePrezzo.Value),
                    txtGiaccheColore.Text,
                    txtGiaccheMateriale.Text,
                    cmbGiaccheGenere.Text,
                    cmbGiaccheTipologia.Text,
                    cmbGiaccheTaglia.Text,
                    cmbGiaccheStagione.Text
                );

                giacche.Add(g);
                clsGiacche.LoadToDGV(ref dgvGiacche, giacche);
                clsGiacche.SalvaSuFile(pathGiacche, giacche);
                ClearGiacche();
            }
        }

        private void btnGiaccheModifica_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudGiaccheIndice.Value);
            if (index < 0 || index >= giacche.Count)
            {
                MessageBox.Show("Indice non valido");
            }
            else if (CheckGiacche())
            {
                giacche[index] = new clsGiacche(
                    txtGiaccheMarca.Text,
                    Convert.ToDouble(nudGiacchePrezzo.Value),
                    txtGiaccheColore.Text,
                    txtGiaccheMateriale.Text,
                    cmbGiaccheGenere.Text,
                    cmbGiaccheTipologia.Text,
                    cmbGiaccheTaglia.Text,
                    cmbGiaccheStagione.Text
                );

                clsGiacche.LoadToDGV(ref dgvGiacche, giacche);
                clsGiacche.SalvaSuFile(pathGiacche, giacche);
                ClearGiacche();
            }
        }

        private void btnGiaccheRimuovi_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudGiaccheIndice.Value);
            if (index < 0 || index >= giacche.Count)
            {
                MessageBox.Show("Indice non valido");
            }
            else
            {
                giacche.RemoveAt(index);
                clsGiacche.LoadToDGV(ref dgvGiacche, giacche);
                clsGiacche.SalvaSuFile(pathGiacche, giacche);
                ClearGiacche();
            }
        }

        private void btnGiaccheEsportaXml_Click(object sender, EventArgs e)
        {
            if (giacche.Count == 0)
            {
                MessageBox.Show("Nessun elemento da esportare");
            }
            else
            {
                clsGiacche.EsportaXml("giacche.xml", giacche);
                MessageBox.Show("Esportazione XML completata");
            }
        }

        private void btnBorseAggiungi_Click(object sender, EventArgs e)
        {
            if (CheckBorse())
            {
                clsBorse b = new clsBorse(
                    txtBorseMarca.Text,
                    Convert.ToDouble(nudBorsePrezzo.Value),
                    txtBorseColore.Text,
                    txtBorseMateriale.Text,
                    cmbBorseGenere.Text,
                    cmbBorseTipologia.Text,
                    cmbBorseTaglia.Text,
                    cmbBorseStagione.Text
                );

                borse.Add(b);
                clsBorse.LoadToDGV(ref dgvBorse, borse);
                clsBorse.SalvaSuFile(pathBorse, borse);
                ClearBorse();
            }
        }

        private void btnBorseModifica_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudBorseIndice.Value);
            if (index < 0 || index >= borse.Count)
            {
                MessageBox.Show("Indice non valido");
            }
            else if (CheckBorse())
            {
                borse[index] = new clsBorse(
                    txtBorseMarca.Text,
                    Convert.ToDouble(nudBorsePrezzo.Value),
                    txtBorseColore.Text,
                    txtBorseMateriale.Text,
                    cmbBorseGenere.Text,
                    cmbBorseTipologia.Text,
                    cmbBorseTaglia.Text,
                    cmbBorseStagione.Text
                );

                clsBorse.LoadToDGV(ref dgvBorse, borse);
                clsBorse.SalvaSuFile(pathBorse, borse);
                ClearBorse();
            }
        }

        private void btnBorseRimuovi_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(nudBorseIndice.Value);
            if (index < 0 || index >= borse.Count)
            {
                MessageBox.Show("Indice non valido");
            }
            else
            {
                borse.RemoveAt(index);
                clsBorse.LoadToDGV(ref dgvBorse, borse);
                clsBorse.SalvaSuFile(pathBorse, borse);
                ClearBorse();
            }
        }

        private void btnBorseEsportaXml_Click(object sender, EventArgs e)
        {
            if (borse.Count == 0)
            {
                MessageBox.Show("Nessun elemento da esportare");
            }
            else
            {
                clsBorse.EsportaXml("borse.xml", borse);
                MessageBox.Show("Esportazione XML completata");
            }
        }
    }
}

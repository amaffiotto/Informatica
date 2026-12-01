namespace MaffiottoAbbigliamento
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabpgMaglie = new System.Windows.Forms.TabPage();
            this.tabpgPantaloni = new System.Windows.Forms.TabPage();
            this.tabpgScarpe = new System.Windows.Forms.TabPage();
            this.tabpgGiacche = new System.Windows.Forms.TabPage();
            this.tabpgBorse = new System.Windows.Forms.TabPage();

            this.lblMaglieMarca = new System.Windows.Forms.Label();
            this.lblMagliePrezzo = new System.Windows.Forms.Label();
            this.lblMaglieColore = new System.Windows.Forms.Label();
            this.lblMaglieMateriale = new System.Windows.Forms.Label();
            this.lblMaglieGenere = new System.Windows.Forms.Label();
            this.lblMaglieTipo = new System.Windows.Forms.Label();
            this.lblMaglieTaglia = new System.Windows.Forms.Label();
            this.lblMaglieManica = new System.Windows.Forms.Label();
            this.lblMaglieApertura = new System.Windows.Forms.Label();
            this.lblMaglieIndice = new System.Windows.Forms.Label();
            this.txtMaglieMarca = new System.Windows.Forms.TextBox();
            this.nudMagliePrezzo = new System.Windows.Forms.NumericUpDown();
            this.txtMaglieColore = new System.Windows.Forms.TextBox();
            this.txtMaglieMateriale = new System.Windows.Forms.TextBox();
            this.cmbMaglieGenere = new System.Windows.Forms.ComboBox();
            this.cmbMaglieTipo = new System.Windows.Forms.ComboBox();
            this.cmbMaglieTaglia = new System.Windows.Forms.ComboBox();
            this.cmbMaglieManica = new System.Windows.Forms.ComboBox();
            this.cmbMaglieApertura = new System.Windows.Forms.ComboBox();
            this.nudMaglieIndice = new System.Windows.Forms.NumericUpDown();
            this.dgvMaglie = new System.Windows.Forms.DataGridView();
            this.btnMaglieAggiungi = new System.Windows.Forms.Button();
            this.btnMaglieRimuovi = new System.Windows.Forms.Button();
            this.btnMaglieModifica = new System.Windows.Forms.Button();
            this.btnMaglieEsportaXml = new System.Windows.Forms.Button();

            this.lblPantaloniMarca = new System.Windows.Forms.Label();
            this.lblPantaloniPrezzo = new System.Windows.Forms.Label();
            this.lblPantaloniColore = new System.Windows.Forms.Label();
            this.lblPantaloniMateriale = new System.Windows.Forms.Label();
            this.lblPantaloniGenere = new System.Windows.Forms.Label();
            this.lblPantaloniTipo = new System.Windows.Forms.Label();
            this.lblPantaloniTaglia = new System.Windows.Forms.Label();
            this.lblPantaloniLunghezza = new System.Windows.Forms.Label();
            this.lblPantaloniVestibilita = new System.Windows.Forms.Label();
            this.lblPantaloniIndice = new System.Windows.Forms.Label();
            this.txtPantaloniMarca = new System.Windows.Forms.TextBox();
            this.nudPantaloniPrezzo = new System.Windows.Forms.NumericUpDown();
            this.txtPantaloniColore = new System.Windows.Forms.TextBox();
            this.txtPantaloniMateriale = new System.Windows.Forms.TextBox();
            this.cmbPantaloniGenere = new System.Windows.Forms.ComboBox();
            this.cmbPantaloniTipo = new System.Windows.Forms.ComboBox();
            this.cmbPantaloniTaglia = new System.Windows.Forms.ComboBox();
            this.cmbPantaloniLunghezza = new System.Windows.Forms.ComboBox();
            this.cmbPantaloniVestibilita = new System.Windows.Forms.ComboBox();
            this.nudPantaloniIndice = new System.Windows.Forms.NumericUpDown();
            this.dgvPantaloni = new System.Windows.Forms.DataGridView();
            this.btnPantaloniAggiungi = new System.Windows.Forms.Button();
            this.btnPantaloniRimuovi = new System.Windows.Forms.Button();
            this.btnPantaloniModifica = new System.Windows.Forms.Button();
            this.btnPantaloniEsportaXml = new System.Windows.Forms.Button();

            this.lblScarpeMarca = new System.Windows.Forms.Label();
            this.lblScarpePrezzo = new System.Windows.Forms.Label();
            this.lblScarpeColore = new System.Windows.Forms.Label();
            this.lblScarpeMateriale = new System.Windows.Forms.Label();
            this.lblScarpeGenere = new System.Windows.Forms.Label();
            this.lblScarpeTipologia = new System.Windows.Forms.Label();
            this.lblScarpeTaglia = new System.Windows.Forms.Label();
            this.lblScarpeApertura = new System.Windows.Forms.Label();
            this.lblScarpeSuola = new System.Windows.Forms.Label();
            this.lblScarpeIndice = new System.Windows.Forms.Label();
            this.txtScarpeMarca = new System.Windows.Forms.TextBox();
            this.nudScarpePrezzo = new System.Windows.Forms.NumericUpDown();
            this.txtScarpeColore = new System.Windows.Forms.TextBox();
            this.txtScarpeMateriale = new System.Windows.Forms.TextBox();
            this.cmbScarpeGenere = new System.Windows.Forms.ComboBox();
            this.cmbScarpeTipologia = new System.Windows.Forms.ComboBox();
            this.nudScarpeTaglia = new System.Windows.Forms.NumericUpDown();
            this.cmbScarpeApertura = new System.Windows.Forms.ComboBox();
            this.cmbScarpeSuola = new System.Windows.Forms.ComboBox();
            this.nudScarpeIndice = new System.Windows.Forms.NumericUpDown();
            this.dgvScarpe = new System.Windows.Forms.DataGridView();
            this.btnScarpeAggiungi = new System.Windows.Forms.Button();
            this.btnScarpeRimuovi = new System.Windows.Forms.Button();
            this.btnScarpeModifica = new System.Windows.Forms.Button();
            this.btnScarpeEsportaXml = new System.Windows.Forms.Button();

            this.lblGiaccheMarca = new System.Windows.Forms.Label();
            this.lblGiacchePrezzo = new System.Windows.Forms.Label();
            this.lblGiaccheColore = new System.Windows.Forms.Label();
            this.lblGiaccheMateriale = new System.Windows.Forms.Label();
            this.lblGiaccheGenere = new System.Windows.Forms.Label();
            this.lblGiaccheTipologia = new System.Windows.Forms.Label();
            this.lblGiaccheTaglia = new System.Windows.Forms.Label();
            this.lblGiaccheStagione = new System.Windows.Forms.Label();
            this.lblGiaccheIndice = new System.Windows.Forms.Label();
            this.txtGiaccheMarca = new System.Windows.Forms.TextBox();
            this.nudGiacchePrezzo = new System.Windows.Forms.NumericUpDown();
            this.txtGiaccheColore = new System.Windows.Forms.TextBox();
            this.txtGiaccheMateriale = new System.Windows.Forms.TextBox();
            this.cmbGiaccheGenere = new System.Windows.Forms.ComboBox();
            this.cmbGiaccheTipologia = new System.Windows.Forms.ComboBox();
            this.cmbGiaccheTaglia = new System.Windows.Forms.ComboBox();
            this.cmbGiaccheStagione = new System.Windows.Forms.ComboBox();
            this.nudGiaccheIndice = new System.Windows.Forms.NumericUpDown();
            this.dgvGiacche = new System.Windows.Forms.DataGridView();
            this.btnGiaccheAggiungi = new System.Windows.Forms.Button();
            this.btnGiaccheRimuovi = new System.Windows.Forms.Button();
            this.btnGiaccheModifica = new System.Windows.Forms.Button();
            this.btnGiaccheEsportaXml = new System.Windows.Forms.Button();

            this.lblBorseMarca = new System.Windows.Forms.Label();
            this.lblBorsePrezzo = new System.Windows.Forms.Label();
            this.lblBorseColore = new System.Windows.Forms.Label();
            this.lblBorseMateriale = new System.Windows.Forms.Label();
            this.lblBorseGenere = new System.Windows.Forms.Label();
            this.lblBorseTipologia = new System.Windows.Forms.Label();
            this.lblBorseTaglia = new System.Windows.Forms.Label();
            this.lblBorseStagione = new System.Windows.Forms.Label();
            this.lblBorseIndice = new System.Windows.Forms.Label();
            this.txtBorseMarca = new System.Windows.Forms.TextBox();
            this.nudBorsePrezzo = new System.Windows.Forms.NumericUpDown();
            this.txtBorseColore = new System.Windows.Forms.TextBox();
            this.txtBorseMateriale = new System.Windows.Forms.TextBox();
            this.cmbBorseGenere = new System.Windows.Forms.ComboBox();
            this.cmbBorseTipologia = new System.Windows.Forms.ComboBox();
            this.cmbBorseTaglia = new System.Windows.Forms.ComboBox();
            this.cmbBorseStagione = new System.Windows.Forms.ComboBox();
            this.nudBorseIndice = new System.Windows.Forms.NumericUpDown();
            this.dgvBorse = new System.Windows.Forms.DataGridView();
            this.btnBorseAggiungi = new System.Windows.Forms.Button();
            this.btnBorseRimuovi = new System.Windows.Forms.Button();
            this.btnBorseModifica = new System.Windows.Forms.Button();
            this.btnBorseEsportaXml = new System.Windows.Forms.Button();

            this.tabControl.SuspendLayout();
            this.tabpgMaglie.SuspendLayout();
            this.tabpgPantaloni.SuspendLayout();
            this.tabpgScarpe.SuspendLayout();
            this.tabpgGiacche.SuspendLayout();
            this.tabpgBorse.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMagliePrezzo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaglieIndice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaglie)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPantaloniPrezzo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPantaloniIndice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPantaloni)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudScarpePrezzo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudScarpeTaglia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudScarpeIndice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScarpe)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGiacchePrezzo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGiaccheIndice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGiacche)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBorsePrezzo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBorseIndice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBorse)).BeginInit();
            this.SuspendLayout();

            this.tabControl.Controls.Add(this.tabpgMaglie);
            this.tabControl.Controls.Add(this.tabpgPantaloni);
            this.tabControl.Controls.Add(this.tabpgScarpe);
            this.tabControl.Controls.Add(this.tabpgGiacche);
            this.tabControl.Controls.Add(this.tabpgBorse);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(900, 421);
            this.tabControl.TabIndex = 0;

            this.tabpgMaglie.Controls.Add(this.btnMaglieEsportaXml);
            this.tabpgMaglie.Controls.Add(this.btnMaglieModifica);
            this.tabpgMaglie.Controls.Add(this.btnMaglieRimuovi);
            this.tabpgMaglie.Controls.Add(this.btnMaglieAggiungi);
            this.tabpgMaglie.Controls.Add(this.dgvMaglie);
            this.tabpgMaglie.Controls.Add(this.nudMaglieIndice);
            this.tabpgMaglie.Controls.Add(this.lblMaglieIndice);
            this.tabpgMaglie.Controls.Add(this.cmbMaglieApertura);
            this.tabpgMaglie.Controls.Add(this.cmbMaglieManica);
            this.tabpgMaglie.Controls.Add(this.cmbMaglieTaglia);
            this.tabpgMaglie.Controls.Add(this.cmbMaglieTipo);
            this.tabpgMaglie.Controls.Add(this.lblMaglieApertura);
            this.tabpgMaglie.Controls.Add(this.lblMaglieManica);
            this.tabpgMaglie.Controls.Add(this.lblMaglieTaglia);
            this.tabpgMaglie.Controls.Add(this.lblMaglieTipo);
            this.tabpgMaglie.Controls.Add(this.cmbMaglieGenere);
            this.tabpgMaglie.Controls.Add(this.txtMaglieMateriale);
            this.tabpgMaglie.Controls.Add(this.txtMaglieColore);
            this.tabpgMaglie.Controls.Add(this.nudMagliePrezzo);
            this.tabpgMaglie.Controls.Add(this.txtMaglieMarca);
            this.tabpgMaglie.Controls.Add(this.lblMaglieGenere);
            this.tabpgMaglie.Controls.Add(this.lblMaglieMateriale);
            this.tabpgMaglie.Controls.Add(this.lblMaglieColore);
            this.tabpgMaglie.Controls.Add(this.lblMagliePrezzo);
            this.tabpgMaglie.Controls.Add(this.lblMaglieMarca);
            this.tabpgMaglie.Location = new System.Drawing.Point(4, 22);
            this.tabpgMaglie.Name = "tabpgMaglie";
            this.tabpgMaglie.Padding = new System.Windows.Forms.Padding(3);
            this.tabpgMaglie.Size = new System.Drawing.Size(892, 395);
            this.tabpgMaglie.TabIndex = 0;
            this.tabpgMaglie.Text = "Maglie";
            this.tabpgMaglie.UseVisualStyleBackColor = true;

            this.tabpgPantaloni.Controls.Add(this.btnPantaloniEsportaXml);
            this.tabpgPantaloni.Controls.Add(this.btnPantaloniModifica);
            this.tabpgPantaloni.Controls.Add(this.btnPantaloniRimuovi);
            this.tabpgPantaloni.Controls.Add(this.btnPantaloniAggiungi);
            this.tabpgPantaloni.Controls.Add(this.dgvPantaloni);
            this.tabpgPantaloni.Controls.Add(this.nudPantaloniIndice);
            this.tabpgPantaloni.Controls.Add(this.lblPantaloniIndice);
            this.tabpgPantaloni.Controls.Add(this.cmbPantaloniVestibilita);
            this.tabpgPantaloni.Controls.Add(this.cmbPantaloniLunghezza);
            this.tabpgPantaloni.Controls.Add(this.cmbPantaloniTaglia);
            this.tabpgPantaloni.Controls.Add(this.cmbPantaloniTipo);
            this.tabpgPantaloni.Controls.Add(this.lblPantaloniVestibilita);
            this.tabpgPantaloni.Controls.Add(this.lblPantaloniLunghezza);
            this.tabpgPantaloni.Controls.Add(this.lblPantaloniTaglia);
            this.tabpgPantaloni.Controls.Add(this.lblPantaloniTipo);
            this.tabpgPantaloni.Controls.Add(this.cmbPantaloniGenere);
            this.tabpgPantaloni.Controls.Add(this.txtPantaloniMateriale);
            this.tabpgPantaloni.Controls.Add(this.txtPantaloniColore);
            this.tabpgPantaloni.Controls.Add(this.nudPantaloniPrezzo);
            this.tabpgPantaloni.Controls.Add(this.txtPantaloniMarca);
            this.tabpgPantaloni.Controls.Add(this.lblPantaloniGenere);
            this.tabpgPantaloni.Controls.Add(this.lblPantaloniMateriale);
            this.tabpgPantaloni.Controls.Add(this.lblPantaloniColore);
            this.tabpgPantaloni.Controls.Add(this.lblPantaloniPrezzo);
            this.tabpgPantaloni.Controls.Add(this.lblPantaloniMarca);
            this.tabpgPantaloni.Location = new System.Drawing.Point(4, 22);
            this.tabpgPantaloni.Name = "tabpgPantaloni";
            this.tabpgPantaloni.Padding = new System.Windows.Forms.Padding(3);
            this.tabpgPantaloni.Size = new System.Drawing.Size(892, 395);
            this.tabpgPantaloni.TabIndex = 1;
            this.tabpgPantaloni.Text = "Pantaloni";
            this.tabpgPantaloni.UseVisualStyleBackColor = true;

            this.tabpgScarpe.Controls.Add(this.btnScarpeEsportaXml);
            this.tabpgScarpe.Controls.Add(this.btnScarpeModifica);
            this.tabpgScarpe.Controls.Add(this.btnScarpeRimuovi);
            this.tabpgScarpe.Controls.Add(this.btnScarpeAggiungi);
            this.tabpgScarpe.Controls.Add(this.dgvScarpe);
            this.tabpgScarpe.Controls.Add(this.nudScarpeIndice);
            this.tabpgScarpe.Controls.Add(this.lblScarpeIndice);
            this.tabpgScarpe.Controls.Add(this.cmbScarpeSuola);
            this.tabpgScarpe.Controls.Add(this.cmbScarpeApertura);
            this.tabpgScarpe.Controls.Add(this.nudScarpeTaglia);
            this.tabpgScarpe.Controls.Add(this.cmbScarpeTipologia);
            this.tabpgScarpe.Controls.Add(this.lblScarpeSuola);
            this.tabpgScarpe.Controls.Add(this.lblScarpeApertura);
            this.tabpgScarpe.Controls.Add(this.lblScarpeTaglia);
            this.tabpgScarpe.Controls.Add(this.lblScarpeTipologia);
            this.tabpgScarpe.Controls.Add(this.cmbScarpeGenere);
            this.tabpgScarpe.Controls.Add(this.txtScarpeMateriale);
            this.tabpgScarpe.Controls.Add(this.txtScarpeColore);
            this.tabpgScarpe.Controls.Add(this.nudScarpePrezzo);
            this.tabpgScarpe.Controls.Add(this.txtScarpeMarca);
            this.tabpgScarpe.Controls.Add(this.lblScarpeGenere);
            this.tabpgScarpe.Controls.Add(this.lblScarpeMateriale);
            this.tabpgScarpe.Controls.Add(this.lblScarpeColore);
            this.tabpgScarpe.Controls.Add(this.lblScarpePrezzo);
            this.tabpgScarpe.Controls.Add(this.lblScarpeMarca);
            this.tabpgScarpe.Location = new System.Drawing.Point(4, 22);
            this.tabpgScarpe.Name = "tabpgScarpe";
            this.tabpgScarpe.Padding = new System.Windows.Forms.Padding(3);
            this.tabpgScarpe.Size = new System.Drawing.Size(892, 395);
            this.tabpgScarpe.TabIndex = 2;
            this.tabpgScarpe.Text = "Scarpe";
            this.tabpgScarpe.UseVisualStyleBackColor = true;

            this.tabpgGiacche.Controls.Add(this.btnGiaccheEsportaXml);
            this.tabpgGiacche.Controls.Add(this.btnGiaccheModifica);
            this.tabpgGiacche.Controls.Add(this.btnGiaccheRimuovi);
            this.tabpgGiacche.Controls.Add(this.btnGiaccheAggiungi);
            this.tabpgGiacche.Controls.Add(this.dgvGiacche);
            this.tabpgGiacche.Controls.Add(this.nudGiaccheIndice);
            this.tabpgGiacche.Controls.Add(this.lblGiaccheIndice);
            this.tabpgGiacche.Controls.Add(this.cmbGiaccheStagione);
            this.tabpgGiacche.Controls.Add(this.cmbGiaccheTaglia);
            this.tabpgGiacche.Controls.Add(this.cmbGiaccheTipologia);
            this.tabpgGiacche.Controls.Add(this.lblGiaccheStagione);
            this.tabpgGiacche.Controls.Add(this.lblGiaccheTaglia);
            this.tabpgGiacche.Controls.Add(this.lblGiaccheTipologia);
            this.tabpgGiacche.Controls.Add(this.cmbGiaccheGenere);
            this.tabpgGiacche.Controls.Add(this.txtGiaccheMateriale);
            this.tabpgGiacche.Controls.Add(this.txtGiaccheColore);
            this.tabpgGiacche.Controls.Add(this.nudGiacchePrezzo);
            this.tabpgGiacche.Controls.Add(this.txtGiaccheMarca);
            this.tabpgGiacche.Controls.Add(this.lblGiaccheGenere);
            this.tabpgGiacche.Controls.Add(this.lblGiaccheMateriale);
            this.tabpgGiacche.Controls.Add(this.lblGiaccheColore);
            this.tabpgGiacche.Controls.Add(this.lblGiacchePrezzo);
            this.tabpgGiacche.Controls.Add(this.lblGiaccheMarca);
            this.tabpgGiacche.Location = new System.Drawing.Point(4, 22);
            this.tabpgGiacche.Name = "tabpgGiacche";
            this.tabpgGiacche.Padding = new System.Windows.Forms.Padding(3);
            this.tabpgGiacche.Size = new System.Drawing.Size(892, 395);
            this.tabpgGiacche.TabIndex = 3;
            this.tabpgGiacche.Text = "Giacche";
            this.tabpgGiacche.UseVisualStyleBackColor = true;

            this.tabpgBorse.Controls.Add(this.btnBorseEsportaXml);
            this.tabpgBorse.Controls.Add(this.btnBorseModifica);
            this.tabpgBorse.Controls.Add(this.btnBorseRimuovi);
            this.tabpgBorse.Controls.Add(this.btnBorseAggiungi);
            this.tabpgBorse.Controls.Add(this.dgvBorse);
            this.tabpgBorse.Controls.Add(this.nudBorseIndice);
            this.tabpgBorse.Controls.Add(this.lblBorseIndice);
            this.tabpgBorse.Controls.Add(this.cmbBorseStagione);
            this.tabpgBorse.Controls.Add(this.cmbBorseTaglia);
            this.tabpgBorse.Controls.Add(this.cmbBorseTipologia);
            this.tabpgBorse.Controls.Add(this.lblBorseStagione);
            this.tabpgBorse.Controls.Add(this.lblBorseTaglia);
            this.tabpgBorse.Controls.Add(this.lblBorseTipologia);
            this.tabpgBorse.Controls.Add(this.cmbBorseGenere);
            this.tabpgBorse.Controls.Add(this.txtBorseMateriale);
            this.tabpgBorse.Controls.Add(this.txtBorseColore);
            this.tabpgBorse.Controls.Add(this.nudBorsePrezzo);
            this.tabpgBorse.Controls.Add(this.txtBorseMarca);
            this.tabpgBorse.Controls.Add(this.lblBorseGenere);
            this.tabpgBorse.Controls.Add(this.lblBorseMateriale);
            this.tabpgBorse.Controls.Add(this.lblBorseColore);
            this.tabpgBorse.Controls.Add(this.lblBorsePrezzo);
            this.tabpgBorse.Controls.Add(this.lblBorseMarca);
            this.tabpgBorse.Location = new System.Drawing.Point(4, 22);
            this.tabpgBorse.Name = "tabpgBorse";
            this.tabpgBorse.Padding = new System.Windows.Forms.Padding(3);
            this.tabpgBorse.Size = new System.Drawing.Size(892, 395);
            this.tabpgBorse.TabIndex = 4;
            this.tabpgBorse.Text = "Borse";
            this.tabpgBorse.UseVisualStyleBackColor = true;

            this.lblMaglieMarca.AutoSize = true;
            this.lblMaglieMarca.Location = new System.Drawing.Point(20, 19);
            this.lblMaglieMarca.Name = "lblMaglieMarca";
            this.lblMaglieMarca.Size = new System.Drawing.Size(37, 13);
            this.lblMaglieMarca.TabIndex = 0;
            this.lblMaglieMarca.Text = "Marca";

            this.lblMagliePrezzo.AutoSize = true;
            this.lblMagliePrezzo.Location = new System.Drawing.Point(20, 44);
            this.lblMagliePrezzo.Name = "lblMagliePrezzo";
            this.lblMagliePrezzo.Size = new System.Drawing.Size(39, 13);
            this.lblMagliePrezzo.TabIndex = 1;
            this.lblMagliePrezzo.Text = "Prezzo";

            this.lblMaglieColore.AutoSize = true;
            this.lblMaglieColore.Location = new System.Drawing.Point(20, 71);
            this.lblMaglieColore.Name = "lblMaglieColore";
            this.lblMaglieColore.Size = new System.Drawing.Size(37, 13);
            this.lblMaglieColore.TabIndex = 2;
            this.lblMaglieColore.Text = "Colore";

            this.lblMaglieMateriale.AutoSize = true;
            this.lblMaglieMateriale.Location = new System.Drawing.Point(20, 97);
            this.lblMaglieMateriale.Name = "lblMaglieMateriale";
            this.lblMaglieMateriale.Size = new System.Drawing.Size(50, 13);
            this.lblMaglieMateriale.TabIndex = 3;
            this.lblMaglieMateriale.Text = "Materiale";

            this.lblMaglieGenere.AutoSize = true;
            this.lblMaglieGenere.Location = new System.Drawing.Point(20, 123);
            this.lblMaglieGenere.Name = "lblMaglieGenere";
            this.lblMaglieGenere.Size = new System.Drawing.Size(42, 13);
            this.lblMaglieGenere.TabIndex = 4;
            this.lblMaglieGenere.Text = "Genere";

            this.txtMaglieMarca.Location = new System.Drawing.Point(87, 16);
            this.txtMaglieMarca.Name = "txtMaglieMarca";
            this.txtMaglieMarca.Size = new System.Drawing.Size(121, 20);
            this.txtMaglieMarca.TabIndex = 5;

            this.nudMagliePrezzo.DecimalPlaces = 2;
            this.nudMagliePrezzo.Location = new System.Drawing.Point(87, 42);
            this.nudMagliePrezzo.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudMagliePrezzo.Name = "nudMagliePrezzo";
            this.nudMagliePrezzo.Size = new System.Drawing.Size(121, 20);
            this.nudMagliePrezzo.TabIndex = 6;

            this.txtMaglieColore.Location = new System.Drawing.Point(87, 68);
            this.txtMaglieColore.Name = "txtMaglieColore";
            this.txtMaglieColore.Size = new System.Drawing.Size(121, 20);
            this.txtMaglieColore.TabIndex = 7;

            this.txtMaglieMateriale.Location = new System.Drawing.Point(87, 94);
            this.txtMaglieMateriale.Name = "txtMaglieMateriale";
            this.txtMaglieMateriale.Size = new System.Drawing.Size(121, 20);
            this.txtMaglieMateriale.TabIndex = 8;

            this.cmbMaglieGenere.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaglieGenere.FormattingEnabled = true;
            this.cmbMaglieGenere.Items.AddRange(new object[] {
            "Uomo",
            "Donna",
            "Bambino",
            "Bambina"});
            this.cmbMaglieGenere.Location = new System.Drawing.Point(87, 120);
            this.cmbMaglieGenere.Name = "cmbMaglieGenere";
            this.cmbMaglieGenere.Size = new System.Drawing.Size(121, 21);
            this.cmbMaglieGenere.TabIndex = 9;

            this.lblMaglieTipo.AutoSize = true;
            this.lblMaglieTipo.Location = new System.Drawing.Point(20, 149);
            this.lblMaglieTipo.Name = "lblMaglieTipo";
            this.lblMaglieTipo.Size = new System.Drawing.Size(28, 13);
            this.lblMaglieTipo.TabIndex = 10;
            this.lblMaglieTipo.Text = "Tipo";

            this.lblMaglieTaglia.AutoSize = true;
            this.lblMaglieTaglia.Location = new System.Drawing.Point(20, 174);
            this.lblMaglieTaglia.Name = "lblMaglieTaglia";
            this.lblMaglieTaglia.Size = new System.Drawing.Size(36, 13);
            this.lblMaglieTaglia.TabIndex = 11;
            this.lblMaglieTaglia.Text = "Taglia";

            this.lblMaglieManica.AutoSize = true;
            this.lblMaglieManica.Location = new System.Drawing.Point(20, 199);
            this.lblMaglieManica.Name = "lblMaglieManica";
            this.lblMaglieManica.Size = new System.Drawing.Size(42, 13);
            this.lblMaglieManica.TabIndex = 12;
            this.lblMaglieManica.Text = "Manica";

            this.lblMaglieApertura.AutoSize = true;
            this.lblMaglieApertura.Location = new System.Drawing.Point(20, 224);
            this.lblMaglieApertura.Name = "lblMaglieApertura";
            this.lblMaglieApertura.Size = new System.Drawing.Size(47, 13);
            this.lblMaglieApertura.TabIndex = 13;
            this.lblMaglieApertura.Text = "Apertura";

            this.lblMaglieIndice.AutoSize = true;
            this.lblMaglieIndice.Location = new System.Drawing.Point(20, 248);
            this.lblMaglieIndice.Name = "lblMaglieIndice";
            this.lblMaglieIndice.Size = new System.Drawing.Size(166, 13);
            this.lblMaglieIndice.TabIndex = 14;
            this.lblMaglieIndice.Text = "Indice (per rimozione e modifica)";

            this.cmbMaglieTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaglieTipo.FormattingEnabled = true;
            this.cmbMaglieTipo.Items.AddRange(new object[] {
            "felpa",
            "t-shirt",
            "polo",
            "canotta"});
            this.cmbMaglieTipo.Location = new System.Drawing.Point(87, 146);
            this.cmbMaglieTipo.Name = "cmbMaglieTipo";
            this.cmbMaglieTipo.Size = new System.Drawing.Size(121, 21);
            this.cmbMaglieTipo.TabIndex = 15;

            this.cmbMaglieTaglia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaglieTaglia.FormattingEnabled = true;
            this.cmbMaglieTaglia.Items.AddRange(new object[] {
            "XS",
            "S",
            "M",
            "L",
            "XL",
            "XXL",
            "XXXL"});
            this.cmbMaglieTaglia.Location = new System.Drawing.Point(87, 171);
            this.cmbMaglieTaglia.Name = "cmbMaglieTaglia";
            this.cmbMaglieTaglia.Size = new System.Drawing.Size(121, 21);
            this.cmbMaglieTaglia.TabIndex = 16;

            this.cmbMaglieManica.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaglieManica.FormattingEnabled = true;
            this.cmbMaglieManica.Items.AddRange(new object[] {
            "Lunga",
            "Corta",
            "MezzaManica",
            "Smanicata"});
            this.cmbMaglieManica.Location = new System.Drawing.Point(87, 196);
            this.cmbMaglieManica.Name = "cmbMaglieManica";
            this.cmbMaglieManica.Size = new System.Drawing.Size(121, 21);
            this.cmbMaglieManica.TabIndex = 17;

            this.cmbMaglieApertura.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaglieApertura.FormattingEnabled = true;
            this.cmbMaglieApertura.Items.AddRange(new object[] {
            "Zip",
            "Bottoni",
            "Velcro",
            "Senza"});
            this.cmbMaglieApertura.Location = new System.Drawing.Point(87, 221);
            this.cmbMaglieApertura.Name = "cmbMaglieApertura";
            this.cmbMaglieApertura.Size = new System.Drawing.Size(121, 21);
            this.cmbMaglieApertura.TabIndex = 18;

            this.nudMaglieIndice.Location = new System.Drawing.Point(20, 265);
            this.nudMaglieIndice.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudMaglieIndice.Name = "nudMaglieIndice";
            this.nudMaglieIndice.Size = new System.Drawing.Size(188, 20);
            this.nudMaglieIndice.TabIndex = 19;

            this.dgvMaglie.AllowUserToAddRows = false;
            this.dgvMaglie.AllowUserToDeleteRows = false;
            this.dgvMaglie.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMaglie.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMaglie.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMaglie.Location = new System.Drawing.Point(228, 16);
            this.dgvMaglie.MultiSelect = false;
            this.dgvMaglie.Name = "dgvMaglie";
            this.dgvMaglie.ReadOnly = true;
            this.dgvMaglie.RowHeadersVisible = false;
            this.dgvMaglie.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMaglie.Size = new System.Drawing.Size(648, 363);
            this.dgvMaglie.TabIndex = 20;

            this.btnMaglieAggiungi.BackColor = System.Drawing.Color.SpringGreen;
            this.btnMaglieAggiungi.Location = new System.Drawing.Point(20, 293);
            this.btnMaglieAggiungi.Name = "btnMaglieAggiungi";
            this.btnMaglieAggiungi.Size = new System.Drawing.Size(91, 40);
            this.btnMaglieAggiungi.TabIndex = 21;
            this.btnMaglieAggiungi.Text = "Aggiungi Maglia";
            this.btnMaglieAggiungi.UseVisualStyleBackColor = false;
            this.btnMaglieAggiungi.Click += new System.EventHandler(this.btnMaglieAggiungi_Click);

            this.btnMaglieRimuovi.BackColor = System.Drawing.Color.IndianRed;
            this.btnMaglieRimuovi.Location = new System.Drawing.Point(117, 293);
            this.btnMaglieRimuovi.Name = "btnMaglieRimuovi";
            this.btnMaglieRimuovi.Size = new System.Drawing.Size(91, 40);
            this.btnMaglieRimuovi.TabIndex = 22;
            this.btnMaglieRimuovi.Text = "Rimuovi Maglia";
            this.btnMaglieRimuovi.UseVisualStyleBackColor = false;
            this.btnMaglieRimuovi.Click += new System.EventHandler(this.btnMaglieRimuovi_Click);

            this.btnMaglieModifica.BackColor = System.Drawing.Color.Khaki;
            this.btnMaglieModifica.Location = new System.Drawing.Point(20, 339);
            this.btnMaglieModifica.Name = "btnMaglieModifica";
            this.btnMaglieModifica.Size = new System.Drawing.Size(91, 40);
            this.btnMaglieModifica.TabIndex = 23;
            this.btnMaglieModifica.Text = "Modifica Maglia";
            this.btnMaglieModifica.UseVisualStyleBackColor = false;
            this.btnMaglieModifica.Click += new System.EventHandler(this.btnMaglieModifica_Click);

            this.btnMaglieEsportaXml.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnMaglieEsportaXml.Location = new System.Drawing.Point(117, 339);
            this.btnMaglieEsportaXml.Name = "btnMaglieEsportaXml";
            this.btnMaglieEsportaXml.Size = new System.Drawing.Size(91, 40);
            this.btnMaglieEsportaXml.TabIndex = 24;
            this.btnMaglieEsportaXml.Text = "Esporta XML";
            this.btnMaglieEsportaXml.UseVisualStyleBackColor = false;
            this.btnMaglieEsportaXml.Click += new System.EventHandler(this.btnMaglieEsportaXml_Click);

            this.lblPantaloniMarca.AutoSize = true;
            this.lblPantaloniMarca.Location = new System.Drawing.Point(20, 19);
            this.lblPantaloniMarca.Name = "lblPantaloniMarca";
            this.lblPantaloniMarca.Size = new System.Drawing.Size(37, 13);
            this.lblPantaloniMarca.TabIndex = 0;
            this.lblPantaloniMarca.Text = "Marca";

            this.lblPantaloniPrezzo.AutoSize = true;
            this.lblPantaloniPrezzo.Location = new System.Drawing.Point(20, 44);
            this.lblPantaloniPrezzo.Name = "lblPantaloniPrezzo";
            this.lblPantaloniPrezzo.Size = new System.Drawing.Size(39, 13);
            this.lblPantaloniPrezzo.TabIndex = 1;
            this.lblPantaloniPrezzo.Text = "Prezzo";

            this.lblPantaloniColore.AutoSize = true;
            this.lblPantaloniColore.Location = new System.Drawing.Point(20, 71);
            this.lblPantaloniColore.Name = "lblPantaloniColore";
            this.lblPantaloniColore.Size = new System.Drawing.Size(37, 13);
            this.lblPantaloniColore.TabIndex = 2;
            this.lblPantaloniColore.Text = "Colore";

            this.lblPantaloniMateriale.AutoSize = true;
            this.lblPantaloniMateriale.Location = new System.Drawing.Point(20, 97);
            this.lblPantaloniMateriale.Name = "lblPantaloniMateriale";
            this.lblPantaloniMateriale.Size = new System.Drawing.Size(50, 13);
            this.lblPantaloniMateriale.TabIndex = 3;
            this.lblPantaloniMateriale.Text = "Materiale";

            this.lblPantaloniGenere.AutoSize = true;
            this.lblPantaloniGenere.Location = new System.Drawing.Point(20, 123);
            this.lblPantaloniGenere.Name = "lblPantaloniGenere";
            this.lblPantaloniGenere.Size = new System.Drawing.Size(42, 13);
            this.lblPantaloniGenere.TabIndex = 4;
            this.lblPantaloniGenere.Text = "Genere";

            this.txtPantaloniMarca.Location = new System.Drawing.Point(87, 16);
            this.txtPantaloniMarca.Name = "txtPantaloniMarca";
            this.txtPantaloniMarca.Size = new System.Drawing.Size(121, 20);
            this.txtPantaloniMarca.TabIndex = 5;

            this.nudPantaloniPrezzo.DecimalPlaces = 2;
            this.nudPantaloniPrezzo.Location = new System.Drawing.Point(87, 42);
            this.nudPantaloniPrezzo.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudPantaloniPrezzo.Name = "nudPantaloniPrezzo";
            this.nudPantaloniPrezzo.Size = new System.Drawing.Size(121, 20);
            this.nudPantaloniPrezzo.TabIndex = 6;

            this.txtPantaloniColore.Location = new System.Drawing.Point(87, 68);
            this.txtPantaloniColore.Name = "txtPantaloniColore";
            this.txtPantaloniColore.Size = new System.Drawing.Size(121, 20);
            this.txtPantaloniColore.TabIndex = 7;

            this.txtPantaloniMateriale.Location = new System.Drawing.Point(87, 94);
            this.txtPantaloniMateriale.Name = "txtPantaloniMateriale";
            this.txtPantaloniMateriale.Size = new System.Drawing.Size(121, 20);
            this.txtPantaloniMateriale.TabIndex = 8;

            this.cmbPantaloniGenere.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPantaloniGenere.FormattingEnabled = true;
            this.cmbPantaloniGenere.Items.AddRange(new object[] {
            "Uomo",
            "Donna",
            "Bambino",
            "Bambina"});
            this.cmbPantaloniGenere.Location = new System.Drawing.Point(87, 120);
            this.cmbPantaloniGenere.Name = "cmbPantaloniGenere";
            this.cmbPantaloniGenere.Size = new System.Drawing.Size(121, 21);
            this.cmbPantaloniGenere.TabIndex = 9;

            this.lblPantaloniTipo.AutoSize = true;
            this.lblPantaloniTipo.Location = new System.Drawing.Point(20, 149);
            this.lblPantaloniTipo.Name = "lblPantaloniTipo";
            this.lblPantaloniTipo.Size = new System.Drawing.Size(28, 13);
            this.lblPantaloniTipo.TabIndex = 10;
            this.lblPantaloniTipo.Text = "Tipo";

            this.lblPantaloniTaglia.AutoSize = true;
            this.lblPantaloniTaglia.Location = new System.Drawing.Point(20, 174);
            this.lblPantaloniTaglia.Name = "lblPantaloniTaglia";
            this.lblPantaloniTaglia.Size = new System.Drawing.Size(36, 13);
            this.lblPantaloniTaglia.TabIndex = 11;
            this.lblPantaloniTaglia.Text = "Taglia";

            this.lblPantaloniLunghezza.AutoSize = true;
            this.lblPantaloniLunghezza.Location = new System.Drawing.Point(20, 199);
            this.lblPantaloniLunghezza.Name = "lblPantaloniLunghezza";
            this.lblPantaloniLunghezza.Size = new System.Drawing.Size(59, 13);
            this.lblPantaloniLunghezza.TabIndex = 12;
            this.lblPantaloniLunghezza.Text = "Lunghezza";

            this.lblPantaloniVestibilita.AutoSize = true;
            this.lblPantaloniVestibilita.Location = new System.Drawing.Point(20, 224);
            this.lblPantaloniVestibilita.Name = "lblPantaloniVestibilita";
            this.lblPantaloniVestibilita.Size = new System.Drawing.Size(51, 13);
            this.lblPantaloniVestibilita.TabIndex = 13;
            this.lblPantaloniVestibilita.Text = "Vestibilità";

            this.lblPantaloniIndice.AutoSize = true;
            this.lblPantaloniIndice.Location = new System.Drawing.Point(20, 248);
            this.lblPantaloniIndice.Name = "lblPantaloniIndice";
            this.lblPantaloniIndice.Size = new System.Drawing.Size(166, 13);
            this.lblPantaloniIndice.TabIndex = 14;
            this.lblPantaloniIndice.Text = "Indice (per rimozione e modifica)";

            this.cmbPantaloniTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPantaloniTipo.FormattingEnabled = true;
            this.cmbPantaloniTipo.Items.AddRange(new object[] {
            "jeans",
            "felpati",
            "leggins",
            "classici"});
            this.cmbPantaloniTipo.Location = new System.Drawing.Point(87, 146);
            this.cmbPantaloniTipo.Name = "cmbPantaloniTipo";
            this.cmbPantaloniTipo.Size = new System.Drawing.Size(121, 21);
            this.cmbPantaloniTipo.TabIndex = 15;

            this.cmbPantaloniTaglia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPantaloniTaglia.FormattingEnabled = true;
            this.cmbPantaloniTaglia.Items.AddRange(new object[] {
            "44",
            "46",
            "48",
            "50",
            "52",
            "54",
            "56",
            "58",
            "60"});
            this.cmbPantaloniTaglia.Location = new System.Drawing.Point(87, 171);
            this.cmbPantaloniTaglia.Name = "cmbPantaloniTaglia";
            this.cmbPantaloniTaglia.Size = new System.Drawing.Size(121, 21);
            this.cmbPantaloniTaglia.TabIndex = 16;

            this.cmbPantaloniLunghezza.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPantaloniLunghezza.FormattingEnabled = true;
            this.cmbPantaloniLunghezza.Items.AddRange(new object[] {
            "lunghi",
            "corti",
            "pinocchietti"});
            this.cmbPantaloniLunghezza.Location = new System.Drawing.Point(87, 196);
            this.cmbPantaloniLunghezza.Name = "cmbPantaloniLunghezza";
            this.cmbPantaloniLunghezza.Size = new System.Drawing.Size(121, 21);
            this.cmbPantaloniLunghezza.TabIndex = 17;

            this.cmbPantaloniVestibilita.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPantaloniVestibilita.FormattingEnabled = true;
            this.cmbPantaloniVestibilita.Items.AddRange(new object[] {
            "slim",
            "skinny"});
            this.cmbPantaloniVestibilita.Location = new System.Drawing.Point(87, 221);
            this.cmbPantaloniVestibilita.Name = "cmbPantaloniVestibilita";
            this.cmbPantaloniVestibilita.Size = new System.Drawing.Size(121, 21);
            this.cmbPantaloniVestibilita.TabIndex = 18;

            this.nudPantaloniIndice.Location = new System.Drawing.Point(20, 265);
            this.nudPantaloniIndice.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudPantaloniIndice.Name = "nudPantaloniIndice";
            this.nudPantaloniIndice.Size = new System.Drawing.Size(188, 20);
            this.nudPantaloniIndice.TabIndex = 19;

            this.dgvPantaloni.AllowUserToAddRows = false;
            this.dgvPantaloni.AllowUserToDeleteRows = false;
            this.dgvPantaloni.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPantaloni.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPantaloni.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPantaloni.Location = new System.Drawing.Point(228, 16);
            this.dgvPantaloni.MultiSelect = false;
            this.dgvPantaloni.Name = "dgvPantaloni";
            this.dgvPantaloni.ReadOnly = true;
            this.dgvPantaloni.RowHeadersVisible = false;
            this.dgvPantaloni.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPantaloni.Size = new System.Drawing.Size(648, 363);
            this.dgvPantaloni.TabIndex = 20;

            this.btnPantaloniAggiungi.BackColor = System.Drawing.Color.SpringGreen;
            this.btnPantaloniAggiungi.Location = new System.Drawing.Point(20, 293);
            this.btnPantaloniAggiungi.Name = "btnPantaloniAggiungi";
            this.btnPantaloniAggiungi.Size = new System.Drawing.Size(91, 40);
            this.btnPantaloniAggiungi.TabIndex = 21;
            this.btnPantaloniAggiungi.Text = "Aggiungi Pantalone";
            this.btnPantaloniAggiungi.UseVisualStyleBackColor = false;
            this.btnPantaloniAggiungi.Click += new System.EventHandler(this.btnPantaloniAggiungi_Click);

            this.btnPantaloniRimuovi.BackColor = System.Drawing.Color.IndianRed;
            this.btnPantaloniRimuovi.Location = new System.Drawing.Point(117, 293);
            this.btnPantaloniRimuovi.Name = "btnPantaloniRimuovi";
            this.btnPantaloniRimuovi.Size = new System.Drawing.Size(91, 40);
            this.btnPantaloniRimuovi.TabIndex = 22;
            this.btnPantaloniRimuovi.Text = "Rimuovi Pantalone";
            this.btnPantaloniRimuovi.UseVisualStyleBackColor = false;
            this.btnPantaloniRimuovi.Click += new System.EventHandler(this.btnPantaloniRimuovi_Click);

            this.btnPantaloniModifica.BackColor = System.Drawing.Color.Khaki;
            this.btnPantaloniModifica.Location = new System.Drawing.Point(20, 339);
            this.btnPantaloniModifica.Name = "btnPantaloniModifica";
            this.btnPantaloniModifica.Size = new System.Drawing.Size(91, 40);
            this.btnPantaloniModifica.TabIndex = 23;
            this.btnPantaloniModifica.Text = "Modifica Pantalone";
            this.btnPantaloniModifica.UseVisualStyleBackColor = false;
            this.btnPantaloniModifica.Click += new System.EventHandler(this.btnPantaloniModifica_Click);

            this.btnPantaloniEsportaXml.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnPantaloniEsportaXml.Location = new System.Drawing.Point(117, 339);
            this.btnPantaloniEsportaXml.Name = "btnPantaloniEsportaXml";
            this.btnPantaloniEsportaXml.Size = new System.Drawing.Size(91, 40);
            this.btnPantaloniEsportaXml.TabIndex = 24;
            this.btnPantaloniEsportaXml.Text = "Esporta XML";
            this.btnPantaloniEsportaXml.UseVisualStyleBackColor = false;
            this.btnPantaloniEsportaXml.Click += new System.EventHandler(this.btnPantaloniEsportaXml_Click);

            this.lblScarpeMarca.AutoSize = true;
            this.lblScarpeMarca.Location = new System.Drawing.Point(20, 19);
            this.lblScarpeMarca.Name = "lblScarpeMarca";
            this.lblScarpeMarca.Size = new System.Drawing.Size(37, 13);
            this.lblScarpeMarca.TabIndex = 0;
            this.lblScarpeMarca.Text = "Marca";

            this.lblScarpePrezzo.AutoSize = true;
            this.lblScarpePrezzo.Location = new System.Drawing.Point(20, 44);
            this.lblScarpePrezzo.Name = "lblScarpePrezzo";
            this.lblScarpePrezzo.Size = new System.Drawing.Size(39, 13);
            this.lblScarpePrezzo.TabIndex = 1;
            this.lblScarpePrezzo.Text = "Prezzo";

            this.lblScarpeColore.AutoSize = true;
            this.lblScarpeColore.Location = new System.Drawing.Point(20, 71);
            this.lblScarpeColore.Name = "lblScarpeColore";
            this.lblScarpeColore.Size = new System.Drawing.Size(37, 13);
            this.lblScarpeColore.TabIndex = 2;
            this.lblScarpeColore.Text = "Colore";

            this.lblScarpeMateriale.AutoSize = true;
            this.lblScarpeMateriale.Location = new System.Drawing.Point(20, 97);
            this.lblScarpeMateriale.Name = "lblScarpeMateriale";
            this.lblScarpeMateriale.Size = new System.Drawing.Size(50, 13);
            this.lblScarpeMateriale.TabIndex = 3;
            this.lblScarpeMateriale.Text = "Materiale";

            this.lblScarpeGenere.AutoSize = true;
            this.lblScarpeGenere.Location = new System.Drawing.Point(20, 123);
            this.lblScarpeGenere.Name = "lblScarpeGenere";
            this.lblScarpeGenere.Size = new System.Drawing.Size(42, 13);
            this.lblScarpeGenere.TabIndex = 4;
            this.lblScarpeGenere.Text = "Genere";

            this.txtScarpeMarca.Location = new System.Drawing.Point(87, 16);
            this.txtScarpeMarca.Name = "txtScarpeMarca";
            this.txtScarpeMarca.Size = new System.Drawing.Size(121, 20);
            this.txtScarpeMarca.TabIndex = 5;

            this.nudScarpePrezzo.DecimalPlaces = 2;
            this.nudScarpePrezzo.Location = new System.Drawing.Point(87, 42);
            this.nudScarpePrezzo.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudScarpePrezzo.Name = "nudScarpePrezzo";
            this.nudScarpePrezzo.Size = new System.Drawing.Size(121, 20);
            this.nudScarpePrezzo.TabIndex = 6;

            this.txtScarpeColore.Location = new System.Drawing.Point(87, 68);
            this.txtScarpeColore.Name = "txtScarpeColore";
            this.txtScarpeColore.Size = new System.Drawing.Size(121, 20);
            this.txtScarpeColore.TabIndex = 7;

            this.txtScarpeMateriale.Location = new System.Drawing.Point(87, 94);
            this.txtScarpeMateriale.Name = "txtScarpeMateriale";
            this.txtScarpeMateriale.Size = new System.Drawing.Size(121, 20);
            this.txtScarpeMateriale.TabIndex = 8;

            this.cmbScarpeGenere.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbScarpeGenere.FormattingEnabled = true;
            this.cmbScarpeGenere.Items.AddRange(new object[] {
            "Uomo",
            "Donna",
            "Bambino",
            "Bambina"});
            this.cmbScarpeGenere.Location = new System.Drawing.Point(87, 120);
            this.cmbScarpeGenere.Name = "cmbScarpeGenere";
            this.cmbScarpeGenere.Size = new System.Drawing.Size(121, 21);
            this.cmbScarpeGenere.TabIndex = 9;

            this.lblScarpeTipologia.AutoSize = true;
            this.lblScarpeTipologia.Location = new System.Drawing.Point(20, 149);
            this.lblScarpeTipologia.Name = "lblScarpeTipologia";
            this.lblScarpeTipologia.Size = new System.Drawing.Size(50, 13);
            this.lblScarpeTipologia.TabIndex = 10;
            this.lblScarpeTipologia.Text = "Tipologia";

            this.lblScarpeTaglia.AutoSize = true;
            this.lblScarpeTaglia.Location = new System.Drawing.Point(20, 174);
            this.lblScarpeTaglia.Name = "lblScarpeTaglia";
            this.lblScarpeTaglia.Size = new System.Drawing.Size(44, 13);
            this.lblScarpeTaglia.TabIndex = 11;
            this.lblScarpeTaglia.Text = "Numero";

            this.lblScarpeApertura.AutoSize = true;
            this.lblScarpeApertura.Location = new System.Drawing.Point(20, 199);
            this.lblScarpeApertura.Name = "lblScarpeApertura";
            this.lblScarpeApertura.Size = new System.Drawing.Size(47, 13);
            this.lblScarpeApertura.TabIndex = 12;
            this.lblScarpeApertura.Text = "Apertura";

            this.lblScarpeSuola.AutoSize = true;
            this.lblScarpeSuola.Location = new System.Drawing.Point(20, 224);
            this.lblScarpeSuola.Name = "lblScarpeSuola";
            this.lblScarpeSuola.Size = new System.Drawing.Size(34, 13);
            this.lblScarpeSuola.TabIndex = 13;
            this.lblScarpeSuola.Text = "Suola";

            this.lblScarpeIndice.AutoSize = true;
            this.lblScarpeIndice.Location = new System.Drawing.Point(20, 248);
            this.lblScarpeIndice.Name = "lblScarpeIndice";
            this.lblScarpeIndice.Size = new System.Drawing.Size(166, 13);
            this.lblScarpeIndice.TabIndex = 14;
            this.lblScarpeIndice.Text = "Indice (per rimozione e modifica)";

            this.cmbScarpeTipologia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbScarpeTipologia.FormattingEnabled = true;
            this.cmbScarpeTipologia.Items.AddRange(new object[] {
            "sandali",
            "da ginnastica",
            "mocassini",
            "stivali",
            "ciabatte"});
            this.cmbScarpeTipologia.Location = new System.Drawing.Point(87, 146);
            this.cmbScarpeTipologia.Name = "cmbScarpeTipologia";
            this.cmbScarpeTipologia.Size = new System.Drawing.Size(121, 21);
            this.cmbScarpeTipologia.TabIndex = 15;

            this.nudScarpeTaglia.Location = new System.Drawing.Point(87, 171);
            this.nudScarpeTaglia.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.nudScarpeTaglia.Minimum = new decimal(new int[] { 18, 0, 0, 0 });
            this.nudScarpeTaglia.Name = "nudScarpeTaglia";
            this.nudScarpeTaglia.Size = new System.Drawing.Size(121, 20);
            this.nudScarpeTaglia.TabIndex = 16;
            this.nudScarpeTaglia.Value = new decimal(new int[] { 18, 0, 0, 0 });

            this.cmbScarpeApertura.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbScarpeApertura.FormattingEnabled = true;
            this.cmbScarpeApertura.Items.AddRange(new object[] {
            "lacci",
            "velcro",
            "zip",
            "aperte"});
            this.cmbScarpeApertura.Location = new System.Drawing.Point(87, 196);
            this.cmbScarpeApertura.Name = "cmbScarpeApertura";
            this.cmbScarpeApertura.Size = new System.Drawing.Size(121, 21);
            this.cmbScarpeApertura.TabIndex = 17;

            this.cmbScarpeSuola.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbScarpeSuola.FormattingEnabled = true;
            this.cmbScarpeSuola.Items.AddRange(new object[] {
            "cuoio",
            "gomma",
            "plastica",
            "legno"});
            this.cmbScarpeSuola.Location = new System.Drawing.Point(87, 221);
            this.cmbScarpeSuola.Name = "cmbScarpeSuola";
            this.cmbScarpeSuola.Size = new System.Drawing.Size(121, 21);
            this.cmbScarpeSuola.TabIndex = 18;

            this.nudScarpeIndice.Location = new System.Drawing.Point(20, 265);
            this.nudScarpeIndice.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudScarpeIndice.Name = "nudScarpeIndice";
            this.nudScarpeIndice.Size = new System.Drawing.Size(188, 20);
            this.nudScarpeIndice.TabIndex = 19;

            this.dgvScarpe.AllowUserToAddRows = false;
            this.dgvScarpe.AllowUserToDeleteRows = false;
            this.dgvScarpe.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvScarpe.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvScarpe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvScarpe.Location = new System.Drawing.Point(228, 16);
            this.dgvScarpe.MultiSelect = false;
            this.dgvScarpe.Name = "dgvScarpe";
            this.dgvScarpe.ReadOnly = true;
            this.dgvScarpe.RowHeadersVisible = false;
            this.dgvScarpe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvScarpe.Size = new System.Drawing.Size(648, 363);
            this.dgvScarpe.TabIndex = 20;

            this.btnScarpeAggiungi.BackColor = System.Drawing.Color.SpringGreen;
            this.btnScarpeAggiungi.Location = new System.Drawing.Point(20, 293);
            this.btnScarpeAggiungi.Name = "btnScarpeAggiungi";
            this.btnScarpeAggiungi.Size = new System.Drawing.Size(91, 40);
            this.btnScarpeAggiungi.TabIndex = 21;
            this.btnScarpeAggiungi.Text = "Aggiungi Scarpa";
            this.btnScarpeAggiungi.UseVisualStyleBackColor = false;
            this.btnScarpeAggiungi.Click += new System.EventHandler(this.btnScarpeAggiungi_Click);

            this.btnScarpeRimuovi.BackColor = System.Drawing.Color.IndianRed;
            this.btnScarpeRimuovi.Location = new System.Drawing.Point(117, 293);
            this.btnScarpeRimuovi.Name = "btnScarpeRimuovi";
            this.btnScarpeRimuovi.Size = new System.Drawing.Size(91, 40);
            this.btnScarpeRimuovi.TabIndex = 22;
            this.btnScarpeRimuovi.Text = "Rimuovi Scarpa";
            this.btnScarpeRimuovi.UseVisualStyleBackColor = false;
            this.btnScarpeRimuovi.Click += new System.EventHandler(this.btnScarpeRimuovi_Click);

            this.btnScarpeModifica.BackColor = System.Drawing.Color.Khaki;
            this.btnScarpeModifica.Location = new System.Drawing.Point(20, 339);
            this.btnScarpeModifica.Name = "btnScarpeModifica";
            this.btnScarpeModifica.Size = new System.Drawing.Size(91, 40);
            this.btnScarpeModifica.TabIndex = 23;
            this.btnScarpeModifica.Text = "Modifica Scarpa";
            this.btnScarpeModifica.UseVisualStyleBackColor = false;
            this.btnScarpeModifica.Click += new System.EventHandler(this.btnScarpeModifica_Click);

            this.btnScarpeEsportaXml.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnScarpeEsportaXml.Location = new System.Drawing.Point(117, 339);
            this.btnScarpeEsportaXml.Name = "btnScarpeEsportaXml";
            this.btnScarpeEsportaXml.Size = new System.Drawing.Size(91, 40);
            this.btnScarpeEsportaXml.TabIndex = 24;
            this.btnScarpeEsportaXml.Text = "Esporta XML";
            this.btnScarpeEsportaXml.UseVisualStyleBackColor = false;
            this.btnScarpeEsportaXml.Click += new System.EventHandler(this.btnScarpeEsportaXml_Click);

            this.lblGiaccheMarca.AutoSize = true;
            this.lblGiaccheMarca.Location = new System.Drawing.Point(20, 19);
            this.lblGiaccheMarca.Name = "lblGiaccheMarca";
            this.lblGiaccheMarca.Size = new System.Drawing.Size(37, 13);
            this.lblGiaccheMarca.TabIndex = 0;
            this.lblGiaccheMarca.Text = "Marca";

            this.lblGiacchePrezzo.AutoSize = true;
            this.lblGiacchePrezzo.Location = new System.Drawing.Point(20, 44);
            this.lblGiacchePrezzo.Name = "lblGiacchePrezzo";
            this.lblGiacchePrezzo.Size = new System.Drawing.Size(39, 13);
            this.lblGiacchePrezzo.TabIndex = 1;
            this.lblGiacchePrezzo.Text = "Prezzo";

            this.lblGiaccheColore.AutoSize = true;
            this.lblGiaccheColore.Location = new System.Drawing.Point(20, 71);
            this.lblGiaccheColore.Name = "lblGiaccheColore";
            this.lblGiaccheColore.Size = new System.Drawing.Size(37, 13);
            this.lblGiaccheColore.TabIndex = 2;
            this.lblGiaccheColore.Text = "Colore";

            this.lblGiaccheMateriale.AutoSize = true;
            this.lblGiaccheMateriale.Location = new System.Drawing.Point(20, 97);
            this.lblGiaccheMateriale.Name = "lblGiaccheMateriale";
            this.lblGiaccheMateriale.Size = new System.Drawing.Size(50, 13);
            this.lblGiaccheMateriale.TabIndex = 3;
            this.lblGiaccheMateriale.Text = "Materiale";

            this.lblGiaccheGenere.AutoSize = true;
            this.lblGiaccheGenere.Location = new System.Drawing.Point(20, 123);
            this.lblGiaccheGenere.Name = "lblGiaccheGenere";
            this.lblGiaccheGenere.Size = new System.Drawing.Size(42, 13);
            this.lblGiaccheGenere.TabIndex = 4;
            this.lblGiaccheGenere.Text = "Genere";

            this.txtGiaccheMarca.Location = new System.Drawing.Point(87, 16);
            this.txtGiaccheMarca.Name = "txtGiaccheMarca";
            this.txtGiaccheMarca.Size = new System.Drawing.Size(121, 20);
            this.txtGiaccheMarca.TabIndex = 5;

            this.nudGiacchePrezzo.DecimalPlaces = 2;
            this.nudGiacchePrezzo.Location = new System.Drawing.Point(87, 42);
            this.nudGiacchePrezzo.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudGiacchePrezzo.Name = "nudGiacchePrezzo";
            this.nudGiacchePrezzo.Size = new System.Drawing.Size(121, 20);
            this.nudGiacchePrezzo.TabIndex = 6;

            this.txtGiaccheColore.Location = new System.Drawing.Point(87, 68);
            this.txtGiaccheColore.Name = "txtGiaccheColore";
            this.txtGiaccheColore.Size = new System.Drawing.Size(121, 20);
            this.txtGiaccheColore.TabIndex = 7;

            this.txtGiaccheMateriale.Location = new System.Drawing.Point(87, 94);
            this.txtGiaccheMateriale.Name = "txtGiaccheMateriale";
            this.txtGiaccheMateriale.Size = new System.Drawing.Size(121, 20);
            this.txtGiaccheMateriale.TabIndex = 8;

            this.cmbGiaccheGenere.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGiaccheGenere.FormattingEnabled = true;
            this.cmbGiaccheGenere.Items.AddRange(new object[] {
            "Uomo",
            "Donna",
            "Bambino",
            "Bambina"});
            this.cmbGiaccheGenere.Location = new System.Drawing.Point(87, 120);
            this.cmbGiaccheGenere.Name = "cmbGiaccheGenere";
            this.cmbGiaccheGenere.Size = new System.Drawing.Size(121, 21);
            this.cmbGiaccheGenere.TabIndex = 9;

            this.lblGiaccheTipologia.AutoSize = true;
            this.lblGiaccheTipologia.Location = new System.Drawing.Point(20, 149);
            this.lblGiaccheTipologia.Name = "lblGiaccheTipologia";
            this.lblGiaccheTipologia.Size = new System.Drawing.Size(50, 13);
            this.lblGiaccheTipologia.TabIndex = 10;
            this.lblGiaccheTipologia.Text = "Tipologia";

            this.lblGiaccheTaglia.AutoSize = true;
            this.lblGiaccheTaglia.Location = new System.Drawing.Point(20, 174);
            this.lblGiaccheTaglia.Name = "lblGiaccheTaglia";
            this.lblGiaccheTaglia.Size = new System.Drawing.Size(36, 13);
            this.lblGiaccheTaglia.TabIndex = 11;
            this.lblGiaccheTaglia.Text = "Taglia";

            this.lblGiaccheStagione.AutoSize = true;
            this.lblGiaccheStagione.Location = new System.Drawing.Point(20, 199);
            this.lblGiaccheStagione.Name = "lblGiaccheStagione";
            this.lblGiaccheStagione.Size = new System.Drawing.Size(49, 13);
            this.lblGiaccheStagione.TabIndex = 12;
            this.lblGiaccheStagione.Text = "Stagione";

            this.lblGiaccheIndice.AutoSize = true;
            this.lblGiaccheIndice.Location = new System.Drawing.Point(20, 248);
            this.lblGiaccheIndice.Name = "lblGiaccheIndice";
            this.lblGiaccheIndice.Size = new System.Drawing.Size(166, 13);
            this.lblGiaccheIndice.TabIndex = 13;
            this.lblGiaccheIndice.Text = "Indice (per rimozione e modifica)";

            this.cmbGiaccheTipologia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGiaccheTipologia.FormattingEnabled = true;
            this.cmbGiaccheTipologia.Items.AddRange(new object[] {
            "impermeabile",
            "piumino",
            "giacca",
            "kway",
            "giubbotto",
            "cappotto"});
            this.cmbGiaccheTipologia.Location = new System.Drawing.Point(87, 146);
            this.cmbGiaccheTipologia.Name = "cmbGiaccheTipologia";
            this.cmbGiaccheTipologia.Size = new System.Drawing.Size(121, 21);
            this.cmbGiaccheTipologia.TabIndex = 14;

            this.cmbGiaccheTaglia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGiaccheTaglia.FormattingEnabled = true;
            this.cmbGiaccheTaglia.Items.AddRange(new object[] {
            "XS",
            "S",
            "M",
            "L",
            "XL",
            "XXL",
            "XXXL"});
            this.cmbGiaccheTaglia.Location = new System.Drawing.Point(87, 171);
            this.cmbGiaccheTaglia.Name = "cmbGiaccheTaglia";
            this.cmbGiaccheTaglia.Size = new System.Drawing.Size(121, 21);
            this.cmbGiaccheTaglia.TabIndex = 15;

            this.cmbGiaccheStagione.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGiaccheStagione.FormattingEnabled = true;
            this.cmbGiaccheStagione.Items.AddRange(new object[] {
            "invernale",
            "estivo",
            "primaverile"});
            this.cmbGiaccheStagione.Location = new System.Drawing.Point(87, 196);
            this.cmbGiaccheStagione.Name = "cmbGiaccheStagione";
            this.cmbGiaccheStagione.Size = new System.Drawing.Size(121, 21);
            this.cmbGiaccheStagione.TabIndex = 16;

            this.nudGiaccheIndice.Location = new System.Drawing.Point(20, 265);
            this.nudGiaccheIndice.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudGiaccheIndice.Name = "nudGiaccheIndice";
            this.nudGiaccheIndice.Size = new System.Drawing.Size(188, 20);
            this.nudGiaccheIndice.TabIndex = 17;

            this.dgvGiacche.AllowUserToAddRows = false;
            this.dgvGiacche.AllowUserToDeleteRows = false;
            this.dgvGiacche.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvGiacche.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGiacche.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGiacche.Location = new System.Drawing.Point(228, 16);
            this.dgvGiacche.MultiSelect = false;
            this.dgvGiacche.Name = "dgvGiacche";
            this.dgvGiacche.ReadOnly = true;
            this.dgvGiacche.RowHeadersVisible = false;
            this.dgvGiacche.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGiacche.Size = new System.Drawing.Size(648, 363);
            this.dgvGiacche.TabIndex = 18;

            this.btnGiaccheAggiungi.BackColor = System.Drawing.Color.SpringGreen;
            this.btnGiaccheAggiungi.Location = new System.Drawing.Point(20, 293);
            this.btnGiaccheAggiungi.Name = "btnGiaccheAggiungi";
            this.btnGiaccheAggiungi.Size = new System.Drawing.Size(91, 40);
            this.btnGiaccheAggiungi.TabIndex = 19;
            this.btnGiaccheAggiungi.Text = "Aggiungi Giacca";
            this.btnGiaccheAggiungi.UseVisualStyleBackColor = false;
            this.btnGiaccheAggiungi.Click += new System.EventHandler(this.btnGiaccheAggiungi_Click);

            this.btnGiaccheRimuovi.BackColor = System.Drawing.Color.IndianRed;
            this.btnGiaccheRimuovi.Location = new System.Drawing.Point(117, 293);
            this.btnGiaccheRimuovi.Name = "btnGiaccheRimuovi";
            this.btnGiaccheRimuovi.Size = new System.Drawing.Size(91, 40);
            this.btnGiaccheRimuovi.TabIndex = 20;
            this.btnGiaccheRimuovi.Text = "Rimuovi Giacca";
            this.btnGiaccheRimuovi.UseVisualStyleBackColor = false;
            this.btnGiaccheRimuovi.Click += new System.EventHandler(this.btnGiaccheRimuovi_Click);

            this.btnGiaccheModifica.BackColor = System.Drawing.Color.Khaki;
            this.btnGiaccheModifica.Location = new System.Drawing.Point(20, 339);
            this.btnGiaccheModifica.Name = "btnGiaccheModifica";
            this.btnGiaccheModifica.Size = new System.Drawing.Size(91, 40);
            this.btnGiaccheModifica.TabIndex = 21;
            this.btnGiaccheModifica.Text = "Modifica Giacca";
            this.btnGiaccheModifica.UseVisualStyleBackColor = false;
            this.btnGiaccheModifica.Click += new System.EventHandler(this.btnGiaccheModifica_Click);

            this.btnGiaccheEsportaXml.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnGiaccheEsportaXml.Location = new System.Drawing.Point(117, 339);
            this.btnGiaccheEsportaXml.Name = "btnGiaccheEsportaXml";
            this.btnGiaccheEsportaXml.Size = new System.Drawing.Size(91, 40);
            this.btnGiaccheEsportaXml.TabIndex = 22;
            this.btnGiaccheEsportaXml.Text = "Esporta XML";
            this.btnGiaccheEsportaXml.UseVisualStyleBackColor = false;
            this.btnGiaccheEsportaXml.Click += new System.EventHandler(this.btnGiaccheEsportaXml_Click);

            this.lblBorseMarca.AutoSize = true;
            this.lblBorseMarca.Location = new System.Drawing.Point(20, 19);
            this.lblBorseMarca.Name = "lblBorseMarca";
            this.lblBorseMarca.Size = new System.Drawing.Size(37, 13);
            this.lblBorseMarca.TabIndex = 0;
            this.lblBorseMarca.Text = "Marca";

            this.lblBorsePrezzo.AutoSize = true;
            this.lblBorsePrezzo.Location = new System.Drawing.Point(20, 44);
            this.lblBorsePrezzo.Name = "lblBorsePrezzo";
            this.lblBorsePrezzo.Size = new System.Drawing.Size(39, 13);
            this.lblBorsePrezzo.TabIndex = 1;
            this.lblBorsePrezzo.Text = "Prezzo";

            this.lblBorseColore.AutoSize = true;
            this.lblBorseColore.Location = new System.Drawing.Point(20, 71);
            this.lblBorseColore.Name = "lblBorseColore";
            this.lblBorseColore.Size = new System.Drawing.Size(37, 13);
            this.lblBorseColore.TabIndex = 2;
            this.lblBorseColore.Text = "Colore";

            this.lblBorseMateriale.AutoSize = true;
            this.lblBorseMateriale.Location = new System.Drawing.Point(20, 97);
            this.lblBorseMateriale.Name = "lblBorseMateriale";
            this.lblBorseMateriale.Size = new System.Drawing.Size(50, 13);
            this.lblBorseMateriale.TabIndex = 3;
            this.lblBorseMateriale.Text = "Materiale";

            this.lblBorseGenere.AutoSize = true;
            this.lblBorseGenere.Location = new System.Drawing.Point(20, 123);
            this.lblBorseGenere.Name = "lblBorseGenere";
            this.lblBorseGenere.Size = new System.Drawing.Size(42, 13);
            this.lblBorseGenere.TabIndex = 4;
            this.lblBorseGenere.Text = "Genere";

            this.txtBorseMarca.Location = new System.Drawing.Point(87, 16);
            this.txtBorseMarca.Name = "txtBorseMarca";
            this.txtBorseMarca.Size = new System.Drawing.Size(121, 20);
            this.txtBorseMarca.TabIndex = 5;

            this.nudBorsePrezzo.DecimalPlaces = 2;
            this.nudBorsePrezzo.Location = new System.Drawing.Point(87, 42);
            this.nudBorsePrezzo.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudBorsePrezzo.Name = "nudBorsePrezzo";
            this.nudBorsePrezzo.Size = new System.Drawing.Size(121, 20);
            this.nudBorsePrezzo.TabIndex = 6;

            this.txtBorseColore.Location = new System.Drawing.Point(87, 68);
            this.txtBorseColore.Name = "txtBorseColore";
            this.txtBorseColore.Size = new System.Drawing.Size(121, 20);
            this.txtBorseColore.TabIndex = 7;

            this.txtBorseMateriale.Location = new System.Drawing.Point(87, 94);
            this.txtBorseMateriale.Name = "txtBorseMateriale";
            this.txtBorseMateriale.Size = new System.Drawing.Size(121, 20);
            this.txtBorseMateriale.TabIndex = 8;

            this.cmbBorseGenere.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBorseGenere.FormattingEnabled = true;
            this.cmbBorseGenere.Items.AddRange(new object[] {
            "Uomo",
            "Donna",
            "Bambino",
            "Bambina"});
            this.cmbBorseGenere.Location = new System.Drawing.Point(87, 120);
            this.cmbBorseGenere.Name = "cmbBorseGenere";
            this.cmbBorseGenere.Size = new System.Drawing.Size(121, 21);
            this.cmbBorseGenere.TabIndex = 9;

            this.lblBorseTipologia.AutoSize = true;
            this.lblBorseTipologia.Location = new System.Drawing.Point(20, 149);
            this.lblBorseTipologia.Name = "lblBorseTipologia";
            this.lblBorseTipologia.Size = new System.Drawing.Size(50, 13);
            this.lblBorseTipologia.TabIndex = 10;
            this.lblBorseTipologia.Text = "Tipologia";

            this.lblBorseTaglia.AutoSize = true;
            this.lblBorseTaglia.Location = new System.Drawing.Point(20, 174);
            this.lblBorseTaglia.Name = "lblBorseTaglia";
            this.lblBorseTaglia.Size = new System.Drawing.Size(36, 13);
            this.lblBorseTaglia.TabIndex = 11;
            this.lblBorseTaglia.Text = "Taglia";

            this.lblBorseStagione.AutoSize = true;
            this.lblBorseStagione.Location = new System.Drawing.Point(20, 199);
            this.lblBorseStagione.Name = "lblBorseStagione";
            this.lblBorseStagione.Size = new System.Drawing.Size(49, 13);
            this.lblBorseStagione.TabIndex = 12;
            this.lblBorseStagione.Text = "Stagione";

            this.lblBorseIndice.AutoSize = true;
            this.lblBorseIndice.Location = new System.Drawing.Point(20, 248);
            this.lblBorseIndice.Name = "lblBorseIndice";
            this.lblBorseIndice.Size = new System.Drawing.Size(166, 13);
            this.lblBorseIndice.TabIndex = 13;
            this.lblBorseIndice.Text = "Indice (per rimozione e modifica)";

            this.cmbBorseTipologia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBorseTipologia.FormattingEnabled = true;
            this.cmbBorseTipologia.Items.AddRange(new object[] {
            "tracolla",
            "zainetto",
            "marsupio",
            "pochette"});
            this.cmbBorseTipologia.Location = new System.Drawing.Point(87, 146);
            this.cmbBorseTipologia.Name = "cmbBorseTipologia";
            this.cmbBorseTipologia.Size = new System.Drawing.Size(121, 21);
            this.cmbBorseTipologia.TabIndex = 14;

            this.cmbBorseTaglia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBorseTaglia.FormattingEnabled = true;
            this.cmbBorseTaglia.Items.AddRange(new object[] {
            "piccola",
            "media",
            "grande"});
            this.cmbBorseTaglia.Location = new System.Drawing.Point(87, 171);
            this.cmbBorseTaglia.Name = "cmbBorseTaglia";
            this.cmbBorseTaglia.Size = new System.Drawing.Size(121, 21);
            this.cmbBorseTaglia.TabIndex = 15;

            this.cmbBorseStagione.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBorseStagione.FormattingEnabled = true;
            this.cmbBorseStagione.Items.AddRange(new object[] {
            "invernale",
            "estiva"});
            this.cmbBorseStagione.Location = new System.Drawing.Point(87, 196);
            this.cmbBorseStagione.Name = "cmbBorseStagione";
            this.cmbBorseStagione.Size = new System.Drawing.Size(121, 21);
            this.cmbBorseStagione.TabIndex = 16;

            this.nudBorseIndice.Location = new System.Drawing.Point(20, 265);
            this.nudBorseIndice.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudBorseIndice.Name = "nudBorseIndice";
            this.nudBorseIndice.Size = new System.Drawing.Size(188, 20);
            this.nudBorseIndice.TabIndex = 17;

            this.dgvBorse.AllowUserToAddRows = false;
            this.dgvBorse.AllowUserToDeleteRows = false;
            this.dgvBorse.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBorse.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBorse.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBorse.Location = new System.Drawing.Point(228, 16);
            this.dgvBorse.MultiSelect = false;
            this.dgvBorse.Name = "dgvBorse";
            this.dgvBorse.ReadOnly = true;
            this.dgvBorse.RowHeadersVisible = false;
            this.dgvBorse.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBorse.Size = new System.Drawing.Size(648, 363);
            this.dgvBorse.TabIndex = 18;

            this.btnBorseAggiungi.BackColor = System.Drawing.Color.SpringGreen;
            this.btnBorseAggiungi.Location = new System.Drawing.Point(20, 293);
            this.btnBorseAggiungi.Name = "btnBorseAggiungi";
            this.btnBorseAggiungi.Size = new System.Drawing.Size(91, 40);
            this.btnBorseAggiungi.TabIndex = 19;
            this.btnBorseAggiungi.Text = "Aggiungi Borsa";
            this.btnBorseAggiungi.UseVisualStyleBackColor = false;
            this.btnBorseAggiungi.Click += new System.EventHandler(this.btnBorseAggiungi_Click);

            this.btnBorseRimuovi.BackColor = System.Drawing.Color.IndianRed;
            this.btnBorseRimuovi.Location = new System.Drawing.Point(117, 293);
            this.btnBorseRimuovi.Name = "btnBorseRimuovi";
            this.btnBorseRimuovi.Size = new System.Drawing.Size(91, 40);
            this.btnBorseRimuovi.TabIndex = 20;
            this.btnBorseRimuovi.Text = "Rimuovi Borsa";
            this.btnBorseRimuovi.UseVisualStyleBackColor = false;
            this.btnBorseRimuovi.Click += new System.EventHandler(this.btnBorseRimuovi_Click);

            this.btnBorseModifica.BackColor = System.Drawing.Color.Khaki;
            this.btnBorseModifica.Location = new System.Drawing.Point(20, 339);
            this.btnBorseModifica.Name = "btnBorseModifica";
            this.btnBorseModifica.Size = new System.Drawing.Size(91, 40);
            this.btnBorseModifica.TabIndex = 21;
            this.btnBorseModifica.Text = "Modifica Borsa";
            this.btnBorseModifica.UseVisualStyleBackColor = false;
            this.btnBorseModifica.Click += new System.EventHandler(this.btnBorseModifica_Click);

            this.btnBorseEsportaXml.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnBorseEsportaXml.Location = new System.Drawing.Point(117, 339);
            this.btnBorseEsportaXml.Name = "btnBorseEsportaXml";
            this.btnBorseEsportaXml.Size = new System.Drawing.Size(91, 40);
            this.btnBorseEsportaXml.TabIndex = 22;
            this.btnBorseEsportaXml.Text = "Esporta XML";
            this.btnBorseEsportaXml.UseVisualStyleBackColor = false;
            this.btnBorseEsportaXml.Click += new System.EventHandler(this.btnBorseEsportaXml_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 421);
            this.Controls.Add(this.tabControl);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(916, 460);
            this.Name = "Form1";
            this.Text = "Gestione Abbigliamento";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl.ResumeLayout(false);
            this.tabpgMaglie.ResumeLayout(false);
            this.tabpgMaglie.PerformLayout();
            this.tabpgPantaloni.ResumeLayout(false);
            this.tabpgPantaloni.PerformLayout();
            this.tabpgScarpe.ResumeLayout(false);
            this.tabpgScarpe.PerformLayout();
            this.tabpgGiacche.ResumeLayout(false);
            this.tabpgGiacche.PerformLayout();
            this.tabpgBorse.ResumeLayout(false);
            this.tabpgBorse.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMagliePrezzo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaglieIndice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaglie)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPantaloniPrezzo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPantaloniIndice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPantaloni)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudScarpePrezzo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudScarpeTaglia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudScarpeIndice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScarpe)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGiacchePrezzo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGiaccheIndice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGiacche)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBorsePrezzo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBorseIndice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBorse)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabpgMaglie;
        private System.Windows.Forms.TabPage tabpgPantaloni;
        private System.Windows.Forms.TabPage tabpgScarpe;
        private System.Windows.Forms.TabPage tabpgGiacche;
        private System.Windows.Forms.TabPage tabpgBorse;

        private System.Windows.Forms.Label lblMaglieMarca;
        private System.Windows.Forms.Label lblMagliePrezzo;
        private System.Windows.Forms.Label lblMaglieColore;
        private System.Windows.Forms.Label lblMaglieMateriale;
        private System.Windows.Forms.Label lblMaglieGenere;
        private System.Windows.Forms.Label lblMaglieTipo;
        private System.Windows.Forms.Label lblMaglieTaglia;
        private System.Windows.Forms.Label lblMaglieManica;
        private System.Windows.Forms.Label lblMaglieApertura;
        private System.Windows.Forms.Label lblMaglieIndice;
        private System.Windows.Forms.TextBox txtMaglieMarca;
        private System.Windows.Forms.NumericUpDown nudMagliePrezzo;
        private System.Windows.Forms.TextBox txtMaglieColore;
        private System.Windows.Forms.TextBox txtMaglieMateriale;
        private System.Windows.Forms.ComboBox cmbMaglieGenere;
        private System.Windows.Forms.ComboBox cmbMaglieTipo;
        private System.Windows.Forms.ComboBox cmbMaglieTaglia;
        private System.Windows.Forms.ComboBox cmbMaglieManica;
        private System.Windows.Forms.ComboBox cmbMaglieApertura;
        private System.Windows.Forms.NumericUpDown nudMaglieIndice;
        private System.Windows.Forms.DataGridView dgvMaglie;
        private System.Windows.Forms.Button btnMaglieAggiungi;
        private System.Windows.Forms.Button btnMaglieRimuovi;
        private System.Windows.Forms.Button btnMaglieModifica;
        private System.Windows.Forms.Button btnMaglieEsportaXml;

        private System.Windows.Forms.Label lblPantaloniMarca;
        private System.Windows.Forms.Label lblPantaloniPrezzo;
        private System.Windows.Forms.Label lblPantaloniColore;
        private System.Windows.Forms.Label lblPantaloniMateriale;
        private System.Windows.Forms.Label lblPantaloniGenere;
        private System.Windows.Forms.Label lblPantaloniTipo;
        private System.Windows.Forms.Label lblPantaloniTaglia;
        private System.Windows.Forms.Label lblPantaloniLunghezza;
        private System.Windows.Forms.Label lblPantaloniVestibilita;
        private System.Windows.Forms.Label lblPantaloniIndice;
        private System.Windows.Forms.TextBox txtPantaloniMarca;
        private System.Windows.Forms.NumericUpDown nudPantaloniPrezzo;
        private System.Windows.Forms.TextBox txtPantaloniColore;
        private System.Windows.Forms.TextBox txtPantaloniMateriale;
        private System.Windows.Forms.ComboBox cmbPantaloniGenere;
        private System.Windows.Forms.ComboBox cmbPantaloniTipo;
        private System.Windows.Forms.ComboBox cmbPantaloniTaglia;
        private System.Windows.Forms.ComboBox cmbPantaloniLunghezza;
        private System.Windows.Forms.ComboBox cmbPantaloniVestibilita;
        private System.Windows.Forms.NumericUpDown nudPantaloniIndice;
        private System.Windows.Forms.DataGridView dgvPantaloni;
        private System.Windows.Forms.Button btnPantaloniAggiungi;
        private System.Windows.Forms.Button btnPantaloniRimuovi;
        private System.Windows.Forms.Button btnPantaloniModifica;
        private System.Windows.Forms.Button btnPantaloniEsportaXml;

        private System.Windows.Forms.Label lblScarpeMarca;
        private System.Windows.Forms.Label lblScarpePrezzo;
        private System.Windows.Forms.Label lblScarpeColore;
        private System.Windows.Forms.Label lblScarpeMateriale;
        private System.Windows.Forms.Label lblScarpeGenere;
        private System.Windows.Forms.Label lblScarpeTipologia;
        private System.Windows.Forms.Label lblScarpeTaglia;
        private System.Windows.Forms.Label lblScarpeApertura;
        private System.Windows.Forms.Label lblScarpeSuola;
        private System.Windows.Forms.Label lblScarpeIndice;
        private System.Windows.Forms.TextBox txtScarpeMarca;
        private System.Windows.Forms.NumericUpDown nudScarpePrezzo;
        private System.Windows.Forms.TextBox txtScarpeColore;
        private System.Windows.Forms.TextBox txtScarpeMateriale;
        private System.Windows.Forms.ComboBox cmbScarpeGenere;
        private System.Windows.Forms.ComboBox cmbScarpeTipologia;
        private System.Windows.Forms.NumericUpDown nudScarpeTaglia;
        private System.Windows.Forms.ComboBox cmbScarpeApertura;
        private System.Windows.Forms.ComboBox cmbScarpeSuola;
        private System.Windows.Forms.NumericUpDown nudScarpeIndice;
        private System.Windows.Forms.DataGridView dgvScarpe;
        private System.Windows.Forms.Button btnScarpeAggiungi;
        private System.Windows.Forms.Button btnScarpeRimuovi;
        private System.Windows.Forms.Button btnScarpeModifica;
        private System.Windows.Forms.Button btnScarpeEsportaXml;

        private System.Windows.Forms.Label lblGiaccheMarca;
        private System.Windows.Forms.Label lblGiacchePrezzo;
        private System.Windows.Forms.Label lblGiaccheColore;
        private System.Windows.Forms.Label lblGiaccheMateriale;
        private System.Windows.Forms.Label lblGiaccheGenere;
        private System.Windows.Forms.Label lblGiaccheTipologia;
        private System.Windows.Forms.Label lblGiaccheTaglia;
        private System.Windows.Forms.Label lblGiaccheStagione;
        private System.Windows.Forms.Label lblGiaccheIndice;
        private System.Windows.Forms.TextBox txtGiaccheMarca;
        private System.Windows.Forms.NumericUpDown nudGiacchePrezzo;
        private System.Windows.Forms.TextBox txtGiaccheColore;
        private System.Windows.Forms.TextBox txtGiaccheMateriale;
        private System.Windows.Forms.ComboBox cmbGiaccheGenere;
        private System.Windows.Forms.ComboBox cmbGiaccheTipologia;
        private System.Windows.Forms.ComboBox cmbGiaccheTaglia;
        private System.Windows.Forms.ComboBox cmbGiaccheStagione;
        private System.Windows.Forms.NumericUpDown nudGiaccheIndice;
        private System.Windows.Forms.DataGridView dgvGiacche;
        private System.Windows.Forms.Button btnGiaccheAggiungi;
        private System.Windows.Forms.Button btnGiaccheRimuovi;
        private System.Windows.Forms.Button btnGiaccheModifica;
        private System.Windows.Forms.Button btnGiaccheEsportaXml;

        private System.Windows.Forms.Label lblBorseMarca;
        private System.Windows.Forms.Label lblBorsePrezzo;
        private System.Windows.Forms.Label lblBorseColore;
        private System.Windows.Forms.Label lblBorseMateriale;
        private System.Windows.Forms.Label lblBorseGenere;
        private System.Windows.Forms.Label lblBorseTipologia;
        private System.Windows.Forms.Label lblBorseTaglia;
        private System.Windows.Forms.Label lblBorseStagione;
        private System.Windows.Forms.Label lblBorseIndice;
        private System.Windows.Forms.TextBox txtBorseMarca;
        private System.Windows.Forms.NumericUpDown nudBorsePrezzo;
        private System.Windows.Forms.TextBox txtBorseColore;
        private System.Windows.Forms.TextBox txtBorseMateriale;
        private System.Windows.Forms.ComboBox cmbBorseGenere;
        private System.Windows.Forms.ComboBox cmbBorseTipologia;
        private System.Windows.Forms.ComboBox cmbBorseTaglia;
        private System.Windows.Forms.ComboBox cmbBorseStagione;
        private System.Windows.Forms.NumericUpDown nudBorseIndice;
        private System.Windows.Forms.DataGridView dgvBorse;
        private System.Windows.Forms.Button btnBorseAggiungi;
        private System.Windows.Forms.Button btnBorseRimuovi;
        private System.Windows.Forms.Button btnBorseModifica;
        private System.Windows.Forms.Button btnBorseEsportaXml;
    }
}

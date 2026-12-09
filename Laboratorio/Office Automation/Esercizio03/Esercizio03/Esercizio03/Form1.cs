using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Esercizio03
{
    public partial class Form1 : Form
    {
        ChartArea chartarea1 = new ChartArea();
        ChartArea chartarea2 = new ChartArea();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // combo BARRE
            cmbBarre.Items.Add("Barre Orizzontali");
            cmbBarre.Items.Add("Barre Verticali");
            cmbBarre.Items.Add("Linee");
            cmbBarre.Items.Add("Punti");
            cmbBarre.SelectedIndex = 1;

            // combo TORTA
            cmbTorta.Items.Add("Torta");
            cmbTorta.Items.Add("Priamide");
            cmbTorta.Items.Add("Imbuto");
            cmbTorta.SelectedIndex = 0;

            btnEsporta.Enabled = false;


            InitializeCollections();

        }
        private void btnBarre_Click(object sender, EventArgs e)
        {
            InitializeCollections();

            // Aggiungo la chartarea al grafico
            chartStudenti.ChartAreas.Add(chartarea1);
            chartStudenti.ChartAreas[0].Name = "AreaGraficoBarre";

            // 3D
            chartStudenti.ChartAreas[0].Area3DStyle.Enable3D = chk3D.Checked;

            // Legenda
            chartStudenti.Legends.Add("Legenda");
            chartStudenti.Legends[0].Title = "Risultati 2025/2026";

            // Titolo del grafico
            chartStudenti.Titles.Add("PROMOSSI 2025 / 2026");

            // Creo le serie
            Series Promossi2025 = new Series();
            Series Promossi2026 = new Series();

            Promossi2025.Points.Add(34);
            Promossi2025.Points.Add(24);
            Promossi2025.Points.Add(32);
            Promossi2025.Points.Add(28);
            Promossi2025.Points.Add(44);

            Promossi2026.Points.Add(14);
            Promossi2026.Points.Add(39);
            Promossi2026.Points.Add(27);
            Promossi2026.Points.Add(18);
            Promossi2026.Points.Add(33);

            chartStudenti.Series.Add(Promossi2025);
            chartStudenti.Series.Add(Promossi2026);

            chartStudenti.Series[0].Name = "Promossi 2025";
            chartStudenti.Series[1].Name = "Promossi 2026";

            switch (cmbBarre.SelectedIndex)
            {
                case 0:
                    // Barre orizzontali
                    chartStudenti.Series[0].ChartType = SeriesChartType.Bar;
                    chartStudenti.Series[1].ChartType = SeriesChartType.Bar;
                    break;
                case 1:
                    // Barre verticali
                    chartStudenti.Series[0].ChartType = SeriesChartType.Column;
                    chartStudenti.Series[1].ChartType = SeriesChartType.Column;
                    break;
                case 2:
                    // Linee
                    chartStudenti.Series[0].ChartType = SeriesChartType.Line;
                    chartStudenti.Series[1].ChartType = SeriesChartType.Line;
                    break;
                case 3:
                    // Punti
                    chartStudenti.Series[0].ChartType = SeriesChartType.Point;
                    chartStudenti.Series[1].ChartType = SeriesChartType.Point;
                    break;
            }
            // Imposto etichette Asse X
            chartStudenti.Series[0].Points[0].AxisLabel = "IIS Debora Germanetto";
            chartStudenti.Series[0].Points[1].AxisLabel = "IIS Nina Lupu";
            chartStudenti.Series[0].Points[2].AxisLabel = "IIS Chopped Chin";
            chartStudenti.Series[0].Points[3].AxisLabel = "IIS Nika";
            chartStudenti.Series[0].Points[4].AxisLabel = "IIS Pietro Nota";

            // Imposto le etichette delle serie
            chartStudenti.Series[0].Points[0].Label = "DG 2025";
            chartStudenti.Series[1].Points[0].Label = "DG 2026";

            chartStudenti.Series[0].Points[1].Label = "NL 2025";
            chartStudenti.Series[1].Points[1].Label = "NL 2026";

            chartStudenti.Series[0].Points[2].Label = "CC 2025";
            chartStudenti.Series[1].Points[2].Label = "CC 2026";

            chartStudenti.Series[0].Points[3].Label = "NK 2025";
            chartStudenti.Series[1].Points[3].Label = "NK 2026";

            chartStudenti.Series[0].Points[4].Label = "PN 2025";
            chartStudenti.Series[1].Points[4].Label = "PN 2026";

            chartStudenti.ChartAreas[0].AxisX.Title = "Scuole";
            chartStudenti.ChartAreas[0].AxisX.Title = "Studenti";
            btnEsporta.Enabled = true;

        }
        private void btnTorta_Click(object sender, EventArgs e)
        {
            InitializeCollections();

            chartStudenti.ChartAreas.Add(chartarea1);
            chartStudenti.ChartAreas[0].Name = "AreaGraficoTorta";

            chartStudenti.ChartAreas["AreaGraficoTorta"].Area3DStyle.Enable3D = chk3D.Checked;

            chartStudenti.Legends.Add("Legenda");
            chartStudenti.Legends.Add("Promossi Respinti Rimandati");
            chartStudenti.Legends[0].Title = "Risultati 2026";

            chartStudenti.Titles.Add("PROMOSSI 2026");

            // Serie
            Series ProResRim = new Series();

            // Aggiungo i valori
            ProResRim.Points.Add(39);
            ProResRim.Points[0].Name = "Promossi";
            ProResRim.Points.Add(24);
            ProResRim.Points[1].Name = "Respinti";
            ProResRim.Points.Add(37);
            ProResRim.Points[2].Name = "Rimandati";

            chartStudenti.Series.Add(ProResRim);
            chartStudenti.Series[0].Name = "Promossi Respinti Rimandati";

            chartStudenti.Series[0].IsValueShownAsLabel = true;
            chartStudenti.Series[0].Points[0].Label = "Promossi 39%";
            chartStudenti.Series[0].Points[1].Label = "Promossi 24%";
            chartStudenti.Series[0].Points[2].Label = "Promossi 37%";

            switch (cmbTorta.SelectedIndex)
            {
                case 0:
                    // Torta
                    chartStudenti.Series[0].ChartType = SeriesChartType.Pie;
                    break;
                case 1:
                    // Priamide
                    chartStudenti.Series[0].ChartType= SeriesChartType.Pyramid;
                    break;
                case 2:
                    // Imbuto
                    chartStudenti.Series[0].ChartType = SeriesChartType.Funnel;
                    break;
            }
            btnEsporta.Enabled = true;

        }
        private void btnDoppio_Click(object sender, EventArgs e)
        {
            //Inizializzo il grafico
            InitializeCollections();

            // Aggiungo le chartarea
            chartStudenti.ChartAreas.Add(chartarea1);
            chartStudenti.ChartAreas.Add(chartarea2);

            // Assegno i nomi
            chartStudenti.ChartAreas[0].Name = "Grafico1";
            chartStudenti.ChartAreas[1].Name = "Grafico2";

            // Definisco la posizione del grafico1
            chartStudenti.ChartAreas[0].Position.X = 0;
            chartStudenti.ChartAreas[0].Position.Y = 0;
            chartStudenti.ChartAreas[0].Position.Height = 100;
            chartStudenti.ChartAreas[0].Position.Width = 50;

            // Definisco la posizione del grafico2
            chartStudenti.ChartAreas[1].Position.X = 60;
            chartStudenti.ChartAreas[1].Position.Y = 0;
            chartStudenti.ChartAreas[1].Position.Height = 100;
            chartStudenti.ChartAreas[1].Position.Width = 50;

            // Definisco le serie
            Series Promossi2024 = new Series();
            Promossi2024.Name = "Promossi2024";
            Series Promossi2025 = new Series();
            Promossi2025.Name = "Promossi2025";
            Series Promossi2026 = new Series();
            Promossi2026.Name = "Promossi2026";

            // Assrgno le serie alle chartarea
            Promossi2024.ChartArea = "Grafico1";
            Promossi2025.ChartArea = "Grafico1";
            Promossi2026.ChartArea = "Grafico2";

            // Aggiungo le serie al grafico
            chartStudenti.Series.Add(Promossi2024);
            chartStudenti.Series.Add(Promossi2025);
            chartStudenti.Series.Add(Promossi2026);

            // Aggiungo i valori
            Promossi2024.Points.Add(34);
            Promossi2024.Points.Add(87);
            Promossi2024.Points.Add(12);
            Promossi2024.Points.Add(50);
            Promossi2024.Points.Add(29);

            Promossi2025.Points.Add(23);
            Promossi2025.Points.Add(71);
            Promossi2025.Points.Add(18);
            Promossi2025.Points.Add(39);
            Promossi2025.Points.Add(45);

            Promossi2026.Points.Add(23);
            Promossi2026.Points.Add(17);
            Promossi2026.Points.Add(38);
            Promossi2026.Points.Add(22);

            // Definisco i tipi di grafico
            chartStudenti.Series["Promossi2024"].ChartType = SeriesChartType.Column;
            chartStudenti.Series["Promossi2025"].ChartType = SeriesChartType.Column;
            chartStudenti.Series["Promossi2026"].ChartType = SeriesChartType.Pie;

            btnEsporta.Enabled = true;

        }
        private void btnEsporta_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFile = new SaveFileDialog();

            // Imposto i filtri per il salvataggio
            saveFile.Filter = "JPEG (*.jpg) |*.jpg|PNG (*.png) |*.png|Bitmap (*.bmp)|*.bmp";
            saveFile.FilterIndex = 1;

            saveFile.RestoreDirectory = true;
            saveFile.InitialDirectory = Application.StartupPath;

            if(saveFile.ShowDialog() == DialogResult.OK)
            {
                ChartImageFormat formatIMG = new ChartImageFormat();
                if (saveFile.FileName.EndsWith("jpg"))
                {
                    formatIMG = ChartImageFormat.Jpeg;
                }
                else if (saveFile.FileName.EndsWith("png"))
                {
                    formatIMG = ChartImageFormat.Png;
                }else if (saveFile.FileName.EndsWith("bmp"))
                {
                    formatIMG = ChartImageFormat.Bmp;
                }

                // Salvo il file
                chartStudenti.SaveImage(saveFile.FileName, formatIMG);
            }
        }

        // ==============================================================================================================
        private void InitializeCollections()
        {
            chartStudenti.ChartAreas.Clear();
            chartStudenti.Legends.Clear();
            chartStudenti.Titles.Clear();
            chartStudenti.Series.Clear();
        }

    }
}

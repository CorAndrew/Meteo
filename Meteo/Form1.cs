using System;
using System.IO;
using System.Windows.Forms;

namespace Meteo
{
    public partial class Form1 : Form
    {
        private StazioneMeteo meteo;

        public Form1()
        {
            InitializeComponent();
        }

        
        private void CreaStazione()
        {
            int id, pio, bar, t0, t6, t12, t18, igro, ane;
            bool x1, x2, x3, x4, x5, x6, x7, x8, x9;

            x1 = int.TryParse(txtNumero.Text, out id);
            x2 = int.TryParse(txtPluviometro.Text, out pio);
            x3 = int.TryParse(txtBarometro.Text, out bar);
            x4 = int.TryParse(txtTermometro00.Text, out t0);
            x5 = int.TryParse(txtTermometro6.Text, out t6);
            x6 = int.TryParse(txtTermometro12.Text, out t12);
            x7 = int.TryParse(txtTermometro18.Text, out t18);
            x8 = int.TryParse(txtIgrometro.Text, out igro);
            x9 = int.TryParse(txtAnemometro.Text, out ane);

            if (x1 == true && x2 == true && x3 == true && x4 == true && x5 == true && x6 == true && x7 == true && x8 == true && x9 == true)
            {
                meteo = new StazioneMeteo(id, pio, bar, t0, t6, t12, t18, igro, ane);
            }
            else MessageBox.Show("Errore nella creazione della stazione");
        }

        private void btnPluviometro_Click(object sender, EventArgs e)
        {
            CreaStazione();

            if (meteo.TempoGionaliero())
            {
                MessageBox.Show("Oggi registrati " + meteo.Pioggia + " mm di pioggia.");
            }
            else
            {
                MessageBox.Show("Oggi il tempo è sereno");
            }
        }
        private void btnDati_Click(object sender, EventArgs e)
        {
            if (meteo == null)
            {
                CreaStazione();
            }
            string datiSensori = "Stazione: " + meteo.IdStazione + "\n" +
                                 "Pressione: " + meteo.Barometro + " hPa\n" +
                                 "Umidità: " + meteo.Igrometro + "%\n" +
                                 "Vento: " + meteo.Anemometro + " km/h";

            MessageBox.Show(datiSensori, "Dati Sensori");
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            if (meteo == null) CreaStazione();
            MessageBox.Show(meteo.GeneraReport(), "Report Meteo Completo");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (meteo != null)
            {
                meteo.ResetValori();

                txtPluviometro.Text = "0";
                txtBarometro.Text = "0";
                txtTermometro00.Text = "0"; txtTermometro6.Text = "0"; txtTermometro12.Text = "0"; txtTermometro18.Text = "0";
                txtIgrometro.Text = "0";
                txtAnemometro.Text = "0";

                MessageBox.Show("Dati resettati per la prossima giornata.");
            }
        }

        private void btnSalva_Click(object sender, EventArgs e)
        {
            CreaStazione();

            string nomeFile = "DatiMeteo.csv";

            string rigaDati = meteo.IdStazione + ";" +
                              meteo.Pioggia + ";" +
                              meteo.Barometro + ";" +
                              meteo.Termometro[0] + ";" +
                              meteo.Termometro[1] + ";" +
                              meteo.Termometro[2] + ";" +
                              meteo.Termometro[3] + ";" +
                              meteo.Igrometro + ";" +
                              meteo.Anemometro + Environment.NewLine;

            if (!File.Exists(nomeFile))
            {
                string intestazione = "ID;Pioggia;Pressione;T00;T06;T12;T18;Umidita;Vento" + "\n";
                File.WriteAllText(nomeFile, intestazione);
            }

            File.AppendAllText(nomeFile, rigaDati);

            MessageBox.Show("Archiviazione completata");
        }
    }
}
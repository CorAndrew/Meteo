using System;
using System.Collections.Generic;
using System.Text;

namespace Meteo
{
    public class StazioneMeteo
    {
        // Attributi della classe
        public int IdStazione;
        public int Pioggia;
        public int Barometro;
        public int[] Termometro;
        public int Igrometro;
        public int Anemometro; 

        public StazioneMeteo(int id, int pioggia, int pressione, int t0, int t6, int t12, int t18, int umidita, int vento)
        {
            this.IdStazione = id;
            this.Pioggia = pioggia;
            this.Barometro = pressione;
            this.Termometro = new int[] { t0, t6, t12, t18 };
            this.Igrometro = umidita;
            this.Anemometro = vento;
        }

        // Metodo per la pioggia
        public bool TempoGionaliero()
        {
            /*if (this.Pioggia == 0)
            {
                x = false;
            }
            else
            {
                x = true;
            }

            return x;*/

            return !(this.Pioggia == 0);
        }

        // Metodo per il reset dei valori
        public void ResetValori()
        {
            this.Pioggia = 0;
            this.Barometro = 0;
            this.Igrometro = 0;
            this.Anemometro = 0;
            for (int i = 0; i < 4; i++)
            {
                this.Termometro[i] = 0;
            }
        }

        // Metodo per il report
        public string GeneraReport()
        {
            string report = "REPORT STAZIONE " + IdStazione + "\n";
            report += "Pioggia: " + Pioggia + " mm\n";
            report += "Pressione: " + Barometro + " hPa\n";
            report += "Temperatura 00:00 - " + Termometro[0] + " °C\n";
            report += "Temperatura 06:00 - " + Termometro[1] + " °C\n";
            report += "Temperatura 12:00 - " + Termometro[2] + " °C\n";
            report += "Temperatura 18:00 - " + Termometro[3] + " °C\n";
            report += "Umidità: " + Igrometro + "%\n";
            report += "Vento: " + Anemometro + " km/h\n";
            return report;
        }
    }
}
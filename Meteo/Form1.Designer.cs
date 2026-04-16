namespace Meteo
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtNumero = new TextBox();
            txtBarometro = new TextBox();
            label2 = new Label();
            txtTermometro00 = new TextBox();
            label3 = new Label();
            label4 = new Label();
            txtIgrometro = new TextBox();
            label5 = new Label();
            txtAnemometro = new TextBox();
            label6 = new Label();
            btnPluviometro = new Button();
            txtPluviometro = new TextBox();
            btnReport = new Button();
            btnDati = new Button();
            btnReset = new Button();
            btnSalva = new Button();
            txtTermometro6 = new TextBox();
            label7 = new Label();
            txtTermometro12 = new TextBox();
            label8 = new Label();
            txtTermometro18 = new TextBox();
            label9 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 82);
            label1.Name = "label1";
            label1.Size = new Size(125, 15);
            label1.TabIndex = 0;
            label1.Text = "Numero dell astazione";
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(163, 74);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(212, 23);
            txtNumero.TabIndex = 1;
            // 
            // txtBarometro
            // 
            txtBarometro.Location = new Point(163, 153);
            txtBarometro.Name = "txtBarometro";
            txtBarometro.Size = new Size(212, 23);
            txtBarometro.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 161);
            label2.Name = "label2";
            label2.Size = new Size(107, 15);
            label2.TabIndex = 2;
            label2.Text = "Barometro (in hPa)";
            // 
            // txtTermometro00
            // 
            txtTermometro00.Location = new Point(163, 214);
            txtTermometro00.Name = "txtTermometro00";
            txtTermometro00.Size = new Size(59, 23);
            txtTermometro00.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(32, 222);
            label3.Name = "label3";
            label3.Size = new Size(95, 15);
            label3.TabIndex = 4;
            label3.Text = "Termometro h00";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(32, 271);
            label4.Name = "label4";
            label4.Size = new Size(118, 15);
            label4.TabIndex = 6;
            label4.Text = "Pluviometro (in mm)";
            // 
            // txtIgrometro
            // 
            txtIgrometro.Location = new Point(163, 322);
            txtIgrometro.Name = "txtIgrometro";
            txtIgrometro.Size = new Size(212, 23);
            txtIgrometro.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(32, 330);
            label5.Name = "label5";
            label5.Size = new Size(97, 15);
            label5.TabIndex = 8;
            label5.Text = "Igrometro (in  %)";
            // 
            // txtAnemometro
            // 
            txtAnemometro.Location = new Point(163, 372);
            txtAnemometro.Name = "txtAnemometro";
            txtAnemometro.Size = new Size(212, 23);
            txtAnemometro.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(32, 380);
            label6.Name = "label6";
            label6.Size = new Size(131, 15);
            label6.TabIndex = 10;
            label6.Text = "Anemometro (in km/h)";
            // 
            // btnPluviometro
            // 
            btnPluviometro.Location = new Point(416, 43);
            btnPluviometro.Name = "btnPluviometro";
            btnPluviometro.Size = new Size(145, 54);
            btnPluviometro.TabIndex = 12;
            btnPluviometro.Text = "Calcolo pluviometro";
            btnPluviometro.UseVisualStyleBackColor = true;
            btnPluviometro.Click += btnPluviometro_Click;
            // 
            // txtPluviometro
            // 
            txtPluviometro.Location = new Point(163, 263);
            txtPluviometro.Name = "txtPluviometro";
            txtPluviometro.Size = new Size(212, 23);
            txtPluviometro.TabIndex = 13;
            // 
            // btnReport
            // 
            btnReport.Location = new Point(567, 43);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(145, 54);
            btnReport.TabIndex = 14;
            btnReport.Text = "Report testuale";
            btnReport.UseVisualStyleBackColor = true;
            // 
            // btnDati
            // 
            btnDati.Location = new Point(416, 114);
            btnDati.Name = "btnDati";
            btnDati.Size = new Size(145, 54);
            btnDati.TabIndex = 15;
            btnDati.Text = "Dati dei singoli strumenti";
            btnDati.UseVisualStyleBackColor = true;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(567, 114);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(145, 54);
            btnReset.TabIndex = 16;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            // 
            // btnSalva
            // 
            btnSalva.Location = new Point(525, 308);
            btnSalva.Name = "btnSalva";
            btnSalva.Size = new Size(209, 113);
            btnSalva.TabIndex = 17;
            btnSalva.Text = "Salva";
            btnSalva.UseVisualStyleBackColor = true;
            // 
            // txtTermometro6
            // 
            txtTermometro6.Location = new Point(326, 214);
            txtTermometro6.Name = "txtTermometro6";
            txtTermometro6.Size = new Size(59, 23);
            txtTermometro6.TabIndex = 19;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(225, 222);
            label7.Name = "label7";
            label7.Size = new Size(89, 15);
            label7.TabIndex = 18;
            label7.Text = "Termometro h6";
            // 
            // txtTermometro12
            // 
            txtTermometro12.Location = new Point(502, 214);
            txtTermometro12.Name = "txtTermometro12";
            txtTermometro12.Size = new Size(59, 23);
            txtTermometro12.TabIndex = 21;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(401, 222);
            label8.Name = "label8";
            label8.Size = new Size(95, 15);
            label8.TabIndex = 20;
            label8.Text = "Termometro h12";
            // 
            // txtTermometro18
            // 
            txtTermometro18.Location = new Point(684, 214);
            txtTermometro18.Name = "txtTermometro18";
            txtTermometro18.Size = new Size(59, 23);
            txtTermometro18.TabIndex = 23;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(583, 217);
            label9.Name = "label9";
            label9.Size = new Size(95, 15);
            label9.TabIndex = 22;
            label9.Text = "Termometro h18";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtTermometro18);
            Controls.Add(label9);
            Controls.Add(txtTermometro12);
            Controls.Add(label8);
            Controls.Add(txtTermometro6);
            Controls.Add(label7);
            Controls.Add(btnSalva);
            Controls.Add(btnReset);
            Controls.Add(btnDati);
            Controls.Add(btnReport);
            Controls.Add(txtPluviometro);
            Controls.Add(btnPluviometro);
            Controls.Add(txtAnemometro);
            Controls.Add(label6);
            Controls.Add(txtIgrometro);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtTermometro00);
            Controls.Add(label3);
            Controls.Add(txtBarometro);
            Controls.Add(label2);
            Controls.Add(txtNumero);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNumero;
        private TextBox txtBarometro;
        private Label label2;
        private TextBox txtTermometro00;
        private Label label3;
        private Label label4;
        private TextBox txtIgrometro;
        private Label label5;
        private TextBox txtAnemometro;
        private Label label6;
        private Button btnPluviometro;
        private TextBox txtPluviometro;
        private Button btnReport;
        private Button btnDati;
        private Button btnReset;
        private Button btnSalva;
        private TextBox txtTermometro6;
        private Label label7;
        private TextBox txtTermometro12;
        private Label label8;
        private TextBox txtTermometro18;
        private Label label9;
    }
}

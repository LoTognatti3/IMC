namespace esIMC_Tognetti
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnl_sfondo = new System.Windows.Forms.Panel();
            this.btn_esegui = new System.Windows.Forms.Button();
            this.rdb_varianza = new System.Windows.Forms.RadioButton();
            this.rdb_moda = new System.Windows.Forms.RadioButton();
            this.rdb_media = new System.Windows.Forms.RadioButton();
            this.rdb_mediana = new System.Windows.Forms.RadioButton();
            this.rdb_singolo = new System.Windows.Forms.RadioButton();
            this.lst_IMC = new System.Windows.Forms.ListBox();
            this.txt_altezza = new System.Windows.Forms.TextBox();
            this.txt_peso = new System.Windows.Forms.TextBox();
            this.lbl_altezza = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_Nome = new System.Windows.Forms.Label();
            this.txt_nome = new System.Windows.Forms.TextBox();
            this.lbl_cognome = new System.Windows.Forms.Label();
            this.btn_salva = new System.Windows.Forms.Button();
            this.pnl_copertura = new System.Windows.Forms.Panel();
            this.btn_avvia = new System.Windows.Forms.Button();
            this.pnl_sfondo.SuspendLayout();
            this.pnl_copertura.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_sfondo
            // 
            this.pnl_sfondo.Controls.Add(this.pnl_copertura);
            this.pnl_sfondo.Controls.Add(this.btn_salva);
            this.pnl_sfondo.Controls.Add(this.btn_esegui);
            this.pnl_sfondo.Controls.Add(this.rdb_varianza);
            this.pnl_sfondo.Controls.Add(this.rdb_moda);
            this.pnl_sfondo.Controls.Add(this.rdb_media);
            this.pnl_sfondo.Controls.Add(this.rdb_mediana);
            this.pnl_sfondo.Controls.Add(this.rdb_singolo);
            this.pnl_sfondo.Controls.Add(this.lst_IMC);
            this.pnl_sfondo.Controls.Add(this.txt_altezza);
            this.pnl_sfondo.Controls.Add(this.txt_peso);
            this.pnl_sfondo.Controls.Add(this.lbl_altezza);
            this.pnl_sfondo.Controls.Add(this.label1);
            this.pnl_sfondo.Controls.Add(this.lbl_Nome);
            this.pnl_sfondo.Controls.Add(this.txt_nome);
            this.pnl_sfondo.Controls.Add(this.lbl_cognome);
            this.pnl_sfondo.Location = new System.Drawing.Point(-1, -1);
            this.pnl_sfondo.Name = "pnl_sfondo";
            this.pnl_sfondo.Size = new System.Drawing.Size(803, 450);
            this.pnl_sfondo.TabIndex = 0;
            // 
            // btn_esegui
            // 
            this.btn_esegui.Location = new System.Drawing.Point(586, 388);
            this.btn_esegui.Name = "btn_esegui";
            this.btn_esegui.Size = new System.Drawing.Size(99, 47);
            this.btn_esegui.TabIndex = 13;
            this.btn_esegui.Text = "ESEGUI";
            this.btn_esegui.UseVisualStyleBackColor = true;
            this.btn_esegui.Click += new System.EventHandler(this.btn_esegui_Click);
            // 
            // rdb_varianza
            // 
            this.rdb_varianza.AutoSize = true;
            this.rdb_varianza.Location = new System.Drawing.Point(473, 401);
            this.rdb_varianza.Name = "rdb_varianza";
            this.rdb_varianza.Size = new System.Drawing.Size(107, 20);
            this.rdb_varianza.TabIndex = 12;
            this.rdb_varianza.TabStop = true;
            this.rdb_varianza.Text = "Varianza IMC";
            this.rdb_varianza.UseVisualStyleBackColor = true;
            // 
            // rdb_moda
            // 
            this.rdb_moda.AutoSize = true;
            this.rdb_moda.Location = new System.Drawing.Point(259, 401);
            this.rdb_moda.Name = "rdb_moda";
            this.rdb_moda.Size = new System.Drawing.Size(89, 20);
            this.rdb_moda.TabIndex = 11;
            this.rdb_moda.TabStop = true;
            this.rdb_moda.Text = "Moda IMC";
            this.rdb_moda.UseVisualStyleBackColor = true;
            // 
            // rdb_media
            // 
            this.rdb_media.AutoSize = true;
            this.rdb_media.Location = new System.Drawing.Point(155, 401);
            this.rdb_media.Name = "rdb_media";
            this.rdb_media.Size = new System.Drawing.Size(92, 20);
            this.rdb_media.TabIndex = 10;
            this.rdb_media.TabStop = true;
            this.rdb_media.Text = "Media IMC";
            this.rdb_media.UseVisualStyleBackColor = true;
            // 
            // rdb_mediana
            // 
            this.rdb_mediana.AutoSize = true;
            this.rdb_mediana.Location = new System.Drawing.Point(360, 401);
            this.rdb_mediana.Name = "rdb_mediana";
            this.rdb_mediana.Size = new System.Drawing.Size(107, 20);
            this.rdb_mediana.TabIndex = 9;
            this.rdb_mediana.TabStop = true;
            this.rdb_mediana.Text = "Mediana IMC";
            this.rdb_mediana.UseVisualStyleBackColor = true;
            // 
            // rdb_singolo
            // 
            this.rdb_singolo.AutoSize = true;
            this.rdb_singolo.Location = new System.Drawing.Point(3, 401);
            this.rdb_singolo.Name = "rdb_singolo";
            this.rdb_singolo.Size = new System.Drawing.Size(149, 20);
            this.rdb_singolo.TabIndex = 8;
            this.rdb_singolo.TabStop = true;
            this.rdb_singolo.Text = "Calcolo IMC Singolo";
            this.rdb_singolo.UseVisualStyleBackColor = true;
            // 
            // lst_IMC
            // 
            this.lst_IMC.FormattingEnabled = true;
            this.lst_IMC.ItemHeight = 16;
            this.lst_IMC.Location = new System.Drawing.Point(13, 46);
            this.lst_IMC.Name = "lst_IMC";
            this.lst_IMC.Size = new System.Drawing.Size(776, 324);
            this.lst_IMC.TabIndex = 7;
            // 
            // txt_altezza
            // 
            this.txt_altezza.Location = new System.Drawing.Point(599, 7);
            this.txt_altezza.Name = "txt_altezza";
            this.txt_altezza.Size = new System.Drawing.Size(100, 22);
            this.txt_altezza.TabIndex = 6;
            this.txt_altezza.TextChanged += new System.EventHandler(this.txt_altezza_TextChanged);
            // 
            // txt_peso
            // 
            this.txt_peso.Location = new System.Drawing.Point(426, 7);
            this.txt_peso.Name = "txt_peso";
            this.txt_peso.Size = new System.Drawing.Size(66, 22);
            this.txt_peso.TabIndex = 5;
            this.txt_peso.TextChanged += new System.EventHandler(this.txt_peso_TextChanged);
            // 
            // lbl_altezza
            // 
            this.lbl_altezza.AutoSize = true;
            this.lbl_altezza.Location = new System.Drawing.Point(705, 10);
            this.lbl_altezza.Name = "lbl_altezza";
            this.lbl_altezza.Size = new System.Drawing.Size(92, 16);
            this.lbl_altezza.TabIndex = 4;
            this.lbl_altezza.Text = "Altezza (in cm)";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(498, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Peso (in kg)";
            this.label1.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // lbl_Nome
            // 
            this.lbl_Nome.AutoSize = true;
            this.lbl_Nome.Location = new System.Drawing.Point(256, 10);
            this.lbl_Nome.Name = "lbl_Nome";
            this.lbl_Nome.Size = new System.Drawing.Size(44, 16);
            this.lbl_Nome.TabIndex = 2;
            this.lbl_Nome.Text = "Nome";
            // 
            // txt_nome
            // 
            this.txt_nome.Location = new System.Drawing.Point(13, 7);
            this.txt_nome.Name = "txt_nome";
            this.txt_nome.Size = new System.Drawing.Size(159, 22);
            this.txt_nome.TabIndex = 1;
            this.txt_nome.TextChanged += new System.EventHandler(this.txt_nome_TextChanged);
            // 
            // lbl_cognome
            // 
            this.lbl_cognome.AutoSize = true;
            this.lbl_cognome.Location = new System.Drawing.Point(192, 10);
            this.lbl_cognome.Name = "lbl_cognome";
            this.lbl_cognome.Size = new System.Drawing.Size(66, 16);
            this.lbl_cognome.TabIndex = 0;
            this.lbl_cognome.Text = "Cognome";
            this.lbl_cognome.Click += new System.EventHandler(this.label1_Click);
            // 
            // btn_salva
            // 
            this.btn_salva.Location = new System.Drawing.Point(690, 388);
            this.btn_salva.Name = "btn_salva";
            this.btn_salva.Size = new System.Drawing.Size(99, 47);
            this.btn_salva.TabIndex = 14;
            this.btn_salva.Text = "SALVA";
            this.btn_salva.UseVisualStyleBackColor = true;
            this.btn_salva.Click += new System.EventHandler(this.btn_salva_Click);
            // 
            // pnl_copertura
            // 
            this.pnl_copertura.Controls.Add(this.btn_avvia);
            this.pnl_copertura.Location = new System.Drawing.Point(0, 0);
            this.pnl_copertura.Name = "pnl_copertura";
            this.pnl_copertura.Size = new System.Drawing.Size(803, 447);
            this.pnl_copertura.TabIndex = 15;
            // 
            // btn_avvia
            // 
            this.btn_avvia.Location = new System.Drawing.Point(678, 387);
            this.btn_avvia.Name = "btn_avvia";
            this.btn_avvia.Size = new System.Drawing.Size(111, 48);
            this.btn_avvia.TabIndex = 0;
            this.btn_avvia.Text = "AVVIA";
            this.btn_avvia.UseVisualStyleBackColor = true;
            this.btn_avvia.Click += new System.EventHandler(this.btn_avvia_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnl_sfondo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnl_sfondo.ResumeLayout(false);
            this.pnl_sfondo.PerformLayout();
            this.pnl_copertura.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_sfondo;
        private System.Windows.Forms.Label lbl_Nome;
        private System.Windows.Forms.TextBox txt_nome;
        private System.Windows.Forms.Label lbl_cognome;
        private System.Windows.Forms.TextBox txt_altezza;
        private System.Windows.Forms.TextBox txt_peso;
        private System.Windows.Forms.Label lbl_altezza;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rdb_varianza;
        private System.Windows.Forms.RadioButton rdb_moda;
        private System.Windows.Forms.RadioButton rdb_media;
        private System.Windows.Forms.RadioButton rdb_mediana;
        private System.Windows.Forms.RadioButton rdb_singolo;
        private System.Windows.Forms.ListBox lst_IMC;
        private System.Windows.Forms.Button btn_esegui;
        private System.Windows.Forms.Button btn_salva;
        private System.Windows.Forms.Panel pnl_copertura;
        private System.Windows.Forms.Button btn_avvia;
    }
}


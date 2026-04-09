namespace Green_Economy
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
            this.comboBox_paesi = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBox_location = new System.Windows.Forms.ComboBox();
            this.dataGridView_sensori = new System.Windows.Forms.DataGridView();
            this.label_sensori = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.comboBox_sensori = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_sensori)).BeginInit();
            this.SuspendLayout();
            // 
            // comboBox_paesi
            // 
            this.comboBox_paesi.FormattingEnabled = true;
            this.comboBox_paesi.Location = new System.Drawing.Point(477, 48);
            this.comboBox_paesi.Name = "comboBox_paesi";
            this.comboBox_paesi.Size = new System.Drawing.Size(263, 24);
            this.comboBox_paesi.TabIndex = 0;
            this.comboBox_paesi.SelectedIndexChanged += new System.EventHandler(this.comboBox_paesi_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(477, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(129, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Seleziona un paese:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(477, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(145, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Seleziona una location:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // comboBox_location
            // 
            this.comboBox_location.FormattingEnabled = true;
            this.comboBox_location.Location = new System.Drawing.Point(477, 110);
            this.comboBox_location.Name = "comboBox_location";
            this.comboBox_location.Size = new System.Drawing.Size(263, 24);
            this.comboBox_location.TabIndex = 2;
            this.comboBox_location.SelectedIndexChanged += new System.EventHandler(this.comboBox_location_SelectedIndexChanged);
            // 
            // dataGridView_sensori
            // 
            this.dataGridView_sensori.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_sensori.Location = new System.Drawing.Point(15, 250);
            this.dataGridView_sensori.Name = "dataGridView_sensori";
            this.dataGridView_sensori.RowHeadersWidth = 51;
            this.dataGridView_sensori.RowTemplate.Height = 24;
            this.dataGridView_sensori.Size = new System.Drawing.Size(1174, 244);
            this.dataGridView_sensori.TabIndex = 4;
            this.dataGridView_sensori.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // label_sensori
            // 
            this.label_sensori.AutoSize = true;
            this.label_sensori.Location = new System.Drawing.Point(536, 231);
            this.label_sensori.Name = "label_sensori";
            this.label_sensori.Size = new System.Drawing.Size(130, 16);
            this.label_sensori.TabIndex = 5;
            this.label_sensori.Text = "Sensore selezionato";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(477, 155);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(122, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "Seleziona sensore:";
            // 
            // comboBox_sensori
            // 
            this.comboBox_sensori.FormattingEnabled = true;
            this.comboBox_sensori.Location = new System.Drawing.Point(477, 174);
            this.comboBox_sensori.Name = "comboBox_sensori";
            this.comboBox_sensori.Size = new System.Drawing.Size(263, 24);
            this.comboBox_sensori.TabIndex = 6;
            this.comboBox_sensori.SelectedIndexChanged += new System.EventHandler(this.comboBox_sensori_SelectedIndexChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1201, 511);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.comboBox_sensori);
            this.Controls.Add(this.label_sensori);
            this.Controls.Add(this.dataGridView_sensori);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.comboBox_location);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBox_paesi);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_sensori)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBox_paesi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBox_location;
        private System.Windows.Forms.DataGridView dataGridView_sensori;
        private System.Windows.Forms.Label label_sensori;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboBox_sensori;
    }
}


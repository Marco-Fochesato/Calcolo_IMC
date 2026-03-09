namespace CalcoloIMC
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
            txtNome = new TextBox();
            txtPeso = new TextBox();
            txtAltezza = new TextBox();
            btnAdd = new Button();
            rdbMedia = new RadioButton();
            rdbModa = new RadioButton();
            rdbMediana = new RadioButton();
            rdbVarianza = new RadioButton();
            btnEsegui = new Button();
            lstPersone = new ListBox();
            lblCognNom = new Label();
            lblPeso = new Label();
            lblAltezza = new Label();
            lblRisposta = new Label();
            txtRisposta = new TextBox();
            btnSalva = new Button();
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.Location = new Point(219, 46);
            txtNome.Margin = new Padding(6);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(182, 39);
            txtNome.TabIndex = 0;
            // 
            // txtPeso
            // 
            txtPeso.Location = new Point(660, 42);
            txtPeso.Margin = new Padding(6);
            txtPeso.Name = "txtPeso";
            txtPeso.Size = new Size(182, 39);
            txtPeso.TabIndex = 1;
            txtPeso.KeyPress += txtPeso_KeyPress;
            // 
            // txtAltezza
            // 
            txtAltezza.Location = new Point(1121, 45);
            txtAltezza.Margin = new Padding(6);
            txtAltezza.Name = "txtAltezza";
            txtAltezza.Size = new Size(182, 39);
            txtAltezza.TabIndex = 2;
            txtAltezza.KeyPress += txtAltezza_KeyPress;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(1382, 52);
            btnAdd.Margin = new Padding(6);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(169, 66);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "AGGIUNGI";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // rdbMedia
            // 
            rdbMedia.AutoSize = true;
            rdbMedia.Location = new Point(55, 711);
            rdbMedia.Margin = new Padding(6);
            rdbMedia.Name = "rdbMedia";
            rdbMedia.Size = new Size(167, 36);
            rdbMedia.TabIndex = 5;
            rdbMedia.TabStop = true;
            rdbMedia.Text = "MEDIA IMC";
            rdbMedia.UseVisualStyleBackColor = true;
            // 
            // rdbModa
            // 
            rdbModa.AutoSize = true;
            rdbModa.Location = new Point(275, 711);
            rdbModa.Margin = new Padding(6);
            rdbModa.Name = "rdbModa";
            rdbModa.Size = new Size(166, 36);
            rdbModa.TabIndex = 6;
            rdbModa.TabStop = true;
            rdbModa.Text = "MODA IMC";
            rdbModa.UseVisualStyleBackColor = true;
            // 
            // rdbMediana
            // 
            rdbMediana.AutoSize = true;
            rdbMediana.Location = new Point(499, 711);
            rdbMediana.Margin = new Padding(6);
            rdbMediana.Name = "rdbMediana";
            rdbMediana.Size = new Size(200, 36);
            rdbMediana.TabIndex = 7;
            rdbMediana.TabStop = true;
            rdbMediana.Text = "MEDIANA IMC";
            rdbMediana.UseVisualStyleBackColor = true;
            // 
            // rdbVarianza
            // 
            rdbVarianza.AutoSize = true;
            rdbVarianza.Location = new Point(764, 711);
            rdbVarianza.Margin = new Padding(6);
            rdbVarianza.Name = "rdbVarianza";
            rdbVarianza.Size = new Size(206, 36);
            rdbVarianza.TabIndex = 8;
            rdbVarianza.TabStop = true;
            rdbVarianza.Text = "VARIANZA IMC";
            // 
            // btnEsegui
            // 
            btnEsegui.Location = new Point(657, 859);
            btnEsegui.Margin = new Padding(6);
            btnEsegui.Name = "btnEsegui";
            btnEsegui.Size = new Size(185, 73);
            btnEsegui.TabIndex = 10;
            btnEsegui.Text = "ESEGUI";
            btnEsegui.UseVisualStyleBackColor = true;
            btnEsegui.Click += btnEsegui_Click;
            // 
            // lstPersone
            // 
            lstPersone.FormattingEnabled = true;
            lstPersone.Location = new Point(22, 151);
            lstPersone.Margin = new Padding(6);
            lstPersone.Name = "lstPersone";
            lstPersone.Size = new Size(1417, 548);
            lstPersone.TabIndex = 11;
            // 
            // lblCognNom
            // 
            lblCognNom.AutoSize = true;
            lblCognNom.Location = new Point(15, 49);
            lblCognNom.Margin = new Padding(6, 0, 6, 0);
            lblCognNom.Name = "lblCognNom";
            lblCognNom.Size = new Size(192, 32);
            lblCognNom.TabIndex = 12;
            lblCognNom.Text = "Cognome Nome";
            // 
            // lblPeso
            // 
            lblPeso.AutoSize = true;
            lblPeso.Location = new Point(499, 42);
            lblPeso.Margin = new Padding(6, 0, 6, 0);
            lblPeso.Name = "lblPeso";
            lblPeso.Size = new Size(139, 32);
            lblPeso.TabIndex = 13;
            lblPeso.Text = "Peso (in Kg)";
            // 
            // lblAltezza
            // 
            lblAltezza.AutoSize = true;
            lblAltezza.Location = new Point(939, 52);
            lblAltezza.Margin = new Padding(6, 0, 6, 0);
            lblAltezza.Name = "lblAltezza";
            lblAltezza.Size = new Size(170, 32);
            lblAltezza.TabIndex = 14;
            lblAltezza.Text = "Altezza (in cm)";
            // 
            // lblRisposta
            // 
            lblRisposta.AutoSize = true;
            lblRisposta.Location = new Point(22, 783);
            lblRisposta.Margin = new Padding(6, 0, 6, 0);
            lblRisposta.Name = "lblRisposta";
            lblRisposta.Size = new Size(118, 32);
            lblRisposta.TabIndex = 15;
            lblRisposta.Text = "Risultato: ";
            // 
            // txtRisposta
            // 
            txtRisposta.Location = new Point(165, 777);
            txtRisposta.Margin = new Padding(6);
            txtRisposta.Name = "txtRisposta";
            txtRisposta.ReadOnly = true;
            txtRisposta.Size = new Size(1274, 39);
            txtRisposta.TabIndex = 16;
            // 
            // btnSalva
            // 
            btnSalva.Location = new Point(1257, 863);
            btnSalva.Name = "btnSalva";
            btnSalva.Size = new Size(182, 64);
            btnSalva.TabIndex = 17;
            btnSalva.Text = "Salva";
            btnSalva.UseVisualStyleBackColor = true;
            btnSalva.Click += btnSalva_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ScrollBar;
            ClientSize = new Size(1582, 1014);
            Controls.Add(btnSalva);
            Controls.Add(txtRisposta);
            Controls.Add(lblRisposta);
            Controls.Add(lblAltezza);
            Controls.Add(lblPeso);
            Controls.Add(lblCognNom);
            Controls.Add(lstPersone);
            Controls.Add(btnEsegui);
            Controls.Add(rdbVarianza);
            Controls.Add(rdbMediana);
            Controls.Add(rdbModa);
            Controls.Add(rdbMedia);
            Controls.Add(btnAdd);
            Controls.Add(txtAltezza);
            Controls.Add(txtPeso);
            Controls.Add(txtNome);
            ForeColor = SystemColors.ActiveCaptionText;
            Margin = new Padding(6);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNome;
        private TextBox txtPeso;
        private TextBox txtAltezza;
        private Button btnAdd;
        private RadioButton rdbMedia;
        private RadioButton rdbModa;
        private RadioButton rdbMediana;
        private RadioButton rdbVarianza;
        private Button btnEsegui;
        private ListBox lstPersone;
        private Label lblCognNom;
        private Label lblPeso;
        private Label lblAltezza;
        private Label lblRisposta;
        private TextBox txtRisposta;
        private Button btnSalva;
    }
}

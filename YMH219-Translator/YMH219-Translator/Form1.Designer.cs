namespace YMH219_Translator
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
            btnCevir = new Button();
            lblSonuc = new Label();
            lblDurum = new Label();
            txtKaynakMetin = new TextBox();
            cmbKaynakDil = new ComboBox();
            cmbHedefDil = new ComboBox();
            SuspendLayout();
            // 
            // btnCevir
            // 
            btnCevir.Location = new Point(435, 74);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(75, 23);
            btnCevir.TabIndex = 0;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = true;
            // 
            // lblSonuc
            // 
            lblSonuc.AutoSize = true;
            lblSonuc.Location = new Point(413, 191);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(38, 15);
            lblSonuc.TabIndex = 1;
            lblSonuc.Text = "label1";
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(534, 183);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(38, 15);
            lblDurum.TabIndex = 2;
            lblDurum.Text = "label2";
            // 
            // txtKaynakMetin
            // 
            txtKaynakMetin.Location = new Point(374, 350);
            txtKaynakMetin.Multiline = true;
            txtKaynakMetin.Name = "txtKaynakMetin";
            txtKaynakMetin.Size = new Size(100, 23);
            txtKaynakMetin.TabIndex = 3;
            // 
            // cmbKaynakDil
            // 
            cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynakDil.FormattingEnabled = true;
            cmbKaynakDil.Location = new Point(261, 121);
            cmbKaynakDil.Name = "cmbKaynakDil";
            cmbKaynakDil.Size = new Size(121, 23);
            cmbKaynakDil.TabIndex = 4;
            // 
            // cmbHedefDil
            // 
            cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedefDil.FormattingEnabled = true;
            cmbHedefDil.Location = new Point(240, 162);
            cmbHedefDil.Name = "cmbHedefDil";
            cmbHedefDil.Size = new Size(121, 23);
            cmbHedefDil.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbHedefDil);
            Controls.Add(cmbKaynakDil);
            Controls.Add(txtKaynakMetin);
            Controls.Add(lblDurum);
            Controls.Add(lblSonuc);
            Controls.Add(btnCevir);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCevir;
        private Label lblSonuc;
        private Label lblDurum;
        private TextBox txtKaynakMetin;
        private ComboBox cmbKaynakDil;
        private ComboBox cmbHedefDil;
    }
}

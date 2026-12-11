namespace YMH219_Translator
{
    partial class Translator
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
            txtKaynakMetin = new TextBox();
            cmbKaynakDil = new ComboBox();
            cmbHedefDil = new ComboBox();
            txtSonuc = new TextBox();
            lblDurum = new Label();
            SuspendLayout();
            // 
            // btnCevir
            // 
            btnCevir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCevir.BackColor = SystemColors.Window;
            btnCevir.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnCevir.Location = new Point(713, 210);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(75, 23);
            btnCevir.TabIndex = 0;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = false;
            btnCevir.Click += btnCevir_Click;
            // 
            // txtKaynakMetin
            // 
            txtKaynakMetin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKaynakMetin.Location = new Point(12, 54);
            txtKaynakMetin.Multiline = true;
            txtKaynakMetin.Name = "txtKaynakMetin";
            txtKaynakMetin.ScrollBars = ScrollBars.Vertical;
            txtKaynakMetin.Size = new Size(776, 135);
            txtKaynakMetin.TabIndex = 3;
            // 
            // cmbKaynakDil
            // 
            cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynakDil.FormattingEnabled = true;
            cmbKaynakDil.Location = new Point(12, 12);
            cmbKaynakDil.Name = "cmbKaynakDil";
            cmbKaynakDil.Size = new Size(121, 23);
            cmbKaynakDil.TabIndex = 4;
            // 
            // cmbHedefDil
            // 
            cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedefDil.FormattingEnabled = true;
            cmbHedefDil.Location = new Point(12, 245);
            cmbHedefDil.Name = "cmbHedefDil";
            cmbHedefDil.Size = new Size(121, 23);
            cmbHedefDil.TabIndex = 5;
            // 
            // txtSonuc
            // 
            txtSonuc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtSonuc.Location = new Point(12, 289);
            txtSonuc.Multiline = true;
            txtSonuc.Name = "txtSonuc";
            txtSonuc.ReadOnly = true;
            txtSonuc.ScrollBars = ScrollBars.Vertical;
            txtSonuc.Size = new Size(776, 135);
            txtSonuc.TabIndex = 6;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(12, 218);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(41, 15);
            lblDurum.TabIndex = 2;
            lblDurum.Text = "Durum";
            // 
            // Translator
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.GhostWhite;
            BackgroundImage = Properties.Resources._350647520996959927;
            ClientSize = new Size(800, 450);
            Controls.Add(txtSonuc);
            Controls.Add(cmbHedefDil);
            Controls.Add(cmbKaynakDil);
            Controls.Add(txtKaynakMetin);
            Controls.Add(lblDurum);
            Controls.Add(btnCevir);
            Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            Name = "Translator";
            Text = "Translator";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCevir;
        private TextBox txtKaynakMetin;
        private ComboBox cmbKaynakDil;
        private ComboBox cmbHedefDil;
        private TextBox txtSonuc;
        private Label lblDurum;
    }
}

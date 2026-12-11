namespace TimeSort.WinForm
{
    partial class Hakkinda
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
            lblBaslik = new Label();
            lblAciklama = new Label();
            linkMail = new LinkLabel();
            linkLinkedin = new LinkLabel();
            lblIletisim = new Label();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBaslik.Location = new Point(20, 24);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(98, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Hakkında";
            // 
            // lblAciklama
            // 
            lblAciklama.Location = new Point(20, 54);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(360, 49);
            lblAciklama.TabIndex = 1;
            lblAciklama.Text = "Fotoğraf düzenleme programı.\r\nSorun / öneri için bana yazabilirsin.";
            // 
            // linkMail
            // 
            linkMail.AutoSize = true;
            linkMail.Location = new Point(20, 136);
            linkMail.Name = "linkMail";
            linkMail.Size = new Size(175, 15);
            linkMail.TabIndex = 2;
            linkMail.TabStop = true;
            linkMail.Text = "mehmetdemir1903@gmail.com";
            linkMail.LinkClicked += linkMail_LinkClicked;
            // 
            // linkLinkedin
            // 
            linkLinkedin.AutoSize = true;
            linkLinkedin.Location = new Point(20, 161);
            linkLinkedin.Name = "linkLinkedin";
            linkLinkedin.Size = new Size(110, 15);
            linkLinkedin.TabIndex = 3;
            linkLinkedin.TabStop = true;
            linkLinkedin.Text = "in LinkedIn Profilim";
            linkLinkedin.LinkClicked += linkLinkedin_LinkClicked;
            // 
            // lblIletisim
            // 
            lblIletisim.AutoSize = true;
            lblIletisim.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblIletisim.Location = new Point(20, 109);
            lblIletisim.Name = "lblIletisim";
            lblIletisim.Size = new Size(71, 21);
            lblIletisim.TabIndex = 4;
            lblIletisim.Text = "İletişim:";
            // 
            // Hakkinda
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 201);
            Controls.Add(lblIletisim);
            Controls.Add(linkLinkedin);
            Controls.Add(linkMail);
            Controls.Add(lblAciklama);
            Controls.Add(lblBaslik);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Hakkinda";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Hakkında";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.LinkLabel linkMail;
        private System.Windows.Forms.LinkLabel linkLinkedin;
        private Label lblIletisim;
    }
}
namespace TimeSort.WinForm
{
    partial class Form1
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

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lbl1 = new Label();
            btnDosyaEkle = new Button();
            btnKlasorEkle = new Button();
            btnTemizle = new Button();
            lblSayi = new Label();
            lstSecilenler = new ListBox();
            lbl2 = new Label();
            txtHedef = new TextBox();
            btnHedefSec = new Button();
            chkTasi = new CheckBox();
            btnBasla = new Button();
            progress = new ProgressBar();
            lblDurum = new Label();
            lstLog = new ListBox();
            cmbDil = new ComboBox();
            lnklblHakkinda = new LinkLabel();
            SuspendLayout();
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbl1.Location = new Point(15, 15);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(281, 19);
            lbl1.TabIndex = 1;
            lbl1.Text = "1. Select Photos / Videos (File or Folder):";
            // 
            // btnDosyaEkle
            // 
            btnDosyaEkle.Location = new Point(15, 40);
            btnDosyaEkle.Name = "btnDosyaEkle";
            btnDosyaEkle.Size = new Size(150, 35);
            btnDosyaEkle.TabIndex = 2;
            btnDosyaEkle.Text = "📁 Add Files";
            btnDosyaEkle.UseVisualStyleBackColor = true;
            btnDosyaEkle.Click += BtnDosyaEkle_Click;
            // 
            // btnKlasorEkle
            // 
            btnKlasorEkle.Location = new Point(175, 40);
            btnKlasorEkle.Name = "btnKlasorEkle";
            btnKlasorEkle.Size = new Size(150, 35);
            btnKlasorEkle.TabIndex = 3;
            btnKlasorEkle.Text = "📂 Add Folder";
            btnKlasorEkle.UseVisualStyleBackColor = true;
            btnKlasorEkle.Click += BtnKlasorEkle_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(335, 40);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(100, 35);
            btnTemizle.TabIndex = 4;
            btnTemizle.Text = "Clear";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += BtnTemizle_Click;
            // 
            // lblSayi
            // 
            lblSayi.AutoSize = true;
            lblSayi.Location = new Point(450, 48);
            lblSayi.Name = "lblSayi";
            lblSayi.Size = new Size(83, 15);
            lblSayi.TabIndex = 5;
            lblSayi.Text = "0 files selected";
            // 
            // lstSecilenler
            // 
            lstSecilenler.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lstSecilenler.IntegralHeight = false;
            lstSecilenler.Location = new Point(15, 85);
            lstSecilenler.Name = "lstSecilenler";
            lstSecilenler.Size = new Size(710, 150);
            lstSecilenler.TabIndex = 6;
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbl2.Location = new Point(15, 245);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(313, 19);
            lbl2.TabIndex = 7;
            lbl2.Text = "2. Select Target Folder (Will be created here):";
            // 
            // txtHedef
            // 
            txtHedef.Location = new Point(15, 270);
            txtHedef.Name = "txtHedef";
            txtHedef.Size = new Size(580, 23);
            txtHedef.TabIndex = 8;
            // 
            // btnHedefSec
            // 
            btnHedefSec.Location = new Point(605, 268);
            btnHedefSec.Name = "btnHedefSec";
            btnHedefSec.Size = new Size(120, 28);
            btnHedefSec.TabIndex = 9;
            btnHedefSec.Text = "Browse...";
            btnHedefSec.UseVisualStyleBackColor = true;
            btnHedefSec.Click += BtnHedefSec_Click;
            // 
            // chkTasi
            // 
            chkTasi.AutoSize = true;
            chkTasi.Checked = true;
            chkTasi.CheckState = CheckState.Checked;
            chkTasi.Location = new Point(15, 305);
            chkTasi.Name = "chkTasi";
            chkTasi.Size = new Size(254, 19);
            chkTasi.TabIndex = 10;
            chkTasi.Text = "MOVE instead of copy (Delete from source)";
            // 
            // btnBasla
            // 
            btnBasla.BackColor = Color.LightGreen;
            btnBasla.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnBasla.Location = new Point(15, 335);
            btnBasla.Name = "btnBasla";
            btnBasla.Size = new Size(710, 45);
            btnBasla.TabIndex = 11;
            btnBasla.Text = "3. START ORGANIZING";
            btnBasla.UseVisualStyleBackColor = false;
            btnBasla.Click += BtnBasla_Click;
            // 
            // progress
            // 
            progress.Location = new Point(15, 390);
            progress.Name = "progress";
            progress.Size = new Size(710, 25);
            progress.TabIndex = 12;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(15, 420);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(42, 15);
            lblDurum.TabIndex = 13;
            lblDurum.Text = "Ready.";
            // 
            // lstLog
            // 
            lstLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstLog.IntegralHeight = false;
            lstLog.Location = new Point(15, 449);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(710, 155);
            lstLog.TabIndex = 14;
            // 
            // cmbDil
            // 
            cmbDil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDil.FormattingEnabled = true;
            cmbDil.Items.AddRange(new object[] { "English", "Türkçe" });
            cmbDil.Location = new Point(614, 12);
            cmbDil.Name = "cmbDil";
            cmbDil.Size = new Size(95, 23);
            cmbDil.TabIndex = 0;
            cmbDil.SelectedIndexChanged += CmbDil_SelectedIndexChanged;
            // 
            // lnklblHakkinda
            // 
            lnklblHakkinda.AutoSize = true;
            lnklblHakkinda.Location = new Point(548, 17);
            lnklblHakkinda.Name = "lnklblHakkinda";
            lnklblHakkinda.Size = new Size(40, 15);
            lnklblHakkinda.TabIndex = 15;
            lnklblHakkinda.TabStop = true;
            lnklblHakkinda.Text = "About";
            lnklblHakkinda.LinkClicked += lnklblHakkinda_LinkClicked;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(744, 622);
            Controls.Add(lnklblHakkinda);
            Controls.Add(cmbDil);
            Controls.Add(lbl1);
            Controls.Add(btnDosyaEkle);
            Controls.Add(btnKlasorEkle);
            Controls.Add(btnTemizle);
            Controls.Add(lblSayi);
            Controls.Add(lstSecilenler);
            Controls.Add(lbl2);
            Controls.Add(txtHedef);
            Controls.Add(btnHedefSec);
            Controls.Add(chkTasi);
            Controls.Add(btnBasla);
            Controls.Add(progress);
            Controls.Add(lblDurum);
            Controls.Add(lstLog);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimumSize = new Size(760, 640);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TimeSort - Photo + Video Organizer";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Button btnDosyaEkle;
        private System.Windows.Forms.Button btnKlasorEkle;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Label lblSayi;
        private System.Windows.Forms.ListBox lstSecilenler;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.TextBox txtHedef;
        private System.Windows.Forms.Button btnHedefSec;
        private System.Windows.Forms.CheckBox chkTasi;
        private System.Windows.Forms.Button btnBasla;
        private System.Windows.Forms.ProgressBar progress;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.ComboBox cmbDil;
        private LinkLabel lnklblHakkinda;
    }
}

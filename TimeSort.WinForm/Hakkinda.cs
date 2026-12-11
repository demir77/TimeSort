using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TimeSort.WinForm
{
    public partial class Hakkinda : Form
    {
        string aktifDil = "EN";

        public Hakkinda(string dil = "EN")
        {
            InitializeComponent();
            aktifDil = dil;
            DiliUygula();
        }

        void DiliUygula()
        {
            bool en = aktifDil == "EN";
            if (en)
            {
                Text = "About";
                lblBaslik.Text = "About";
                lblAciklama.Text = "Automatically sorts thousands of mixed photos and videos into YEAR / MONTH folders by the date they were taken. It copies, your originals are never deleted unless you choose Move.";
                linkLinkedin.Text = "in My LinkedIn Profile";
                lblIletisim.Text = "Contact:";
            }
            else
            {
                Text = "Hakkımda";
                lblBaslik.Text = "Hakkımda";
                lblAciklama.Text = "Binlerce karışık fotoğraf ve videonu, çekildiği tarihe göre YIL / AY klasörlerine otomatik ayırır. Kopyalar, taşımazsan orijinallerin silinmez.";
                linkLinkedin.Text = "in LinkedIn Profilim";
                lblIletisim.Text = "İletişim:";
            }
        }

        private void linkMail_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start(new ProcessStartInfo("mailto:mehmetdemir1903@gmail.com") { UseShellExecute = true });
        }

        private void linkLinkedin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://www.linkedin.com/in/mehmet-demir-b557791a6/") { UseShellExecute = true });
        }
    }
}

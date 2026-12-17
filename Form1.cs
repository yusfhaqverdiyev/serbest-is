using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Autoservis
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnElave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtAd.Text) ||
                string.IsNullOrEmpty(txtTelefon.Text) ||
                string.IsNullOrEmpty(txtMarka.Text) ||
                string.IsNullOrEmpty(txtNomre.Text))
            {
                MessageBox.Show("Müştəri məlumatları tam daxil edilməyib",
                    "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            else
            {
                double total = 0;

                if (chkYag.Checked == true)
                {
                    total += 30;
                }
                if (chkTeker.Checked == true)
                {
                    total += 20;
                }
                if (chkDiaqnostika.Checked == true)
                {
                    total += 25;
                }
                if (chkYuma.Checked == true)
                {
                    total += 10;
                }

                if (total == 0)
                {
                    MessageBox.Show("Ən azı bir xidmət seçin",
                        "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
                else
                {
                    lblCem.Text = "Cəmi: " + total + " AZN";
                    lstSifarisler.Items.Add(txtAd.Text + " | " + txtTelefon.Text + " | " +
                        txtMarka.Text + " | " + txtNomre.Text + " | " + total + " AZN");
                    MessageBox.Show("Sifariş əlavə edildi",
                        "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (lstSifarisler.SelectedIndex == -1)
            {
                MessageBox.Show("Silmək üçün sifariş seçin",
                    "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            else
            {
                DialogResult d = MessageBox.Show("Seçilmiş sifariş silinsin?",
                    "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (d == DialogResult.Yes)
                {
                    lstSifarisler.Items.RemoveAt(lstSifarisler.SelectedIndex);
                }
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtAd.Clear();
            txtTelefon.Clear();
            txtMarka.Clear();
            txtNomre.Clear();

            chkYag.Checked = false;
            chkTeker.Checked = false;
            chkDiaqnostika.Checked = false;
            chkYuma.Checked = false;

            lstSifarisler.Items.Clear();
            lblCem.Text = "Cəmi: 0 AZN";
        }
    }
}
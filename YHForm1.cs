using System;
using System.Drawing;
using System.Windows.Forms;

namespace Autoservis
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int total = 0;
        int idSayac = 1;

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns.Add("id", "ID");
            dataGridView1.Columns.Add("musteri", "Müştəri");
            dataGridView1.Columns.Add("telefon", "Telefon");
            dataGridView1.Columns.Add("avtomobil", "Avtomobil");
            dataGridView1.Columns.Add("nomre", "Nömrə");
            dataGridView1.Columns.Add("xidmet", "Xidmət");
            dataGridView1.Columns.Add("qiymet", "Qiymət");
            dataGridView1.Columns.Add("status", "Status");
            dataGridView1.Columns.Add("tarix", "Tarix");
            dataGridView1.Columns[0].FillWeight = 30;
            dataGridView1.Columns[6].FillWeight = 50;

            for (int i = 2026; i >= 1995; i--)
            {
                comboBox3.Items.Add(i);
            }
            comboBox4.SelectedIndex = 0;
            comboBox2.Enabled = false;
        }

        private void MelumatiYenile()
        {
            label19.Text = "Cari sifariş: " + total + " AZN";
            label20.Text = "Sifariş sayı: " + dataGridView1.Rows.Count;
        }

        private void FormuTemizle()
        {
            errorProvider1.Clear();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.Items.Clear();
            comboBox2.Enabled = false;
            maskedTextBox1.Clear();
            comboBox3.SelectedIndex = -1;
            comboBox4.SelectedIndex = 0;
            listBox1.Items.Clear();
            total = 0;
            MelumatiYenile();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox2.Items.Clear();
            comboBox2.Enabled = true;
            switch (comboBox1.Text)
            {
                case "BMW":
                    comboBox2.Items.Add("X5");
                    comboBox2.Items.Add("X3");
                    comboBox2.Items.Add("320");
                    comboBox2.Items.Add("520");
                    comboBox2.Items.Add("X7");
                    break;
                case "Mercedes":
                    comboBox2.Items.Add("C200");
                    comboBox2.Items.Add("E220");
                    comboBox2.Items.Add("GLE");
                    comboBox2.Items.Add("G63");
                    break;
                case "Toyota":
                    comboBox2.Items.Add("Camry");
                    comboBox2.Items.Add("Corolla");
                    comboBox2.Items.Add("Prius");
                    break;
                case "Hyundai":
                    comboBox2.Items.Add("Elantra");
                    comboBox2.Items.Add("Sonata");
                    comboBox2.Items.Add("Tucson");
                    comboBox2.Items.Add("Grandeur");
                    break;
                case "Kia":
                    comboBox2.Items.Add("Rio");
                    comboBox2.Items.Add("Optima");
                    comboBox2.Items.Add("Sportage");
                    break;
                case "Opel":
                    comboBox2.Items.Add("Astra");
                    comboBox2.Items.Add("Vectra");
                    break;
                case "Ford":
                    comboBox2.Items.Add("Focus");
                    comboBox2.Items.Add("Mondeo");
                    comboBox1.Items.Add("Transit");
                    break;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Yağ dəyişmə - 30");
            total += 30;
            MelumatiYenile();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Təkər dəyişmə - 20");
            total += 20;
            MelumatiYenile();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Diaqnostika - 25");
            total += 25;
            MelumatiYenile();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Avtoyuma - 10");
            total += 10;
            MelumatiYenile();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Akkumulyator - 45");
            total += 45;
            MelumatiYenile();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Mühərrik - 120");
            total += 120;
            MelumatiYenile();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool duzgun = true;

            if (textBox1.Text.Trim() == "")
            {
                errorProvider1.SetError(textBox1, "Ad boş qala bilməz");
                duzgun = false;
            }
            if (textBox2.Text.Trim() == "")
            {
                errorProvider1.SetError(textBox2, "Soyad boş qala bilməz");
                duzgun = false;
            }
            if (textBox3.Text.Length != 10)
            {
                errorProvider1.SetError(textBox3, "Telefon 10 rəqəm olmalıdır");
                duzgun = false;
            }
            if (comboBox1.SelectedIndex == -1)
            {
                errorProvider1.SetError(comboBox1, "Marka seçin");
                duzgun = false;
            }
            if (comboBox2.SelectedIndex == -1)
            {
                errorProvider1.SetError(comboBox2, "Model seçin");
                duzgun = false;
            }
            if (!maskedTextBox1.MaskCompleted)
            {
                errorProvider1.SetError(maskedTextBox1, "Nömrə tam yazılmalıdır (məs: 10-AB-123)");
                duzgun = false;
            }
            if (comboBox3.SelectedIndex == -1)
            {
                errorProvider1.SetError(comboBox3, "İl seçin");
                duzgun = false;
            }
            if (listBox1.Items.Count == 0)
            {
                errorProvider1.SetError(listBox1, "Ən azı bir xidmət seçin");
                duzgun = false;
            }

            if (!duzgun)
            {
                MessageBox.Show("Məlumatlar tam daxil edilməyib", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string xidmetler = "";
                for (int i = 0; i < listBox1.Items.Count; i++)
                {
                    if (i > 0)
                    {
                        xidmetler += ", ";
                    }
                    xidmetler += listBox1.Items[i].ToString();
                }
                string nomre = maskedTextBox1.Text.ToUpper();

                int tapilanId = 0;
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (dataGridView1.Rows[i].Cells[2].Value.ToString() == textBox3.Text &&
                        dataGridView1.Rows[i].Cells[4].Value.ToString() == nomre &&
                        dataGridView1.Rows[i].Cells[5].Value.ToString() == xidmetler)
                    {
                        tapilanId = Convert.ToInt32(dataGridView1.Rows[i].Cells[0].Value);
                    }
                }

                bool elaveEt = true;
                if (tapilanId != 0)
                {
                    DialogResult d = MessageBox.Show("Eyni məlumat artıq daxil edilib (ID: " + tapilanId + "). Yenə də yeni ID ilə əlavə edilsinmi?", "Eyni məlumat", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (d == DialogResult.No)
                    {
                        elaveEt = false;
                    }
                }

                if (elaveEt)
                {
                    dataGridView1.Rows.Add(idSayac, textBox1.Text.Trim() + " " + textBox2.Text.Trim(), textBox3.Text, comboBox1.Text + " " + comboBox2.Text + " " + comboBox3.Text, nomre, xidmetler, total, comboBox4.Text, DateTime.Now.ToString());
                    MessageBox.Show("Sifariş əlavə edildi. ID: " + idSayac, "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    idSayac++;
                    FormuTemizle();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Cədvəldən sifariş seçin", "Bildirim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                DialogResult d = MessageBox.Show("Sifariş silinsinmi?", "Sorğu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (d == DialogResult.Yes)
                {
                    dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
                    MelumatiYenile();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Siyahıdan xidmət seçin", "Bildirim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                switch (listBox1.SelectedItem.ToString())
                {
                    case "Yağ dəyişmə - 30":
                        total -= 30;
                        break;
                    case "Təkər dəyişmə - 20":
                        total -= 20;
                        break;
                    case "Diaqnostika - 25":
                        total -= 25;
                        break;
                    case "Avtoyuma - 10":
                        total -= 10;
                        break;
                    case "Akkumulyator - 45":
                        total -= 45;
                        break;
                    case "Mühərrik - 120":
                        total -= 120;
                        break;
                }
                listBox1.Items.RemoveAt(listBox1.SelectedIndex);
                MelumatiYenile();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Cədvəldən sifariş seçin", "Bildirim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                dataGridView1.SelectedRows[0].Cells[7].Value = comboBox4.Text;
                MessageBox.Show("Status dəyişdirildi", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
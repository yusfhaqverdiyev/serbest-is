namespace Autoservis
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.txtMarka = new System.Windows.Forms.TextBox();
            this.txtNomre = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkYag = new System.Windows.Forms.CheckBox();
            this.chkTeker = new System.Windows.Forms.CheckBox();
            this.chkDiaqnostika = new System.Windows.Forms.CheckBox();
            this.chkYuma = new System.Windows.Forms.CheckBox();
            this.btnElave = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.lblCem = new System.Windows.Forms.Label();
            this.lstSifarisler = new System.Windows.Forms.ListBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(219, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "AUTOSERVIS";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtNomre);
            this.groupBox1.Controls.Add(this.txtMarka);
            this.groupBox1.Controls.Add(this.txtTelefon);
            this.groupBox1.Controls.Add(this.txtAd);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(20, 60);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(340, 190);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Müştəri məlumatı";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "Ad, soyad";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 73);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 16);
            this.label3.TabIndex = 1;
            this.label3.Text = "Telefon";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 108);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 16);
            this.label4.TabIndex = 2;
            this.label4.Text = "Maşının markası";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 143);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 16);
            this.label5.TabIndex = 3;
            this.label5.Text = "Dövlət nömrəsi";
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(130, 35);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(190, 22);
            this.txtAd.TabIndex = 4;
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(130, 70);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(190, 22);
            this.txtTelefon.TabIndex = 5;
            // 
            // txtMarka
            // 
            this.txtMarka.Location = new System.Drawing.Point(130, 105);
            this.txtMarka.Name = "txtMarka";
            this.txtMarka.Size = new System.Drawing.Size(190, 22);
            this.txtMarka.TabIndex = 6;
            // 
            // txtNomre
            // 
            this.txtNomre.Location = new System.Drawing.Point(130, 140);
            this.txtNomre.Name = "txtNomre";
            this.txtNomre.Size = new System.Drawing.Size(190, 22);
            this.txtNomre.TabIndex = 7;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chkYuma);
            this.groupBox2.Controls.Add(this.chkDiaqnostika);
            this.groupBox2.Controls.Add(this.chkTeker);
            this.groupBox2.Controls.Add(this.chkYag);
            this.groupBox2.Location = new System.Drawing.Point(380, 60);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(340, 190);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Xidmətlər";
            // 
            // chkYag
            // 
            this.chkYag.AutoSize = true;
            this.chkYag.Location = new System.Drawing.Point(20, 35);
            this.chkYag.Name = "chkYag";
            this.chkYag.Size = new System.Drawing.Size(164, 20);
            this.chkYag.TabIndex = 0;
            this.chkYag.Text = "Yağ dəyişmə (30 AZN)";
            this.chkYag.UseVisualStyleBackColor = true;
            // 
            // chkTeker
            // 
            this.chkTeker.AutoSize = true;
            this.chkTeker.Location = new System.Drawing.Point(20, 70);
            this.chkTeker.Name = "chkTeker";
            this.chkTeker.Size = new System.Drawing.Size(175, 20);
            this.chkTeker.TabIndex = 1;
            this.chkTeker.Text = "Təkər dəyişmə (20 AZN)";
            this.chkTeker.UseVisualStyleBackColor = true;
            // 
            // chkDiaqnostika
            // 
            this.chkDiaqnostika.AutoSize = true;
            this.chkDiaqnostika.Location = new System.Drawing.Point(20, 105);
            this.chkDiaqnostika.Name = "chkDiaqnostika";
            this.chkDiaqnostika.Size = new System.Drawing.Size(156, 20);
            this.chkDiaqnostika.TabIndex = 2;
            this.chkDiaqnostika.Text = "Diaqnostika (25 AZN)";
            this.chkDiaqnostika.UseVisualStyleBackColor = true;
            // 
            // chkYuma
            // 
            this.chkYuma.AutoSize = true;
            this.chkYuma.Location = new System.Drawing.Point(20, 140);
            this.chkYuma.Name = "chkYuma";
            this.chkYuma.Size = new System.Drawing.Size(144, 20);
            this.chkYuma.TabIndex = 3;
            this.chkYuma.Text = "Avtoyuma (10 AZN)";
            this.chkYuma.UseVisualStyleBackColor = true;
            // 
            // btnElave
            // 
            this.btnElave.Location = new System.Drawing.Point(20, 265);
            this.btnElave.Name = "btnElave";
            this.btnElave.Size = new System.Drawing.Size(100, 35);
            this.btnElave.TabIndex = 3;
            this.btnElave.Text = "Əlavə et";
            this.btnElave.UseVisualStyleBackColor = true;
            this.btnElave.Click += new System.EventHandler(this.btnElave_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(140, 265);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(100, 35);
            this.btnSil.TabIndex = 4;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.Location = new System.Drawing.Point(260, 265);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(100, 35);
            this.btnTemizle.TabIndex = 5;
            this.btnTemizle.Text = "Təmizlə";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // lblCem
            // 
            this.lblCem.AutoSize = true;
            this.lblCem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCem.Location = new System.Drawing.Point(480, 272);
            this.lblCem.Name = "lblCem";
            this.lblCem.Size = new System.Drawing.Size(136, 25);
            this.lblCem.TabIndex = 6;
            this.lblCem.Text = "\tCəmi: 0 AZN";
            // 
            // lstSifarisler
            // 
            this.lstSifarisler.FormattingEnabled = true;
            this.lstSifarisler.ItemHeight = 16;
            this.lstSifarisler.Location = new System.Drawing.Point(20, 315);
            this.lstSifarisler.Name = "lstSifarisler";
            this.lstSifarisler.Size = new System.Drawing.Size(700, 148);
            this.lstSifarisler.TabIndex = 7;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(598, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(121, 56);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(742, 473);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lstSifarisler);
            this.Controls.Add(this.lblCem);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnElave);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Autoservis";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtNomre;
        private System.Windows.Forms.TextBox txtMarka;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox chkYuma;
        private System.Windows.Forms.CheckBox chkDiaqnostika;
        private System.Windows.Forms.CheckBox chkTeker;
        private System.Windows.Forms.CheckBox chkYag;
        private System.Windows.Forms.Button btnElave;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Label lblCem;
        private System.Windows.Forms.ListBox lstSifarisler;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}


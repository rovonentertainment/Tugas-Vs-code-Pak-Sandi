namespace Perpustakan.Project
{
    partial class Form5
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form5));
            panel1 = new Panel();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            dgvData = new DataGridView();
            button6 = new Button();
            label2 = new Label();
            btnhapus = new Button();
            btnedit = new Button();
            txtpengarang = new TextBox();
            txtjudul = new TextBox();
            txtisbn = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            btntambah = new Button();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtpenerbit = new TextBox();
            txtthnterbit = new TextBox();
            txtstok = new TextBox();
            txtid = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.MenuHighlight;
            panel1.Controls.Add(button5);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(-1, -8);
            panel1.Name = "panel1";
            panel1.Size = new Size(156, 539);
            panel1.TabIndex = 0;
            // 
            // button5
            // 
            button5.Location = new Point(13, 408);
            button5.Name = "button5";
            button5.Size = new Size(123, 55);
            button5.TabIndex = 6;
            button5.Text = "Data\r\nPengembalian\r\n";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click_1;
            // 
            // button4
            // 
            button4.Location = new Point(13, 343);
            button4.Name = "button4";
            button4.Size = new Size(123, 50);
            button4.TabIndex = 5;
            button4.Text = "Data\r\nPeminjaman\r\n";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Location = new Point(13, 296);
            button3.Name = "button3";
            button3.Size = new Size(123, 30);
            button3.TabIndex = 4;
            button3.Text = "Data Buku";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Location = new Point(13, 247);
            button2.Name = "button2";
            button2.Size = new Size(123, 29);
            button2.TabIndex = 3;
            button2.Text = "DataKategori";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(13, 193);
            button1.Name = "button1";
            button1.Size = new Size(123, 31);
            button1.TabIndex = 2;
            button1.Text = "DataAnggota";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Showcard Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(10, 140);
            label1.Name = "label1";
            label1.Size = new Size(149, 42);
            label1.TabIndex = 1;
            label1.Text = "Aplikasi \r\nPerpustakaan";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.Click += label1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(124, 108);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // dgvData
            // 
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(219, 288);
            dgvData.Name = "dgvData";
            dgvData.RowHeadersWidth = 62;
            dgvData.Size = new Size(584, 199);
            dgvData.TabIndex = 1;
            dgvData.CellContentClick += dataGridView1_CellContentClick;
            // 
            // button6
            // 
            button6.Location = new Point(451, 493);
            button6.Name = "button6";
            button6.Size = new Size(101, 29);
            button6.TabIndex = 2;
            button6.Text = "Tampil";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Showcard Gothic", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(395, 10);
            label2.Name = "label2";
            label2.Size = new Size(235, 46);
            label2.TabIndex = 7;
            label2.Text = "Data Buku";
            label2.TextAlign = ContentAlignment.TopCenter;
            label2.Click += label2_Click;
            // 
            // btnhapus
            // 
            btnhapus.Location = new Point(690, 154);
            btnhapus.Name = "btnhapus";
            btnhapus.Size = new Size(101, 29);
            btnhapus.TabIndex = 25;
            btnhapus.Text = "hapus data";
            btnhapus.UseVisualStyleBackColor = true;
            btnhapus.Click += btnhapus_Click;
            // 
            // btnedit
            // 
            btnedit.Location = new Point(690, 117);
            btnedit.Name = "btnedit";
            btnedit.Size = new Size(101, 29);
            btnedit.TabIndex = 24;
            btnedit.Text = "edit data";
            btnedit.UseVisualStyleBackColor = true;
            btnedit.Click += btnedit_Click;
            // 
            // txtpengarang
            // 
            txtpengarang.Location = new Point(307, 133);
            txtpengarang.Name = "txtpengarang";
            txtpengarang.Size = new Size(215, 29);
            txtpengarang.TabIndex = 23;
            // 
            // txtjudul
            // 
            txtjudul.Location = new Point(307, 96);
            txtjudul.Name = "txtjudul";
            txtjudul.Size = new Size(215, 29);
            txtjudul.TabIndex = 22;
            // 
            // txtisbn
            // 
            txtisbn.Location = new Point(307, 61);
            txtisbn.Name = "txtisbn";
            txtisbn.Size = new Size(215, 29);
            txtisbn.TabIndex = 21;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(218, 136);
            label5.Name = "label5";
            label5.Size = new Size(84, 21);
            label5.TabIndex = 20;
            label5.Text = "Pengarang";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(254, 99);
            label4.Name = "label4";
            label4.Size = new Size(47, 21);
            label4.TabIndex = 19;
            label4.Text = "Judul";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(257, 61);
            label3.Name = "label3";
            label3.Size = new Size(44, 21);
            label3.TabIndex = 18;
            label3.Text = "ISBN";
            // 
            // btntambah
            // 
            btntambah.Location = new Point(690, 74);
            btntambah.Name = "btntambah";
            btntambah.Size = new Size(101, 29);
            btntambah.TabIndex = 17;
            btntambah.Text = "Tambah";
            btntambah.UseVisualStyleBackColor = true;
            btntambah.Click += btntambah_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(235, 174);
            label6.Name = "label6";
            label6.Size = new Size(67, 21);
            label6.TabIndex = 26;
            label6.Text = "Penerbit";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(209, 215);
            label7.Name = "label7";
            label7.Size = new Size(93, 21);
            label7.TabIndex = 27;
            label7.Text = "Tahun Terbit";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(257, 249);
            label8.Name = "label8";
            label8.Size = new Size(40, 21);
            label8.TabIndex = 28;
            label8.Text = "Stok";
            // 
            // txtpenerbit
            // 
            txtpenerbit.Location = new Point(308, 171);
            txtpenerbit.Name = "txtpenerbit";
            txtpenerbit.Size = new Size(215, 29);
            txtpenerbit.TabIndex = 29;
            // 
            // txtthnterbit
            // 
            txtthnterbit.Location = new Point(308, 211);
            txtthnterbit.Name = "txtthnterbit";
            txtthnterbit.Size = new Size(215, 29);
            txtthnterbit.TabIndex = 30;
            // 
            // txtstok
            // 
            txtstok.Location = new Point(307, 246);
            txtstok.Name = "txtstok";
            txtstok.Size = new Size(215, 29);
            txtstok.TabIndex = 31;
            // 
            // txtid
            // 
            txtid.Location = new Point(549, 145);
            txtid.Name = "txtid";
            txtid.Size = new Size(96, 29);
            txtid.TabIndex = 32;
            txtid.Visible = false;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(867, 526);
            Controls.Add(txtid);
            Controls.Add(txtstok);
            Controls.Add(txtthnterbit);
            Controls.Add(txtpenerbit);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(btnhapus);
            Controls.Add(btnedit);
            Controls.Add(txtpengarang);
            Controls.Add(txtjudul);
            Controls.Add(txtisbn);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btntambah);
            Controls.Add(label2);
            Controls.Add(button6);
            Controls.Add(dgvData);
            Controls.Add(panel1);
            Name = "Form5";
            Text = "Form2";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label1;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private Button button5;
        private DataGridView dgvData;
        private Button button6;
        private Label label2;
        private Button btnhapus;
        private Button btnedit;
        private TextBox txtpengarang;
        private TextBox txtjudul;
        private TextBox txtisbn;
        private Label label5;
        private Label label4;
        private Label label3;
        private Button btntambah;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtpenerbit;
        private TextBox txtthnterbit;
        private TextBox txtstok;
        private TextBox txtid;
    }
}
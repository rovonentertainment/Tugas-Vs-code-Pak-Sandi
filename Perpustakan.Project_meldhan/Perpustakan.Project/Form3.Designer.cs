namespace Perpustakan.Project
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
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
            btntambah = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtidanggota = new TextBox();
            txtalamat = new TextBox();
            btnedit = new Button();
            btnhapus = new Button();
            txtnama = new TextBox();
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
            panel1.Location = new Point(-1, -9);
            panel1.Name = "panel1";
            panel1.Size = new Size(173, 642);
            panel1.TabIndex = 0;
            // 
            // button5
            // 
            button5.Location = new Point(14, 486);
            button5.Name = "button5";
            button5.Size = new Size(137, 65);
            button5.TabIndex = 6;
            button5.Text = "Data\r\nPengembalian\r\n";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.Location = new Point(14, 408);
            button4.Name = "button4";
            button4.Size = new Size(137, 60);
            button4.TabIndex = 5;
            button4.Text = "Data\r\nPeminjaman\r\n";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Location = new Point(14, 352);
            button3.Name = "button3";
            button3.Size = new Size(137, 40);
            button3.TabIndex = 4;
            button3.Text = "Data Buku";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Location = new Point(14, 294);
            button2.Name = "button2";
            button2.Size = new Size(137, 34);
            button2.TabIndex = 3;
            button2.Text = "DataKategori";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(14, 230);
            button1.Name = "button1";
            button1.Size = new Size(137, 37);
            button1.TabIndex = 2;
            button1.Text = "DataAnggota";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Showcard Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(11, 167);
            label1.Name = "label1";
            label1.Size = new Size(159, 46);
            label1.TabIndex = 1;
            label1.Text = "Aplikasi \r\nPerpustakaan";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.Click += label1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(13, 21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(138, 129);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // dgvData
            // 
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(247, 277);
            dgvData.Name = "dgvData";
            dgvData.RowHeadersWidth = 62;
            dgvData.Size = new Size(649, 247);
            dgvData.TabIndex = 1;
            dgvData.CellClick += dgvData_CellClick;
            // 
            // button6
            // 
            button6.Location = new Point(521, 568);
            button6.Name = "button6";
            button6.Size = new Size(112, 34);
            button6.TabIndex = 2;
            button6.Text = "Tampil";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Showcard Gothic", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(400, 46);
            label2.Name = "label2";
            label2.Size = new Size(329, 50);
            label2.TabIndex = 7;
            label2.Text = "Data Anggota";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // btntambah
            // 
            btntambah.Location = new Point(784, 107);
            btntambah.Name = "btntambah";
            btntambah.Size = new Size(112, 34);
            btntambah.TabIndex = 8;
            btntambah.Text = "Tambah";
            btntambah.UseVisualStyleBackColor = true;
            btntambah.Click += btntambah_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(247, 116);
            label3.Name = "label3";
            label3.Size = new Size(101, 25);
            label3.TabIndex = 9;
            label3.Text = "id_anggota";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(259, 158);
            label4.Name = "label4";
            label4.Size = new Size(56, 25);
            label4.TabIndex = 10;
            label4.Text = "nama";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(259, 202);
            label5.Name = "label5";
            label5.Size = new Size(68, 25);
            label5.TabIndex = 11;
            label5.Text = "Alamat";
            // 
            // txtidanggota
            // 
            txtidanggota.Location = new Point(354, 116);
            txtidanggota.Name = "txtidanggota";
            txtidanggota.Size = new Size(375, 31);
            txtidanggota.TabIndex = 12;
            // 
            // txtalamat
            // 
            txtalamat.Location = new Point(354, 202);
            txtalamat.Name = "txtalamat";
            txtalamat.Size = new Size(375, 31);
            txtalamat.TabIndex = 14;
            // 
            // btnedit
            // 
            btnedit.Location = new Point(784, 158);
            btnedit.Name = "btnedit";
            btnedit.Size = new Size(112, 34);
            btnedit.TabIndex = 15;
            btnedit.Text = "edit data";
            btnedit.UseVisualStyleBackColor = true;
            btnedit.Click += btnedit_Click;
            // 
            // btnhapus
            // 
            btnhapus.Location = new Point(784, 202);
            btnhapus.Name = "btnhapus";
            btnhapus.Size = new Size(112, 34);
            btnhapus.TabIndex = 16;
            btnhapus.Text = "hapus data";
            btnhapus.UseVisualStyleBackColor = true;
            btnhapus.Click += btnhapus_Click;
            // 
            // txtnama
            // 
            txtnama.Location = new Point(354, 155);
            txtnama.Name = "txtnama";
            txtnama.Size = new Size(375, 31);
            txtnama.TabIndex = 17;
            txtnama.TextChanged += txtnNama_TextChanged;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(963, 626);
            Controls.Add(txtnama);
            Controls.Add(btnhapus);
            Controls.Add(btnedit);
            Controls.Add(txtalamat);
            Controls.Add(txtidanggota);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btntambah);
            Controls.Add(label2);
            Controls.Add(button6);
            Controls.Add(dgvData);
            Controls.Add(panel1);
            Name = "Form3";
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
        private Button btntambah;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtidanggota;
        private TextBox textBox2;
        private TextBox txtalamat;
        private Button btnedit;
        private Button btnhapus;
        private TextBox txtnama;
    }
}
namespace Perpustakan.Project
{
    partial class Form7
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form7));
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
            txtdenda = new TextBox();
            txtidpeminjaman = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            btntambah = new Button();
            datetglkembali = new DateTimePicker();
            txtidpengembalian = new TextBox();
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
            button5.Click += button5_Click;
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
            dgvData.Location = new Point(222, 239);
            dgvData.Name = "dgvData";
            dgvData.RowHeadersWidth = 62;
            dgvData.Size = new Size(584, 167);
            dgvData.TabIndex = 1;
            dgvData.CellContentClick += dataGridView1_CellContentClick;
            // 
            // button6
            // 
            button6.Location = new Point(466, 427);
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
            label2.Location = new Point(316, 36);
            label2.Name = "label2";
            label2.Size = new Size(413, 46);
            label2.TabIndex = 7;
            label2.Text = "Data Pengembalian";
            label2.TextAlign = ContentAlignment.TopCenter;
            label2.Click += label2_Click;
            // 
            // btnhapus
            // 
            btnhapus.Location = new Point(703, 182);
            btnhapus.Name = "btnhapus";
            btnhapus.Size = new Size(101, 29);
            btnhapus.TabIndex = 25;
            btnhapus.Text = "hapus data";
            btnhapus.UseVisualStyleBackColor = true;
            btnhapus.Click += btnhapus_Click;
            // 
            // btnedit
            // 
            btnedit.Location = new Point(703, 145);
            btnedit.Name = "btnedit";
            btnedit.Size = new Size(101, 29);
            btnedit.TabIndex = 24;
            btnedit.Text = "edit data";
            btnedit.UseVisualStyleBackColor = true;
            btnedit.Click += btnedit_Click;
            // 
            // txtdenda
            // 
            txtdenda.Location = new Point(316, 182);
            txtdenda.Name = "txtdenda";
            txtdenda.Size = new Size(338, 29);
            txtdenda.TabIndex = 23;
            // 
            // txtidpeminjaman
            // 
            txtidpeminjaman.Location = new Point(316, 110);
            txtidpeminjaman.Name = "txtidpeminjaman";
            txtidpeminjaman.Size = new Size(338, 29);
            txtidpeminjaman.TabIndex = 21;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(255, 182);
            label5.Name = "label5";
            label5.Size = new Size(55, 21);
            label5.TabIndex = 20;
            label5.Text = "Denda";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(187, 145);
            label4.Name = "label4";
            label4.Size = new Size(123, 21);
            label4.TabIndex = 19;
            label4.Text = "Tanggal Kembali";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(194, 113);
            label3.Name = "label3";
            label3.Size = new Size(116, 21);
            label3.TabIndex = 18;
            label3.Text = "Id_Peminjaman";
            // 
            // btntambah
            // 
            btntambah.Location = new Point(703, 102);
            btntambah.Name = "btntambah";
            btntambah.Size = new Size(101, 29);
            btntambah.TabIndex = 17;
            btntambah.Text = "Tambah";
            btntambah.UseVisualStyleBackColor = true;
            btntambah.Click += btntambah_Click;
            // 
            // datetglkembali
            // 
            datetglkembali.Location = new Point(316, 147);
            datetglkembali.Name = "datetglkembali";
            datetglkembali.Size = new Size(338, 29);
            datetglkembali.TabIndex = 26;
            // 
            // txtidpengembalian
            // 
            txtidpengembalian.Location = new Point(161, 182);
            txtidpengembalian.Name = "txtidpengembalian";
            txtidpengembalian.Size = new Size(76, 29);
            txtidpengembalian.TabIndex = 27;
            txtidpengembalian.Visible = false;
            // 
            // Form7
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(867, 526);
            Controls.Add(txtidpengembalian);
            Controls.Add(datetglkembali);
            Controls.Add(btnhapus);
            Controls.Add(btnedit);
            Controls.Add(txtdenda);
            Controls.Add(txtidpeminjaman);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btntambah);
            Controls.Add(label2);
            Controls.Add(button6);
            Controls.Add(dgvData);
            Controls.Add(panel1);
            Name = "Form7";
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
        private TextBox txtdenda;
        private TextBox txtidpeminjaman;
        private Label label5;
        private Label label4;
        private Label label3;
        private Button btntambah;
        private DateTimePicker datetglkembali;
        private TextBox txtidpengembalian;
    }
}